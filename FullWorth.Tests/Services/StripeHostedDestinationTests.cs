using FullWorth.API.Data.Entities;
using FullWorth.Tests.Infrastructure;
using System.Net;
using System.Net.Http.Json;
using FullWorth.API.Data;
using FullWorth.API.Services.Identity;
using FullWorth.API.Services.Subscriptions;
using Microsoft.EntityFrameworkCore;

namespace FullWorth.Tests.Services;

public sealed class StripeHostedDestinationTests
{
    public static IEnumerable<object?[]> Destinations()
    {
        foreach (var checkout in new[] { true, false })
        {
            var host = checkout ? "checkout.stripe.com" : "billing.stripe.com";
            var oppositeHost = checkout ? "billing.stripe.com" : "checkout.stripe.com";
            yield return [checkout, $"https://{host}/synthetic#opaque", true];
            yield return [checkout, $"https://{host}:443/synthetic", true];
            foreach (var url in new string?[]
            {
                "https://example.test/fake",
                $"https://{oppositeHost}/synthetic",
                $"https://{host}.example.test/path",
                $"https://{host}@example.test/path",
                $"https://synthetic@{host}/path",
                $"https://{host}:444/path",
                $"https://{host}./path",
                $"http://{host}/path",
                $" https://{host}/path",
                $"https://{host}/path\\other",
                $"https://{host}/path with space",
                null
            })
                yield return [checkout, url, false];
        }
    }

    [Theory]
    [MemberData(nameof(Destinations))]
    public async Task CheckoutAndPortalRequireTheirOwnApprovedStripeOrigin(
        bool checkout, string? destination, bool expectedValid)
    {
        var userId = Guid.NewGuid();
        using var db = new FullWorthDbContext(new DbContextOptionsBuilder<FullWorthDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N")).Options);
        db.Users.Add(new ApplicationUser { Id = userId, UserName = userId.ToString("N") });
        await db.SaveChangesAsync();
        using var client = new HttpClient(new ProviderHandler(userId, destination));
        var service = new StripeBillingService(client, new StripeBillingOptions
        {
            Enabled = true,
            SecretKey = "sk_test_synthetic_hosted_destination",
            WebhookSecret = "whsec_synthetic_hosted_destination",
            MonthlyPriceId = "price_month",
            YearlyPriceId = "price_year",
            PublicWebBaseUrl = "https://fullworth.org"
        }, db, new IdentityUserExistenceGateway(db), TimeProvider.System);

        Task<string> RedirectAsync() => checkout
            ? service.CreateCheckoutUrlAsync(userId, "synthetic@example.invalid", "monthly", CancellationToken.None)
            : service.CreatePortalUrlAsync(userId, "synthetic@example.invalid", CancellationToken.None);

        if (expectedValid)
            Assert.Equal(destination, await RedirectAsync());
        else
        {
            var error = await Assert.ThrowsAsync<StripeBillingException>(RedirectAsync);
            Assert.Contains("did not return a valid", error.Message);
            Assert.DoesNotContain("example.test", error.Message);
        }
    }

    [Fact]
    public async Task CheckoutReadsNewCustomerDirectlyEvenIfSearchHasNotIndexedIt()
    {
        var userId = Guid.NewGuid();
        using var db = new FullWorthDbContext(new DbContextOptionsBuilder<FullWorthDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N")).Options);
        db.Users.Add(new ApplicationUser { Id = userId, UserName = userId.ToString("N") });
        await db.SaveChangesAsync();
        using var handler = new ProviderHandler(userId, "https://checkout.stripe.com/c/pay/synthetic", newCustomer: true);
        using var client = new HttpClient(handler, disposeHandler: false);
        var service = new StripeBillingService(client, new StripeBillingOptions
        {
            Enabled = true,
            SecretKey = "sk_test_synthetic_hosted_destination",
            WebhookSecret = "whsec_synthetic_hosted_destination",
            MonthlyPriceId = "price_month",
            YearlyPriceId = "price_year",
            PublicWebBaseUrl = "https://fullworth.org"
        }, db, new IdentityUserExistenceGateway(db), TimeProvider.System);

        var result = await service.CreateCheckoutUrlAsync(userId, "synthetic@example.invalid", "monthly", CancellationToken.None);
        Assert.Equal("https://checkout.stripe.com/c/pay/synthetic", result);
        Assert.Equal(1, handler.SearchRequests);
        Assert.Equal(1, handler.CustomerCreates);
        Assert.Equal($"fullworth-trial-customer-v1-{userId:D}", handler.CustomerIdempotencyKey);
        Assert.Contains("customer=cus_new", handler.SubscriptionQuery ?? "");
    }

    private sealed class ProviderHandler(Guid userId, string? destination, bool newCustomer = false) : HttpMessageHandler
    {
        public int SearchRequests { get; private set; }
        public int CustomerCreates { get; private set; }
        public string? CustomerIdempotencyKey { get; private set; }
        public string? SubscriptionQuery { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.RequestUri!.AbsolutePath == "/v1/customers/search") SearchRequests++;
            if (request.RequestUri.AbsolutePath == "/v1/customers" && request.Method == HttpMethod.Post)
            {
                CustomerCreates++;
                CustomerIdempotencyKey = request.Headers.TryGetValues("Idempotency-Key", out var keys)
                    ? keys.Single() : null;
            }
            if (request.RequestUri.AbsolutePath == "/v1/subscriptions")
                SubscriptionQuery = request.RequestUri.Query;

            object payload = request.RequestUri!.AbsolutePath switch
            {
                "/v1/prices/price_month" => new
                {
                    id = "price_month", active = true, currency = "usd", unit_amount = 999,
                    type = "recurring", billing_scheme = "per_unit",
                    recurring = new { interval = "month", interval_count = 1, usage_type = "licensed" }
                },
                "/v1/customers/search" when newCustomer => new { @object = "search_result", has_more = false, data = Array.Empty<object>() },
                "/v1/customers" when request.Method == HttpMethod.Get => StripeCheckoutFixturePayload.EmptyList(),
                "/v1/customers" when request.Method == HttpMethod.Post => StripeCheckoutFixturePayload.Customer("cus_new", userId),
                "/v1/customers/search" => new
                {
                    @object = "search_result", has_more = false,
                    data = new[] { StripeCheckoutFixturePayload.Customer("cus_test", userId) }
                },
                "/v1/customers/cus_new" => StripeCheckoutFixturePayload.Customer("cus_new", userId),
                "/v1/customers/cus_test" => StripeCheckoutFixturePayload.Customer("cus_test", userId),
                "/v1/subscriptions" => new { data = Array.Empty<object>(), has_more = false },
                "/v1/checkout/sessions" when request.Method == HttpMethod.Get => StripeCheckoutFixturePayload.EmptyList(),
                "/v1/checkout/sessions" => StripeCheckoutFixturePayload.Open(await request.Content!.ReadAsStringAsync(cancellationToken), destination),
                "/v1/billing_portal/sessions" => new { url = destination },
                _ => throw new InvalidOperationException("Unexpected provider request.")
            };

            return new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(payload) };
        }
    }
}
