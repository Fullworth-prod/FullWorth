using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FullWorth.API.Data;
using FullWorth.API.Data.Entities;
using FullWorth.API.Services.Identity;
using FullWorth.API.Services.Subscriptions;
using Microsoft.EntityFrameworkCore;

namespace FullWorth.Tests.Services;

public sealed class StripeBillingPlanValidationTests
{
    private const string MonthlyPriceId = "price_billwatch_monthly_test";
    private const string YearlyPriceId = "price_billwatch_yearly_test";

    [Theory]
    [InlineData("price_other_product", false)]
    [InlineData(MonthlyPriceId, true)]
    [InlineData(YearlyPriceId, true)]
    public async Task CurrentSubscription_RecognizesOnlyConfiguredFullWorthPrices(
        string priceId,
        bool expected)
    {
        var userId = Guid.NewGuid();
        var periodEnd = DateTimeOffset.UtcNow.AddDays(30).ToUnixTimeSeconds();

        using var service = CreateService(
            request => request.RequestUri!.AbsolutePath switch
            {
                "/v1/customers/search" =>
                    JsonSerializer.Serialize(new
                    {
                        data = new[]
                        {
                            new
                            {
                                id = "cus_test",
                                metadata = new Dictionary<string, string>
                                {
                                    ["billwatch_user_id"] = userId.ToString("D")
                                }
                            }
                        }
                    }),
                "/v1/subscriptions" =>
                    JsonSerializer.Serialize(new
                    {
                        has_more = false,
                        data = new[]
                        {
                            new
                            {
                                id = "sub_test",
                                customer = "cus_test",
                                status = "active",
                                latest_invoice = new { status = "paid" },
                                current_period_end = periodEnd,
                                items = new
                                {
                                    data = new[] { new { price = new { id = priceId } } }
                                }
                            }
                        }
                    }),
                _ => throw new InvalidOperationException("Unexpected Stripe request.")
            });

        var state = await service.Billing.GetCurrentSubscriptionAsync(
            userId,
            "person@example.com",
            CancellationToken.None);

        Assert.Equal(expected, state?.IsEntitled(DateTimeOffset.UtcNow) == true);
        Assert.Equal(expected, state is not null);
    }

    [Theory]
    [InlineData("month", true)]
    [InlineData("year", false)]
    public async Task ConfiguredMonthlyPrice_MustBeAnActiveMonthlyRecurringPrice(
        string providerInterval,
        bool expectedValid)
    {
        using var service = CreateService(
            request => request.RequestUri!.AbsolutePath switch
            {
                "/v1/prices/price_billwatch_monthly_test" =>
                    JsonSerializer.Serialize(new
                    {
                        id = MonthlyPriceId,
                        active = true,
                        unit_amount = 999,
                        currency = "usd",
                        type = "recurring",
                        billing_scheme = "per_unit",
                        recurring = new { usage_type = "licensed", interval = providerInterval, interval_count = 1 }
                    }),
                "/v1/prices/price_billwatch_yearly_test" =>
                    JsonSerializer.Serialize(new
                    {
                        id = YearlyPriceId,
                        active = true,
                        unit_amount = 9999,
                        currency = "usd",
                        type = "recurring",
                        billing_scheme = "per_unit",
                        recurring = new { usage_type = "licensed", interval = "year", interval_count = 1 }
                    }),
                _ => throw new InvalidOperationException("Unexpected Stripe request.")
            });

        if (expectedValid)
        {
            var plans = await service.Billing.GetPlansAsync(CancellationToken.None);
            Assert.Collection(
                plans,
                monthly => Assert.Equal("monthly", monthly.BillingInterval),
                yearly => Assert.Equal("yearly", yearly.BillingInterval));
        }
        else
        {
            await Assert.ThrowsAsync<StripeBillingException>(
                () => service.Billing.GetPlansAsync(CancellationToken.None));
        }
    }

    [Fact]
    public async Task Checkout_RejectsMisconfiguredPriceBeforeCreatingCustomer()
    {
        using var service = CreateService(
            request => request.RequestUri!.AbsolutePath switch
            {
                "/v1/prices/price_billwatch_monthly_test" =>
                    JsonSerializer.Serialize(new
                    {
                        id = MonthlyPriceId,
                        active = false,
                        unit_amount = 999,
                        currency = "usd",
                        type = "recurring",
                        billing_scheme = "per_unit",
                        recurring = new { usage_type = "licensed", interval = "month", interval_count = 1 }
                    }),
                _ => throw new InvalidOperationException(
                    "Checkout must stop before creating a customer or session.")
            });

        await Assert.ThrowsAsync<StripeBillingException>(
            () => service.Billing.CreateCheckoutUrlAsync(
                Guid.NewGuid(),
                "person@example.com",
                "monthly",
                CancellationToken.None));
    }

