using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FullWorth.API.Data;
using FullWorth.API.Services.Identity;
using FullWorth.API.Services.Subscriptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FullWorth.Tests.Services;

public sealed class StripeChargeRiskResolverTests
{
    public static IEnumerable<object[]> VersionsAndEvents()
    {
        foreach (var modern in new[] { false, true })
        foreach (var eventType in new[]
        {
            "charge.refunded", "charge.dispute.created", "radar.early_fraud_warning.created"
        })
            yield return [modern, eventType];
    }

    [Theory]
    [MemberData(nameof(VersionsAndEvents))]
    public async Task VerifiedChargeGraphTriggersOperatorReviewAndReplaySkipsProviderWork(
        bool modern, string eventType)
    {
        using var graph = new Graph(modern);
        using var fixture = new Fixture(graph);
        var payload = JsonSerializer.Serialize(new
        {
            id = "evt_riskreview",
            type = eventType,
            data = new
            {
                @object = eventType == "charge.refunded"
                    ? new { id = "ch_test", charge = (string?)null, payment_intent = "pi_test" }
                    : new { id = "dp_test", charge = (string?)"ch_test", payment_intent = "pi_test" }
            }
        });
        await fixture.DeliverAsync(payload);

        Assert.Single(fixture.Logger.Messages);
        Assert.Contains(eventType, fixture.Logger.Messages[0]);
        Assert.Contains("evt_riskreview", fixture.Logger.Messages[0]);
        Assert.Contains("sub_verified", fixture.Logger.Messages[0]);
        Assert.DoesNotContain("cus_owner", fixture.Logger.Messages[0]);
        Assert.Empty(await fixture.Db.SubscriptionEntitlements.ToListAsync());
        Assert.Equal(1, await fixture.Db.StripeWebhookEvents.CountAsync());
        Assert.Contains("GET charges/ch_test", graph.Calls);
        Assert.Contains("GET invoices/in_first", graph.Calls);
        Assert.Contains("GET subscriptions/sub_verified", graph.Calls);
        if (modern)
        {
            Assert.Contains(graph.Calls, call => call.Contains("invoice_payments?") &&
                call.Contains("payment%5Btype%5D=payment_intent") &&
                call.Contains("payment%5Bpayment_intent%5D=pi_test") &&
                call.Contains("status=paid"));
            Assert.Contains(graph.Calls, call => call.Contains("starting_after=inpay_first"));
            Assert.Contains("GET invoices/in_second", graph.Calls);
            Assert.Contains("GET subscriptions/sub_other", graph.Calls);
            Assert.DoesNotContain("sub_other", fixture.Logger.Messages[0]);
            Assert.Equal(1, graph.Calls.Count(call => call == "GET invoices/in_first"));
        }

        var calls = graph.Calls.Count;
        await fixture.DeliverAsync(payload);
        Assert.Single(fixture.Logger.Messages);
        Assert.Equal(calls, graph.Calls.Count);
        Assert.Equal(1, await fixture.Db.StripeWebhookEvents.CountAsync());
    }

    [Theory]
    [InlineData("wronginvoice")]
    [InlineData("wrongcustomer")]
    [InlineData("wrongpayment")]
    [InlineData("repeatcursor")]
    [InlineData("conflictingparent")]
    public async Task ContradictoryOrIncompleteGraphLeavesNoReceiptForRetry(string failure)
    {
        using var graph = new Graph(modern: true, failure);
        using var fixture = new Fixture(graph);
        var payload = """
            {"id":"evt_invalidrisk","type":"charge.dispute.created","data":{"object":{"id":"dp_test","charge":"ch_test"}}}
            """;
        await Assert.ThrowsAsync<StripeBillingException>(() => fixture.DeliverAsync(payload));
        Assert.Empty(await fixture.Db.StripeWebhookEvents.ToListAsync());
        Assert.Empty(await fixture.Db.SubscriptionEntitlements.ToListAsync());
        Assert.Empty(fixture.Logger.Messages);
    }

    [Fact]
    public async Task StandaloneChargeIsFlaggedForReviewWithoutAnyEntitlementMutation()
    {
        using var graph = new Graph(modern: false, "standalone");
        using var fixture = new Fixture(graph);
        await fixture.DeliverAsync("""
            {"id":"evt_standalonerisk","type":"charge.refunded","data":{"object":{"id":"ch_test"}}}
            """);
        Assert.Single(fixture.Logger.Messages);
        Assert.Contains("no verified FullWorth subscription resolved", fixture.Logger.Messages[0]);
        Assert.Single(graph.Calls);
        Assert.Empty(await fixture.Db.SubscriptionEntitlements.ToListAsync());
        Assert.Equal(1, await fixture.Db.StripeWebhookEvents.CountAsync());
    }

    private sealed class Graph(bool modern, string? failure = null) : HttpMessageHandler
    {
        public List<string> Calls { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.Method != HttpMethod.Get)
                throw new InvalidOperationException("Risk review may only read Stripe.");
            var uri = request.RequestUri!;
            var path = uri.AbsolutePath["/v1/".Length..];
            Calls.Add("GET " + path + uri.Query);

