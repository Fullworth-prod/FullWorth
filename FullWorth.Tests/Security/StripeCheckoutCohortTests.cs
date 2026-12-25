using System.Net;
using System.Net.Http.Json;
using FullWorth.API.Controllers;
using FullWorth.API.Data;
using FullWorth.API.Data.Entities;
using FullWorth.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FullWorth.Tests.Security;

public sealed class StripeCheckoutCohortTests
{
    [Theory]
    [InlineData(null, null, true, null, false)]
    [InlineData(null, UserProgramType.InternalTester, true, null, true)]
    [InlineData("InternalTester", UserProgramType.BetaTester, true, null, false)]
    [InlineData("InternalTester", UserProgramType.InternalTester, false, null, false)]
    [InlineData("InternalTester", UserProgramType.InternalTester, true, -1, false)]
    [InlineData("BetaTester", UserProgramType.BetaTester, true, 1, true)]
    [InlineData("Invalid", UserProgramType.InternalTester, true, null, false)]
    [InlineData("All", null, true, null, true)]
    public async Task CheckoutAndPlansFollowTheCohortBeforeEnforcement(
        string? cohort,
        UserProgramType? program,
        bool active,
        int? daysUntilEnd,
        bool canSubscribe)
    {
        using var stripe = new TestStripe();
        await using var api = FullWorthApiFactory.WithStripeBilling();
        await using var factory = api.WithWebHostBuilder(builder =>
        {
            if (cohort is not null)
            {
                builder.ConfigureAppConfiguration((_, config) =>
                    config.AddInMemoryCollection(new Dictionary<string, string?>
                    {
                        ["StripeBilling:CheckoutCohort"] = cohort
                    }));
            }

            builder.ConfigureTestServices(services => services.AddSingleton<IHttpClientFactory>(stripe));
        });
        using var client = factory.CreateClient(HttpsClientOptions());
        var session = await TestUserAuthentication.RegisterAndLoginAsync(client);
        TestUserAuthentication.Authorize(client, session);

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<FullWorthDbContext>();
            var user = await dbContext.Users.SingleAsync(candidate => candidate.Email == session.Email);
            user.EmailConfirmed = true;
            stripe.UserId = user.Id;

            if (program is { } membershipProgram)
            {
                var now = DateTimeOffset.UtcNow;
                dbContext.UserProgramMemberships.Add(new UserProgramMembershipEntity
                {
                    UserId = user.Id,
                    Program = membershipProgram,
                    IsActive = active,
                    StartsAtUtc = now.AddDays(-2),
                    EndsAtUtc = daysUntilEnd is { } days ? now.AddDays(days) : null
                });
            }

            await dbContext.SaveChangesAsync();
        }

        var status = await client.GetFromJsonAsync<SubscriptionStatusResponse>("/api/subscription");
        Assert.NotNull(status);
        Assert.Equal(canSubscribe, status.BillingAvailable);

        var plans = await client.GetFromJsonAsync<SubscriptionPlanResponse[]>("/api/subscription/plans");
        Assert.NotNull(plans);
        Assert.Equal(canSubscribe ? 2 : 0, plans.Length);

        using var response = await client.PostAsJsonAsync(
            "/api/subscription/checkout",
            new SubscriptionCheckoutRequest("monthly"));
        Assert.Equal(canSubscribe ? HttpStatusCode.OK : HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(canSubscribe ? 1 : 0, stripe.CheckoutRequests);
        if (!canSubscribe)
        {
            Assert.Equal(0, stripe.Requests);
        }
    }