    [Theory]
    [InlineData("monthly", null)]
    [InlineData("monthly", "null")]
    [InlineData("monthly", "0")]
    [InlineData("monthly", "-1")]
    [InlineData("monthly", "3")]
    [InlineData("monthly", "12")]
    [InlineData("monthly", "\"1\"")]
    [InlineData("monthly", "true")]
    [InlineData("monthly", "1.5")]
    [InlineData("yearly", null)]
    [InlineData("yearly", "null")]
    [InlineData("yearly", "0")]
    [InlineData("yearly", "-1")]
    [InlineData("yearly", "2")]
    [InlineData("yearly", "\"1\"")]
    [InlineData("yearly", "false")]
    [InlineData("yearly", "1.5")]
    public async Task NonSinglePeriodPrice_IsRejectedForDisplayAndCheckoutBeforeCustomerAccess(
        string billingInterval,
        string? intervalCountJson)
    {
        var rejectedPriceId = billingInterval == "yearly" ? YearlyPriceId : MonthlyPriceId;
        var priceReads = 0;

        using var service = CreateService(request =>
        {
            var path = request.RequestUri!.AbsolutePath;
            if (path != $"/v1/prices/{MonthlyPriceId}" &&
                path != $"/v1/prices/{YearlyPriceId}")
            {
                throw new InvalidOperationException(
                    "Invalid cadence must stop before customer, subscription or checkout access.");
            }

            priceReads++;
            var id = path.EndsWith(YearlyPriceId, StringComparison.Ordinal)
                ? YearlyPriceId
                : MonthlyPriceId;
            var recurring = new Dictionary<string, object?>
            {
                ["interval"] = id == YearlyPriceId ? "year" : "month",
                ["usage_type"] = "licensed"
            };
            var countJson = id == rejectedPriceId ? intervalCountJson : "1";
            if (countJson is not null)
            {
                using var countDocument = JsonDocument.Parse(countJson);
                recurring["interval_count"] = countDocument.RootElement.Clone();
            }

            return JsonSerializer.Serialize(new
            {
                id,
                active = true,
                unit_amount = id == YearlyPriceId ? 9999 : 999,
                currency = "usd",
                type = "recurring",
                billing_scheme = "per_unit",
                recurring
            });
        });

        await Assert.ThrowsAsync<StripeBillingException>(
            () => service.Billing.GetPlansAsync(CancellationToken.None));
        var displayReads = priceReads;
        Assert.Equal(billingInterval == "yearly" ? 2 : 1, displayReads);

        await Assert.ThrowsAsync<StripeBillingException>(
            () => service.Billing.CreateCheckoutUrlAsync(
                Guid.NewGuid(),
                "person@example.com",
                billingInterval,
                CancellationToken.None));
        Assert.Equal(displayReads + 1, priceReads);
        Assert.Empty(await service.Db.SubscriptionEntitlements.ToListAsync());
        Assert.Empty(await service.Db.StripeWebhookEvents.ToListAsync());
    }

    public static IEnumerable<object[]> UnapprovedPriceShapes()
    {
        foreach (var billingInterval in new[] { "monthly", "yearly" })
        foreach (var fault in new[] { "amount", "currency", "type", "scheme", "usage", "transform", "custom", "meter", "defaulttrial" })
            yield return [billingInterval, fault];
    }