            var json = path switch
            {
                "charges/ch_test" => failure == "standalone"
                    ? """{"id":"ch_test","customer":"cus_owner","invoice":null}"""
                    : modern
                        ? """{"id":"ch_test","customer":"cus_owner","payment_intent":"pi_test"}"""
                        : """{"id":"ch_test","customer":"cus_owner","invoice":"in_first"}""",
                "invoice_payments" when !uri.Query.Contains("starting_after=", StringComparison.Ordinal)
                    => InvoicePayments("inpay_first", "in_first", hasMore: true,
                        paymentIntent: failure == "wrongpayment" ? "pi_wrong" : "pi_test"),
                "invoice_payments" when failure == "repeatcursor"
                    => InvoicePayments("inpay_first", "in_first", hasMore: true),
                "invoice_payments" => """
                    {"has_more":false,"data":[
                      {"id":"inpay_second","invoice":"in_second","status":"paid","payment":{"type":"payment_intent","payment_intent":"pi_test"}},
                      {"id":"inpay_third","invoice":"in_first","status":"paid","payment":{"type":"payment_intent","payment_intent":"pi_test"}}
                    ]}
                    """,
                "invoices/in_first" => failure switch
                {
                    "wronginvoice" => """{"id":"in_wrong","customer":"cus_owner"}""",
                    "wrongcustomer" => """{"id":"in_first","customer":"cus_wrong"}""",
                    "conflictingparent" => """{"id":"in_first","customer":"cus_owner","subscription":"sub_conflict","parent":{"type":"subscription_details","subscription_details":{"subscription":"sub_verified"}}}""",
                    _ => modern
                        ? """{"id":"in_first","customer":"cus_owner","parent":{"type":"subscription_details","subscription_details":{"subscription":"sub_verified"}}}"""
                        : """{"id":"in_first","customer":"cus_owner","subscription":"sub_verified"}"""
                },
                "invoices/in_second" =>
                    """{"id":"in_second","customer":"cus_owner","parent":{"type":"subscription_details","subscription_details":{"subscription":"sub_other"}}}""",
                "subscriptions/sub_verified" =>
                    """{"id":"sub_verified","customer":"cus_owner","items":{"data":[{"price":{"id":"price_month"}}]}}""",
                "subscriptions/sub_other" =>
                    """{"id":"sub_other","customer":"cus_owner","items":{"data":[{"price":{"id":"price_other"}}]}}""",
                _ => throw new InvalidOperationException("Unexpected provider request.")
            };

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            });
        }

        private static string InvoicePayments(
            string id, string invoice, bool hasMore, string paymentIntent = "pi_test") =>
            JsonSerializer.Serialize(new
            {
                has_more = hasMore,
                data = new[]
                {
                    new { id, invoice, status = "paid", payment = new { type = "payment_intent", payment_intent = paymentIntent } }
                }
            });
    }

    private sealed class Fixture : IDisposable
    {
        private const string SigningSecret = "whsec_synthetic_risk";
        private static readonly DateTimeOffset Now =
            new(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);
        private readonly HttpClient client;
        private readonly StripeBillingService billing;
        public FullWorthDbContext Db { get; }
        public CapturingLogger Logger { get; } = new();

        public Fixture(Graph graph)
        {
            client = new HttpClient(graph, disposeHandler: false);
            Db = new FullWorthDbContext(new DbContextOptionsBuilder<FullWorthDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString("N")).Options);
            billing = new StripeBillingService(client, new StripeBillingOptions
            {
                Enabled = true,
                SecretKey = "sk_test_synthetic_risk",
                WebhookSecret = SigningSecret,
                MonthlyPriceId = "price_month",
                YearlyPriceId = "price_year",
                PublicWebBaseUrl = "https://fullworth.org"
            }, Db, new IdentityUserExistenceGateway(Db), new FixedTime(), Logger);
        }

        public Task DeliverAsync(string payload)
        {
            var timestamp = Now.ToUnixTimeSeconds();
            var signature = Convert.ToHexString(HMACSHA256.HashData(
                Encoding.UTF8.GetBytes(SigningSecret),
                Encoding.UTF8.GetBytes($"{timestamp}.{payload}"))).ToLowerInvariant();
            return billing.HandleWebhookAsync(payload, $"t={timestamp},v1={signature}", CancellationToken.None);
        }

        public void Dispose()
        {
            client.Dispose();
            Db.Dispose();
        }

        private sealed class FixedTime : TimeProvider
        {
            public override DateTimeOffset GetUtcNow() => Now;
        }
    }

    private sealed class CapturingLogger : ILogger<StripeBillingService>
    {
        public List<string> Messages { get; } = [];
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state,
            Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (logLevel == LogLevel.Warning)
                Messages.Add(formatter(state, exception));
        }
    }
}