    [Fact]
    public async Task PaidSubscriberOutsideTheCheckoutCohortCanManageBilling()
    {
        using var stripe = new TestStripe();
        await using var api = FullWorthApiFactory.WithStripeBilling();
        await using var factory = api.WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services => services.AddSingleton<IHttpClientFactory>(stripe)));
        using var client = factory.CreateClient(HttpsClientOptions());
        var session = await TestUserAuthentication.RegisterAndLoginAsync(client);
        TestUserAuthentication.Authorize(client, session);

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<FullWorthDbContext>();
            var user = await dbContext.Users.SingleAsync(candidate => candidate.Email == session.Email);
            stripe.UserId = user.Id;
            dbContext.SubscriptionEntitlements.Add(new SubscriptionEntitlementEntity
            {
                UserId = user.Id,
                Source = SubscriptionEntitlementSource.Paid,
                StartsAtUtc = DateTimeOffset.UtcNow.AddDays(-1),
                EndsAtUtc = DateTimeOffset.UtcNow.AddDays(30)
            });
            dbContext.SubscriptionEntitlements.Add(new SubscriptionEntitlementEntity
            {
                UserId = user.Id,
                Source = SubscriptionEntitlementSource.Complimentary,
                StartsAtUtc = DateTimeOffset.UtcNow.AddDays(-1)
            });
            await dbContext.SaveChangesAsync();
        }

        var status = await client.GetFromJsonAsync<SubscriptionStatusResponse>("/api/subscription");
        Assert.NotNull(status);
        Assert.Equal("Complimentary", status.Source);
        Assert.True(status.IsPaid);
        Assert.True(status.BillingAvailable);

        using var response = await client.PostAsync("/api/subscription/billing-portal", null);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var redirect = await response.Content.ReadFromJsonAsync<SubscriptionRedirectResponse>();
        Assert.Equal("https://billing.stripe.com/p/session/test", redirect?.Url);
    }

    [Theory]
    [InlineData(false, "past_due")]
    [InlineData(true, "past_due")]
    [InlineData(false, "active")]
    [InlineData(true, "active")]
    [InlineData(false, "incomplete")]
    [InlineData(true, "incomplete")]
    [InlineData(false, "unpaid")]
    [InlineData(true, "unpaid")]
    [InlineData(false, "paused")]
    [InlineData(true, "paused")]
    [InlineData(true, "trialing")]
    public async Task UnsettledSubscriberCanRecoverBillingWithoutStartingAnotherCheckout(
        bool canStartCheckout, string providerStatus)
    {
        using var stripe = new TestStripe { SubscriptionStatus = providerStatus, InvoiceStatus = "open" };
        await using var api = FullWorthApiFactory.WithStripeBilling();
        await using var factory = api.WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services => services.AddSingleton<IHttpClientFactory>(stripe)));
        using var client = factory.CreateClient(HttpsClientOptions());
        var session = await TestUserAuthentication.RegisterAndLoginAsync(client);
        TestUserAuthentication.Authorize(client, session);

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<FullWorthDbContext>();
            var user = await dbContext.Users.SingleAsync(candidate => candidate.Email == session.Email);
            user.EmailConfirmed = true;
            stripe.UserId = user.Id;
            var now = DateTimeOffset.UtcNow;
            dbContext.SubscriptionEntitlements.Add(new SubscriptionEntitlementEntity
            {
                UserId = user.Id,
                Source = SubscriptionEntitlementSource.Paid,
                StartsAtUtc = now.AddDays(-31),
                EndsAtUtc = now.AddDays(-1)
            });
            if (canStartCheckout)
            {
                dbContext.UserProgramMemberships.Add(new UserProgramMembershipEntity
                {
                    UserId = user.Id,
                    Program = UserProgramType.InternalTester,
                    StartsAtUtc = now.AddDays(-1)
                });
            }
            await dbContext.SaveChangesAsync();
        }

        var status = await client.GetFromJsonAsync<SubscriptionStatusResponse>("/api/subscription");
        Assert.NotNull(status);
        Assert.False(status.IsActive);
        Assert.False(status.IsPaid);
        Assert.True(status.BillingAvailable);
        Assert.Equal(providerStatus, status.ProviderStatus);
        Assert.True(status.PaymentRecoveryRequired);

        using var checkout = await client.PostAsJsonAsync(
            "/api/subscription/checkout",
            new SubscriptionCheckoutRequest("monthly"));
        Assert.Equal(canStartCheckout ? HttpStatusCode.BadRequest : HttpStatusCode.Forbidden, checkout.StatusCode);
        Assert.Equal(0, stripe.CheckoutRequests);

        using var portal = await client.PostAsync("/api/subscription/billing-portal", null);
        Assert.Equal(HttpStatusCode.OK, portal.StatusCode);
        var redirect = await portal.Content.ReadFromJsonAsync<SubscriptionRedirectResponse>();
        Assert.Equal("https://billing.stripe.com/p/session/test", redirect?.Url);
    }

    [Theory]
    [InlineData(true, "monthly", false, false, 7, true, "card_only")]
    [InlineData(true, "yearly", false, false, 7, true, "card_only")]
    [InlineData(false, "monthly", false, false, 0, true, "card_only")]
    [InlineData(true, "monthly", true, false, 0, true, "card_only")]
    [InlineData(true, "yearly", false, true, 0, true, "card_only")]
    [InlineData(true, "monthly", true, false, 7, false, "card_only")]
    [InlineData(true, "monthly", false, false, 0, false, "card_only")]
    [InlineData(true, "monthly", false, false, 7, false, "bank_enabled")]
    [InlineData(true, "yearly", false, false, 7, false, "card_off")]
    [InlineData(true, "monthly", false, false, 7, false, "inactive")]
    [InlineData(true, "monthly", false, false, 7, false, "wrong_id")]
    [InlineData(true, "monthly", false, false, 7, false, "missing")]
    [InlineData(true, "yearly", true, false, 0, true, "missing")]
    public async Task TrialIsServerAuthoritativeAndOnlyOfferedToNewSubscribers(
        bool enabled, string interval, bool existingSubscription, bool localHistory,
        int expectedTrialDays, bool checkoutAllowed, string configurationState)
    {
        using var stripe = new TestStripe
        {
            SubscriptionStatus = existingSubscription ? "canceled" : null,
            TrialConfigurationState = configurationState
        };
        await using var api = FullWorthApiFactory.WithStripeBilling();
        await using var factory = api.WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((_, config) =>
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["StripeBilling:CheckoutCohort"] = "All",
                    ["StripeBilling:FreeTrialEnabled"] = enabled.ToString(),
                    ["StripeBilling:FreeTrialPaymentMethodConfigurationId"] = configurationState == "missing" ? "" : "pmc_trialtest"
                }));
            builder.ConfigureTestServices(services => services.AddSingleton<IHttpClientFactory>(stripe));
        });
        using var client = factory.CreateClient(HttpsClientOptions());
        var session = await TestUserAuthentication.RegisterAndLoginAsync(client);
        TestUserAuthentication.Authorize(client, session);

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<FullWorthDbContext>();
            var user = await db.Users.SingleAsync(candidate => candidate.Email == session.Email);
            stripe.UserId = user.Id;
            user.EmailConfirmed = true;
            if (localHistory)
            {
                var now = DateTimeOffset.UtcNow;
                db.SubscriptionEntitlements.Add(new SubscriptionEntitlementEntity
                {
                    UserId = user.Id,
                    Source = SubscriptionEntitlementSource.Paid,
                    StartsAtUtc = now.AddDays(-7),
                    EndsAtUtc = now.AddDays(-1),
                    IsRevoked = true
                });
            }
            await db.SaveChangesAsync();
        }

        var eligibleDays = enabled && !existingSubscription && !localHistory ? 7 : 0;
        if (eligibleDays == 7 && configurationState != "card_only")
        {
            using var unavailablePlans = await client.GetAsync("/api/subscription/plans");
            Assert.Equal(HttpStatusCode.ServiceUnavailable, unavailablePlans.StatusCode);
        }
        else
        {
            var plans = await client.GetFromJsonAsync<SubscriptionPlanResponse[]>("/api/subscription/plans");
            Assert.NotNull(plans);
            Assert.Equal(2, plans.Length);
            Assert.All(plans, plan => Assert.Equal(eligibleDays, plan.TrialDays));
        }

        using var response = await client.PostAsJsonAsync("/api/subscription/checkout",
            new SubscriptionCheckoutRequest(interval, expectedTrialDays));
        Assert.Equal(checkoutAllowed ? HttpStatusCode.OK : HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(checkoutAllowed ? 1 : 0, stripe.CheckoutRequests);
        if (!checkoutAllowed)
        {
            Assert.Null(stripe.CheckoutForm);
            return;
        }

        Assert.StartsWith("fullworth-checkout-v2-", stripe.CheckoutIdempotencyKey);
        var form = Uri.UnescapeDataString(stripe.CheckoutForm!);
        Assert.Contains("metadata[fullworth_checkout_attempt_id]", form);
        Assert.Contains("expires_at=", form);
        Assert.Contains($"line_items[0][price]=price_billwatch_{interval}_test", form);
        if (eligibleDays == 7)
        {
            Assert.Contains("subscription_data[trial_period_days]=7", form);
            Assert.Contains("payment_method_collection=always", form);
            Assert.Contains("payment_method_configuration=pmc_trialtest", form);
            Assert.Contains("subscription_data[trial_settings][end_behavior][missing_payment_method]=cancel", form);
            Assert.StartsWith("fullworth-checkout-v2-", stripe.CheckoutIdempotencyKey);
        }
        else
        {
            Assert.DoesNotContain("trial_period_days", form);
            Assert.DoesNotContain("payment_method_collection", form);
            Assert.DoesNotContain("payment_method_configuration", form);
        }
    }

    private static WebApplicationFactoryClientOptions HttpsClientOptions() => new()
    {
        BaseAddress = new Uri("https://localhost"),
        AllowAutoRedirect = false
    };

    private sealed class TestStripe : HttpMessageHandler, IHttpClientFactory
    {
        private readonly HttpClient _client;

        public TestStripe() => _client = new HttpClient(this, disposeHandler: false);

        public Guid UserId { get; set; }
        public string? SubscriptionStatus { get; init; }
        public string InvoiceStatus { get; init; } = "paid";
        public string TrialConfigurationState { get; init; } = "card_only";
        public int Requests { get; private set; }
        public int CheckoutRequests { get; private set; }
        public string? CheckoutForm { get; private set; }
        public string? CheckoutIdempotencyKey { get; private set; }

        public HttpClient CreateClient(string name) => _client;

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Requests++;
            var path = request.RequestUri!.AbsolutePath;
            if (path == "/v1/checkout/sessions" && request.Method == HttpMethod.Post)
            {
                CheckoutRequests++;
                CheckoutForm = await request.Content!.ReadAsStringAsync(cancellationToken);
                CheckoutIdempotencyKey = request.Headers.TryGetValues("Idempotency-Key", out var keys)
                    ? keys.Single() : null;
            }

            object payload = path switch
            {
                "/v1/prices/price_billwatch_monthly_test" => Price("monthly", "month", 999),
                "/v1/prices/price_billwatch_yearly_test" => Price("yearly", "year", 9999),
                "/v1/customers/search" => new
                {
                    @object = "search_result", has_more = false,
                    data = new[] { StripeCheckoutFixturePayload.Customer("cus_test", UserId) }
                },
                "/v1/customers" => StripeCheckoutFixturePayload.EmptyList(),
                "/v1/customers/cus_test" => StripeCheckoutFixturePayload.Customer("cus_test", UserId),
                "/v1/subscriptions" when SubscriptionStatus is { } status => new
                {
                    has_more = false,
                    data = new[]
                    {
                        new
                        {
                            id = "sub_test",
                            customer = "cus_test",
                            status,
                            latest_invoice = new { status = InvoiceStatus },
                            current_period_end = DateTimeOffset.UtcNow.AddDays(29).ToUnixTimeSeconds(),
                            items = new { data = new[] { new { price = new { id = "price_billwatch_monthly_test" } } } }
                        }
                    }
                },
                "/v1/subscriptions" => new { data = Array.Empty<object>(), has_more = false },
                "/v1/payment_method_configurations/pmc_trialtest" => new
                {
                    id = TrialConfigurationState == "wrong_id" ? "pmc_other" : "pmc_trialtest",
                    @object = "payment_method_configuration",
                    active = TrialConfigurationState != "inactive",
                    card = new { available = true, display_preference = new { value = TrialConfigurationState == "card_off" ? "off" : "on" } },
                    us_bank_account = new { available = true, display_preference = new { value = TrialConfigurationState == "bank_enabled" ? "on" : "off" } }
                },
                "/v1/checkout/sessions" when request.Method == HttpMethod.Get => StripeCheckoutFixturePayload.EmptyList(),
                "/v1/checkout/sessions" => StripeCheckoutFixturePayload.Open(CheckoutForm!, "https://checkout.stripe.com/c/pay/test"),
                "/v1/billing_portal/sessions" => new { url = "https://billing.stripe.com/p/session/test" },
                _ => throw new InvalidOperationException($"Unexpected Stripe request for {path}")
            };

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(payload)
            };
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _client.Dispose();
            }

            base.Dispose(disposing);
        }

        private static object Price(string plan, string interval, int amount) => new
        {
            id = $"price_billwatch_{plan}_test",
            active = true,
            unit_amount = amount,
            currency = "usd",
            type = "recurring",
            billing_scheme = "per_unit",
            recurring = new { interval, interval_count = 1, usage_type = "licensed" }
        };
    }
}