    [Theory]
    [MemberData(nameof(UnapprovedPriceShapes))]
    public async Task UnapprovedPriceCannotReachCheckoutOrPlanDisplay(string billingInterval, string fault)
    {
        var rejectedPriceId = billingInterval == "yearly" ? YearlyPriceId : MonthlyPriceId;
        using var service = CreateService(request =>
        {
            var path = request.RequestUri!.AbsolutePath;
            if (path != $"/v1/prices/{MonthlyPriceId}" && path != $"/v1/prices/{YearlyPriceId}")
                throw new InvalidOperationException("Unapproved price must stop before customer or checkout requests.");
            var yearly = path.EndsWith(YearlyPriceId, StringComparison.Ordinal);
            var id = yearly ? YearlyPriceId : MonthlyPriceId;
            var recurring = new Dictionary<string, object?>
            {
                ["interval"] = yearly ? "year" : "month",
                ["interval_count"] = 1,
                ["usage_type"] = "licensed"
            };
            var price = new Dictionary<string, object?>
            {
                ["id"] = id,
                ["active"] = true,
                ["unit_amount"] = yearly ? 9999 : 999,
                ["currency"] = "usd",
                ["type"] = "recurring",
                ["billing_scheme"] = "per_unit",
                ["recurring"] = recurring
            };

            if (id == rejectedPriceId)
            {
                switch (fault)
                {
                    case "amount": price["unit_amount"] = yearly ? 10000 : 1000; break;
                    case "currency": price["currency"] = "eur"; break;
                    case "type": price["type"] = "one_time"; break;
                    case "scheme": price["billing_scheme"] = "tiered"; break;
                    case "usage": recurring["usage_type"] = "metered"; break;
                    case "transform": price["transform_quantity"] = new { divide_by = 2, round = "down" }; break;
                    case "custom": price["custom_unit_amount"] = new { minimum = 1 }; break;
                    case "meter": recurring["meter"] = "mtr_test"; break;
                    case "defaulttrial": recurring["trial_period_days"] = 7; break;
                }
            }

            return JsonSerializer.Serialize(price);
        });

        await Assert.ThrowsAsync<StripeBillingException>(() =>
            service.Billing.GetPlansAsync(CancellationToken.None));
        await Assert.ThrowsAsync<StripeBillingException>(() =>
            service.Billing.CreateCheckoutUrlAsync(
                Guid.NewGuid(), "synthetic@example.invalid", billingInterval, CancellationToken.None));
    }

    [Fact]
    public async Task DelayedActiveWebhook_ReconcilesCurrentCanceledState()
    {
        var userId = Guid.NewGuid();
        var periodEnd = DateTimeOffset.UtcNow.AddDays(30).ToUnixTimeSeconds();

        var providerCalls = 0;
        var currentSubscription = new
        {
            id = "sub_test",
            customer = "cus_test",
            status = "canceled",
            current_period_end = periodEnd,
            items = new { data = new[] { new { price = new { id = MonthlyPriceId } } } }
        };

        using var service = CreateService(
            request =>
            {
                providerCalls++;

                return request.RequestUri!.AbsolutePath switch
                {
                    "/v1/customers/search" =>
                        JsonSerializer.Serialize(new
                        {
                            data = new[]
                            {
                                new
                                {
                                    id = "cus_test",
                                    metadata = new Dictionary<string, string>
                                    {
                                        ["billwatch_user_id"] = userId.ToString("D")
                                    }
                                }
                            }
                        }),
                    "/v1/subscriptions/sub_test" => JsonSerializer.Serialize(currentSubscription),
                    "/v1/customers/cus_test" => JsonSerializer.Serialize(new
                    {
                        id = "cus_test",
                        metadata = new { billwatch_user_id = userId.ToString("D") }
                    }),
                    "/v1/subscriptions" => JsonSerializer.Serialize(new { data = new[] { currentSubscription }, has_more = false }),
                    _ => throw new InvalidOperationException(
                        "Unexpected Stripe request.")
                };
            });

        service.Db.Users.Add(new ApplicationUser
        {
            Id = userId,
            UserName = "person@example.com",
            Email = "person@example.com"
        });
        service.Db.SubscriptionEntitlements.Add(new SubscriptionEntitlementEntity
        {
            UserId = userId,
            Tier = FullWorthSubscriptionTier.Standard,
            Source = SubscriptionEntitlementSource.Paid,
            StartsAtUtc = DateTimeOffset.UtcNow.AddDays(-1),
            EndsAtUtc = DateTimeOffset.UtcNow.AddDays(30),
            CreatedAtUtc = DateTimeOffset.UtcNow.AddDays(-1),
            UpdatedAtUtc = DateTimeOffset.UtcNow.AddDays(-1)
        });
        await service.Db.SaveChangesAsync();

        var payload = JsonSerializer.Serialize(new
        {
            id = "evt_delayedactivetest",
            type = "customer.subscription.updated",
            data = new
            {
                @object = new
                {
                    id = "sub_test",
                    customer = "cus_test",
                    status = "active",
                    metadata = new Dictionary<string, string>
                    {
                        ["billwatch_user_id"] = userId.ToString("D")
                    }
                }
            }
        });
        var signature = CreateWebhookSignature(payload);

        await service.Billing.HandleWebhookAsync(
            payload,
            signature,
            CancellationToken.None);

        await service.Billing.HandleWebhookAsync(
            payload,
            signature,
            CancellationToken.None);

        var entitlement = await service.Db.SubscriptionEntitlements.SingleAsync();
        Assert.True(entitlement.IsRevoked);
        Assert.Equal(4, providerCalls);
        Assert.Single(await service.Db.StripeWebhookEvents.ToListAsync());
    }

