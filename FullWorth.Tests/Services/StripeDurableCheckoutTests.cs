using System.Net;
using System.Net.Http.Json;
using FullWorth.API.Data;
using FullWorth.API.Data.Entities;
using FullWorth.API.Services.Identity;
using FullWorth.API.Services.Subscriptions;
using FullWorth.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace FullWorth.Tests.Services;

public sealed class StripeDurableCheckoutTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task LostPostResponse_ReopenedContextRecoversOrReusesExactKey(bool providerCreatedSession)
    {
        var owner = Guid.NewGuid();
        var options = new DbContextOptionsBuilder<FullWorthDbContext>()
            .UseInMemoryDatabase($"durable-checkout-{Guid.NewGuid():N}").Options;
        var clock = new FixedClock();
        using var provider = new Provider(owner, providerCreatedSession);
        using var client = new HttpClient(provider, disposeHandler: false);
        await using (var db = new FullWorthDbContext(options))
        {
            db.Users.Add(new ApplicationUser { Id = owner, UserName = owner.ToString("D") });
            await db.SaveChangesAsync();
            await Assert.ThrowsAsync<StripeBillingException>(() =>
                Billing(db, client, clock).CreateCheckoutUrlAsync(owner, "fixture@example.invalid", "monthly", CancellationToken.None));
            var saved = Assert.Single(await db.StripeCheckoutAttempts.AsNoTracking().ToListAsync());
            Assert.Null(saved.SessionId);
            Assert.Equal(provider.Keys[0], saved.IdempotencyKey);
        }

        await using (var reopened = new FullWorthDbContext(options))
        {
            var billing = Billing(reopened, client, clock);
            // No other plan may turn uncertainty into a second checkout.
            await Assert.ThrowsAsync<StripeBillingException>(() =>
                billing.CreateCheckoutUrlAsync(owner, "fixture@example.invalid", "yearly", CancellationToken.None));
            Assert.Single(provider.Keys);
            var url = await billing.CreateCheckoutUrlAsync(owner, "fixture@example.invalid", "monthly", CancellationToken.None);
            Assert.Equal("https://checkout.stripe.com/synthetic", url);
            var saved = Assert.Single(await reopened.StripeCheckoutAttempts.AsNoTracking().ToListAsync());
            Assert.Equal("cs_test_fixture", saved.SessionId);
            Assert.Equal(provider.Keys[0], saved.IdempotencyKey);
            Assert.Equal(providerCreatedSession ? 1 : 2, provider.Keys.Count);
            Assert.All(provider.Keys, key => Assert.Equal(provider.Keys[0], key));
            Assert.All(provider.Forms, form => Assert.Equal(provider.Forms[0], form));
        }
    }

    [Fact]
    public async Task MissingIdentityOrBusyAccountCannotMutateProvider()
    {
        var owner = Guid.NewGuid();
        var options = new DbContextOptionsBuilder<FullWorthDbContext>()
            .UseInMemoryDatabase($"durable-checkout-{Guid.NewGuid():N}").Options;
        await using var db = new FullWorthDbContext(options);
        using var provider = new Provider(owner, true);
        using var client = new HttpClient(provider, disposeHandler: false);
        var clock = new FixedClock();
        var billing = Billing(db, client, clock);
        await Assert.ThrowsAsync<StripeBillingException>(() =>
            billing.CreateCheckoutUrlAsync(owner, "fixture@example.invalid", "monthly", CancellationToken.None));
        db.Users.Add(new ApplicationUser { Id = owner, UserName = owner.ToString("D") });
        await db.SaveChangesAsync();
        await using var lease = await StripeAccountOperationLease.TryAcquireAsync(db, owner);
        Assert.NotNull(lease);
        await Assert.ThrowsAsync<StripeBillingException>(() =>
            billing.CreateCheckoutUrlAsync(owner, "fixture@example.invalid", "monthly", CancellationToken.None));
        Assert.Empty(provider.Keys);
        Assert.Empty(await db.StripeCheckoutAttempts.ToListAsync());
    }

    private static StripeBillingService Billing(FullWorthDbContext db, HttpClient client, TimeProvider clock) =>
        new(client, new StripeBillingOptions
        {
            Enabled = true, SecretKey = "sk_test_fixture", WebhookSecret = "whsec_fixture",
            MonthlyPriceId = "price_monthly", YearlyPriceId = "price_yearly", PublicWebBaseUrl = "https://fullworth.org"
        }, db, new IdentityUserExistenceGateway(db), clock);

    private sealed class FixedClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 12, 21, 7, 0, 0, TimeSpan.Zero);
    }

    private sealed class Provider(Guid owner, bool createBeforeLoss) : HttpMessageHandler
    {
        private object? session;
        public List<string> Keys { get; } = [];
        public List<string> Forms { get; } = [];
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            var path = request.RequestUri!.AbsolutePath;
            object payload;
            switch (path)
            {
                case "/v1/prices/price_monthly":
                case "/v1/prices/price_yearly":
                    var yearly = path.EndsWith("yearly");
                    payload = new
                    {
                        id = yearly ? "price_yearly" : "price_monthly", active = true, currency = "usd",
                        unit_amount = yearly ? 9999 : 999, type = "recurring", billing_scheme = "per_unit",
                        recurring = new { interval = yearly ? "year" : "month", interval_count = 1, usage_type = "licensed" }
                    };
                    break;
                case "/v1/customers/search":
                    // Search deliberately lags; email list and exact Customer recover ownership.
                    payload = new { @object = "search_result", data = Array.Empty<object>(), has_more = false };
                    break;
                case "/v1/customers":
                    Assert.Equal(HttpMethod.Get, request.Method);
                    payload = new { @object = "list", data = new[] { StripeCheckoutFixturePayload.Customer("cus_fixture", owner) }, has_more = false };
                    break;
                case "/v1/customers/cus_fixture":
                    payload = StripeCheckoutFixturePayload.Customer("cus_fixture", owner);
                    break;
                case "/v1/subscriptions":
                    payload = StripeCheckoutFixturePayload.EmptyList();
                    break;
                case "/v1/checkout/sessions" when request.Method == HttpMethod.Get:
                    payload = new
                    {
                        @object = "list", has_more = false,
                        data = session is null || request.RequestUri.Query.Contains("status=complete", StringComparison.Ordinal)
                            ? Array.Empty<object>() : new[] { session }
                    };
                    break;
                case "/v1/checkout/sessions":
                    var form = await request.Content!.ReadAsStringAsync(token);
                    Forms.Add(form);
                    Keys.Add(request.Headers.GetValues("Idempotency-Key").Single());
                    if (createBeforeLoss || Keys.Count > 1)
                        session ??= StripeCheckoutFixturePayload.Open(form, "https://checkout.stripe.com/synthetic");
                    if (Keys.Count == 1)
                        throw new HttpRequestException("Synthetic lost checkout response.");
                    payload = session!;
                    break;
                default: throw new InvalidOperationException("Unexpected synthetic provider request: " + path);
            }
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(payload) };
        }
    }
}
