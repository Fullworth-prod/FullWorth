using System.Net;
using System.Net.Http.Json;
using FullWorth.API.Data;
using FullWorth.API.Data.Entities;
using FullWorth.API.Services.Contracts;
using FullWorth.API.Services.Subscriptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace FullWorth.Tests.Services;

public sealed class AccountStripeBillingDeletionGatewayTests
{
    [Theory]
    [InlineData("renewable", AccountBillingDeletionSafety.BillingUnresolved)]
    [InlineData("trial", AccountBillingDeletionSafety.BillingUnresolved)]
    [InlineData("scheduled", AccountBillingDeletionSafety.Clear)]
    [InlineData("scheduled_trial", AccountBillingDeletionSafety.Clear)]
    [InlineData("scheduled_modern", AccountBillingDeletionSafety.Clear)]
    [InlineData("scheduled_mixed", AccountBillingDeletionSafety.BillingUnresolved)]
    [InlineData("scheduled_unpaid", AccountBillingDeletionSafety.BillingUnresolved)]
    [InlineData("past_due", AccountBillingDeletionSafety.BillingUnresolved)]
    [InlineData("incomplete", AccountBillingDeletionSafety.BillingUnresolved)]
    [InlineData("paused", AccountBillingDeletionSafety.BillingUnresolved)]
    [InlineData("canceled", AccountBillingDeletionSafety.Clear)]
    [InlineData("incomplete_expired", AccountBillingDeletionSafety.Clear)]
    [InlineData("open_checkout", AccountBillingDeletionSafety.BillingUnresolved)]
    [InlineData("delayed_checkout", AccountBillingDeletionSafety.BillingUnresolved)]
    [InlineData("terminal_checkout", AccountBillingDeletionSafety.Clear)]
    [InlineData("open_invoice", AccountBillingDeletionSafety.BillingUnresolved)]
    [InlineData("draft_invoice", AccountBillingDeletionSafety.BillingUnresolved)]
    [InlineData("other_customer_same_email", AccountBillingDeletionSafety.Clear)]
    [InlineData("search_lag", AccountBillingDeletionSafety.BillingUnresolved)]
    [InlineData("duplicate_customer", AccountBillingDeletionSafety.BillingUnresolved)]
    [InlineData("paged_subscription", AccountBillingDeletionSafety.BillingUnresolved)]
    [InlineData("wrong_customer", AccountBillingDeletionSafety.Unverified)]
    [InlineData("wrong_mode", AccountBillingDeletionSafety.Unverified)]
    [InlineData("missing_history_customer", AccountBillingDeletionSafety.Unverified)]
    [InlineData("malformed_list", AccountBillingDeletionSafety.Unverified)]
    [InlineData("unavailable", AccountBillingDeletionSafety.Unverified)]
    public async Task DeletionRequiresReadOnlyProofNoPaymentOrCheckoutCanContinue(string scenario, AccountBillingDeletionSafety expected)
    {
        var userId = Guid.NewGuid();
        using var db = new FullWorthDbContext(new DbContextOptionsBuilder<FullWorthDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N")).Options);
        if (scenario == "missing_history_customer")
        {
            db.SubscriptionEntitlements.Add(new SubscriptionEntitlementEntity
            {
                UserId = userId, Source = SubscriptionEntitlementSource.Paid, StartsAtUtc = DateTimeOffset.UtcNow.AddDays(-7)
            });
            await db.SaveChangesAsync();
        }
        using var stripe = new Provider(userId, scenario);
        var gateway = new AccountStripeBillingDeletionGateway(db, stripe, Configuration(true, "sk_test_synthetic_deletion"));
        Assert.Equal(expected, await gateway.CheckAsync(userId, "synthetic@example.invalid"));
        Assert.All(stripe.Requests, request => Assert.Equal(HttpMethod.Get, request.Method));
        if (scenario == "other_customer_same_email") Assert.DoesNotContain(stripe.Requests, request => request.Path == "/v1/customers/cus_other");
        if (scenario == "duplicate_customer") Assert.Contains(stripe.Requests, request => request.Path == "/v1/customers/cus_second");
        if (scenario == "paged_subscription") Assert.Contains(stripe.Requests, request => request.Query.Contains("starting_after=sub_old", StringComparison.Ordinal));
        Assert.Equal(scenario == "missing_history_customer" ? 1 : 0, await db.SubscriptionEntitlements.CountAsync());
    }

    [Theory]
    [InlineData(false, false, AccountBillingDeletionSafety.Clear)]
    [InlineData(false, true, AccountBillingDeletionSafety.Unverified)]
    [InlineData(true, false, AccountBillingDeletionSafety.Unverified)]
    public async Task MissingProviderCredentialCannotHideExistingBilling(bool enabled, bool paidHistory, AccountBillingDeletionSafety expected)
    {
        var userId = Guid.NewGuid();
        using var db = new FullWorthDbContext(new DbContextOptionsBuilder<FullWorthDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N")).Options);
        if (paidHistory)
        {
            db.SubscriptionEntitlements.Add(new SubscriptionEntitlementEntity
            { UserId = userId, Source = SubscriptionEntitlementSource.Paid, StartsAtUtc = DateTimeOffset.UtcNow.AddDays(-1) });
            await db.SaveChangesAsync();
        }
        using var stripe = new Provider(userId, "unavailable");
        var gateway = new AccountStripeBillingDeletionGateway(db, stripe, Configuration(enabled, ""));
        Assert.Equal(expected, await gateway.CheckAsync(userId, null));
        Assert.Empty(stripe.Requests);
    }

    [Fact]
    public async Task DisabledCheckoutDoesNotHideAStillRenewableSubscription()
    {
        var userId = Guid.NewGuid();
        using var db = new FullWorthDbContext(new DbContextOptionsBuilder<FullWorthDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N")).Options);
        using var stripe = new Provider(userId, "renewable");
        var gateway = new AccountStripeBillingDeletionGateway(db, stripe, Configuration(false, "sk_test_synthetic_deletion"));
        Assert.Equal(AccountBillingDeletionSafety.BillingUnresolved, await gateway.CheckAsync(userId, null));
        Assert.NotEmpty(stripe.Requests);
    }

    [Fact]
    public async Task UnboundReservationPreventsDeletionEvenWhenProviderSearchIsEmptyOrCredentialRemoved()
    {
        var owner = Guid.NewGuid();
        await using var db = new FullWorthDbContext(new DbContextOptionsBuilder<FullWorthDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N")).Options);
        var store = new StripeCheckoutAttemptStore(db, TimeProvider.System);
        await store.ReserveAsync(owner, "cus_test", false, "price_monthly", "monthly", 7, new string('a', 64));
        using var stripe = new Provider(owner, "missing_history_customer");
        var gateway = new AccountStripeBillingDeletionGateway(db, stripe, Configuration(true, "sk_test_fixture"));
        await using var lease = await gateway.TryAcquireAccountLeaseAsync(owner);
        Assert.NotNull(lease);
        Assert.Null(await StripeAccountOperationLease.TryAcquireAsync(db, owner));
        Assert.Equal(AccountBillingDeletionSafety.BillingUnresolved, await gateway.CheckAsync(owner, null));
        var noCredential = new AccountStripeBillingDeletionGateway(db, stripe, Configuration(false, ""));
        Assert.Equal(AccountBillingDeletionSafety.Unverified, await noCredential.CheckAsync(owner, null));
        Assert.Empty(stripe.Requests);
        Assert.NotNull(await store.ReadAsync(owner));
    }

    private static IConfiguration Configuration(bool enabled, string key) => new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["StripeBilling:Enabled"] = enabled.ToString(), ["StripeBilling:SecretKey"] = key
        }).Build();

    private sealed class Provider(Guid userId, string scenario) : HttpMessageHandler, IHttpClientFactory
    {
        private const long PeriodEnd = 1800604800;
        public List<(HttpMethod Method, string Path, string Query)> Requests { get; } = [];
        public HttpClient CreateClient(string name) => new(this, disposeHandler: false);

        private object Customer(string id, Guid owner) => new
        { id, @object = "customer", livemode = scenario == "wrong_mode", metadata = new { billwatch_user_id = owner } };
        private static object List(params object[] values) => new { @object = "list", data = values, has_more = false };
        private object Subscription(string customer, string id, string status, bool scheduled = false) => new
        {
            id, @object = "subscription", customer = scenario == "wrong_customer" ? "cus_other" : customer, livemode = false, status,
            cancel_at_period_end = scheduled && scenario != "scheduled_modern",
            cancel_at = scenario == "scheduled_modern" ? (long?)PeriodEnd : null,
            trial_end = PeriodEnd,
            items = new { has_more = false, data = scenario == "scheduled_mixed" ? new[] { new { current_period_end = PeriodEnd }, new { current_period_end = PeriodEnd + 1 } } : new[] { new { current_period_end = PeriodEnd } } },
            latest_invoice = new { @object = "invoice", customer, livemode = false, status = scenario == "scheduled_unpaid" ? "open" : "paid" }
        };
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var uri = request.RequestUri!;
            Requests.Add((request.Method, uri.AbsolutePath, uri.Query));
            Assert.Equal(HttpMethod.Get, request.Method);
            Assert.Equal("api.stripe.com", uri.Host);
            if (scenario == "unavailable") return Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
            var customer = uri.Query.Contains("customer=cus_second", StringComparison.Ordinal) ? "cus_second" : "cus_test";
            object payload = uri.AbsolutePath switch
            {
                "/v1/customers/search" => new
                {
                    @object = "search_result", has_more = false,
                    data = scenario is "other_customer_same_email" or "search_lag" or "missing_history_customer" ? Array.Empty<object>() :
                        scenario == "duplicate_customer" ? new[] { Customer("cus_test", userId), Customer("cus_second", userId) } : new[] { Customer("cus_test", userId) }
                },
                "/v1/customers" => scenario == "missing_history_customer" ? List() : scenario == "other_customer_same_email" ? List(Customer("cus_other", Guid.NewGuid())) : List(Customer("cus_test", userId)),
                "/v1/customers/cus_test" => Customer("cus_test", userId),
                "/v1/customers/cus_second" => Customer("cus_second", userId),
                "/v1/subscriptions" when scenario == "malformed_list" => new { @object = "list", data = Array.Empty<object>() },
                "/v1/subscriptions" when scenario == "paged_subscription" && !uri.Query.Contains("starting_after", StringComparison.Ordinal) => new
                { @object = "list", has_more = true, data = new[] { Subscription(customer, "sub_old", "canceled") } },
                "/v1/subscriptions" when scenario is "renewable" or "search_lag" or "paged_subscription" or "wrong_customer" => List(Subscription(customer, "sub_current", "active")),
                "/v1/subscriptions" when scenario == "duplicate_customer" => List(Subscription(customer, "sub_current", customer == "cus_second" ? "active" : "canceled")),
                "/v1/subscriptions" when scenario == "trial" => List(Subscription(customer, "sub_current", "trialing")),
                "/v1/subscriptions" when scenario is "scheduled" or "scheduled_mixed" or "scheduled_unpaid" or "scheduled_modern" => List(Subscription(customer, "sub_current", "active", true)),
                "/v1/subscriptions" when scenario == "scheduled_trial" => List(Subscription(customer, "sub_current", "trialing", true)),
                "/v1/subscriptions" when scenario is "canceled" or "incomplete_expired" or "past_due" or "incomplete" or "paused" => List(Subscription(customer, "sub_current", scenario)),
                "/v1/subscriptions" when scenario == "terminal_checkout" => List(Subscription(customer, "sub_current", "canceled")),
                "/v1/subscriptions" => List(),
                "/v1/checkout/sessions" when scenario == "open_checkout" && uri.Query.Contains("status=open", StringComparison.Ordinal) => List(new { id = "cs_test", @object = "checkout.session", customer, livemode = false, status = "open" }),
                "/v1/checkout/sessions" when (scenario is "delayed_checkout" or "terminal_checkout") && uri.Query.Contains("status=complete", StringComparison.Ordinal) => List(new { id = "cs_test", @object = "checkout.session", customer, livemode = false, status = "complete", mode = "subscription", payment_status = "unpaid", subscription = scenario == "terminal_checkout" ? "sub_current" : "sub_other" }),
                "/v1/checkout/sessions" => List(),
                "/v1/invoices" when scenario == "open_invoice" && uri.Query.Contains("status=open", StringComparison.Ordinal) => List(new { id = "in_test", @object = "invoice", customer, livemode = false, status = "open", amount_remaining = 999 }),
                "/v1/invoices" when scenario == "draft_invoice" && uri.Query.Contains("status=draft", StringComparison.Ordinal) => List(new { id = "in_test", @object = "invoice", customer, livemode = false, status = "draft", amount_remaining = 999 }),
                "/v1/invoices" => List(),
                _ => throw new InvalidOperationException("Unexpected Stripe request.")
            };
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(payload) });
        }
    }
}