    [Fact]
    public async Task CompletedWebhook_ReplaySkipsProcessingAndRetainsOneReceipt()
    {
        var providerCalls = 0;

        using var service = CreateService(
            _ =>
            {
                providerCalls++;
                throw new InvalidOperationException(
                    "An unhandled event must not call Stripe.");
            });

        var payload = JsonSerializer.Serialize(new
        {
            id = "evt_replaytest",
            type = "invoice.created",
            data = new
            {
                @object = new { }
            }
        });

        var signature = CreateWebhookSignature(payload);

        await service.Billing.HandleWebhookAsync(
            payload,
            signature,
            CancellationToken.None);

        await service.Billing.HandleWebhookAsync(
            payload,
            signature,
            CancellationToken.None);

        var receipt = await service.Db.StripeWebhookEvents.SingleAsync();

        Assert.Equal("evt_replaytest", receipt.EventId);
        Assert.Equal(0, providerCalls);
    }

    [Fact]
    public async Task CompletedWebhook_PrunesExpiredReceipts()
    {
        using var service = CreateService(
            _ => throw new InvalidOperationException(
                "An unhandled event must not call Stripe."));

        service.Db.StripeWebhookEvents.Add(
            new StripeWebhookEventEntity
            {
                EventId = "evt_expiredtest",
                ProcessedAtUtc = DateTimeOffset.UtcNow.AddDays(-33)
            });
        await service.Db.SaveChangesAsync();

        var payload = JsonSerializer.Serialize(new
        {
            id = "evt_currenttest",
            type = "invoice.created",
            data = new
            {
                @object = new { }
            }
        });

        await service.Billing.HandleWebhookAsync(
            payload,
            CreateWebhookSignature(payload),
            CancellationToken.None);

        var receipts = await service.Db.StripeWebhookEvents
            .AsNoTracking()
            .ToListAsync();

        Assert.Collection(
            receipts,
            receipt => Assert.Equal("evt_currenttest", receipt.EventId));
    }

    [Fact]
    public async Task ProviderNetworkFailure_UsesControlledBillingError()
    {
        using var service = CreateService(
            _ => throw new HttpRequestException("provider unavailable"));

        var exception = await Assert.ThrowsAsync<StripeBillingException>(
            () => service.Billing.GetPlansAsync(CancellationToken.None));

        Assert.DoesNotContain(
            "provider unavailable",
            exception.Message,
            StringComparison.Ordinal);
    }

    private static string CreateWebhookSignature(
        string payload)
    {
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var signature = Convert.ToHexString(
            HMACSHA256.HashData(
                Encoding.UTF8.GetBytes("whsec_billwatch_test"),
                Encoding.UTF8.GetBytes($"{timestamp}.{payload}")))
            .ToLowerInvariant();

        return $"t={timestamp},v1={signature}";
    }

    private static TestService CreateService(Func<HttpRequestMessage, string> respond)
    {
        var client = new HttpClient(new StubHandler(respond));
        var db = new FullWorthDbContext(
            new DbContextOptionsBuilder<FullWorthDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
                .Options);
        var options = new StripeBillingOptions
        {
            Enabled = true,
            SecretKey = "sk_test_billwatch",
            WebhookSecret = "whsec_billwatch_test",
            MonthlyPriceId = MonthlyPriceId,
            YearlyPriceId = YearlyPriceId,
            PublicWebBaseUrl = "https://billbeacon.net"
        };

        return new TestService(
            new StripeBillingService(
                client,
                options,
                db,
                new IdentityUserExistenceGateway(db),
                TimeProvider.System),
            client,
            db);
    }

    private sealed record TestService(
        StripeBillingService Billing,
        HttpClient Client,
        FullWorthDbContext Db) : IDisposable
    {
        public void Dispose()
        {
            Client.Dispose();
            Db.Dispose();
        }
    }

    private sealed class StubHandler(Func<HttpRequestMessage, string> respond)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(respond(request), Encoding.UTF8, "application/json")
            });
        }
    }
}
