using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FullWorth.API.Data;
using FullWorth.API.Data.Entities;
using FullWorth.API.Services.Identity;
using FullWorth.API.Services.Subscriptions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

internal static class StripeEntitlementConcurrencyChecks
{
    private const string MonthlyPrice = "price_fixture_monthly";
    private const string YearlyPrice = "price_fixture_yearly";
    private const string WebhookSecret = "whsec_synthetic_concurrency_fixture";
    private static readonly DateTimeOffset Now = new(2026, 12, 20, 12, 0, 0, TimeSpan.Zero);
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(20);

    public static async Task RunAsync(Func<FullWorthDbContext> createDb, string connectionString)
    {
        await CheckOldThenNewAsync(createDb, connectionString, firstIsWebhook: false);
        await CheckOldThenNewAsync(createDb, connectionString, firstIsWebhook: true);
        await CheckOldThenNewAsync(createDb, connectionString, firstIsWebhook: true, secondIsWebhook: true);
        await CheckDuplicateAsync(createDb, connectionString);
        await CheckDifferentUsersAsync(createDb);
        await CheckRetryAfterFailureAsync(createDb);
        Console.WriteLine("Stripe entitlement PostgreSQL: 6 isolated real-database concurrency and retry scenarios passed; no provider network.");
    }

    private static async Task<Guid> CreateUserAsync(Func<FullWorthDbContext> createDb)
    {
        var id = Guid.NewGuid();
        await using var db = createDb();
        db.Users.Add(new ApplicationUser { Id = id, UserName = "stripe-fixture-" + id.ToString("N") });
        await db.SaveChangesAsync();
        return id;
    }

    private static async Task CheckOldThenNewAsync(Func<FullWorthDbContext> createDb, string connectionString,
        bool firstIsWebhook, bool secondIsWebhook = false)
    {
        var userId = await CreateUserAsync(createDb);
        var firstEventId = EventId();
        var secondEventId = EventId();
        await using var firstDb = createDb();
        await using var secondDb = createDb();
        using var firstProvider = new Provider(userId, "active", pauseList: true);
        using var secondProvider = new Provider(userId, "canceled");
        using var firstClient = new HttpClient(firstProvider, disposeHandler: false);
        using var secondClient = new HttpClient(secondProvider, disposeHandler: false);
        var firstService = Service(firstDb, firstClient);
        var secondService = Service(secondDb, secondClient);
        var first = firstIsWebhook ? WebhookAsync(firstService, userId, firstEventId) : SyncAsync(firstService, userId);
        Task? second = null;
        try
        {
            await firstProvider.ListEntered.Task.WaitAsync(Timeout);
            second = !firstIsWebhook || secondIsWebhook
                ? WebhookAsync(secondService, userId, secondEventId) : SyncAsync(secondService, userId);
            await RequireAdvisoryWaitAsync(connectionString, secondProvider, second);
        }
        finally
        {
            firstProvider.Release.TrySetResult(true);
            await (second is null ? first : Task.WhenAll(first, second)).WaitAsync(Timeout);
        }
        await using var read = createDb();
        var entitlement = await read.SubscriptionEntitlements.SingleAsync(candidate => candidate.UserId == userId);
        Require(entitlement.IsRevoked && entitlement.EndsAtUtc == Now.AddDays(29),
            "A stale active provider read must not overwrite the later canceled reconciliation.");
        Require(secondProvider.ListEntered.Task.IsCompletedSuccessfully, "Later provider state must be read after the lock is released.");
        if (firstIsWebhook) Require(await read.StripeWebhookEvents.CountAsync(e => e.EventId == firstEventId) == 1, "First webhook receipt must commit once.");
        if (!firstIsWebhook || secondIsWebhook) Require(await read.StripeWebhookEvents.CountAsync(e => e.EventId == secondEventId) == 1, "Second webhook receipt must commit once.");
    }

    private static async Task CheckDuplicateAsync(Func<FullWorthDbContext> createDb, string connectionString)
    {
        var userId = await CreateUserAsync(createDb);
        var eventId = EventId();
        await using var firstDb = createDb();
        await using var secondDb = createDb();
        using var firstProvider = new Provider(userId, "active", pauseList: true);
        using var secondProvider = new Provider(userId, "active");
        using var firstClient = new HttpClient(firstProvider, disposeHandler: false);
        using var secondClient = new HttpClient(secondProvider, disposeHandler: false);
        var first = WebhookAsync(Service(firstDb, firstClient), userId, eventId);
        Task? second = null;
        try
        {
            await firstProvider.ListEntered.Task.WaitAsync(Timeout);
            second = WebhookAsync(Service(secondDb, secondClient), userId, eventId);
            await RequireAdvisoryWaitAsync(connectionString, secondProvider, second);
        }
        finally
        {
            firstProvider.Release.TrySetResult(true);
            await (second is null ? first : Task.WhenAll(first, second)).WaitAsync(Timeout);
        }
        await using var read = createDb();
        Require(await read.StripeWebhookEvents.CountAsync(eventReceipt => eventReceipt.EventId == eventId) == 1, "Concurrent duplicate event needs one transactional receipt.");
        Require(await read.SubscriptionEntitlements.CountAsync(entitlement => entitlement.UserId == userId) == 1, "Concurrent duplicate event needs one paid entitlement.");
        Require(!secondProvider.ListEntered.Task.IsCompleted, "Duplicate waiter must recheck the receipt before another current-state read.");
    }

    private static async Task CheckDifferentUsersAsync(Func<FullWorthDbContext> createDb)
    {
        var a = await CreateUserAsync(createDb); var b = await CreateUserAsync(createDb);
        await using var firstDb = createDb(); await using var secondDb = createDb();
        using var firstProvider = new Provider(a, "active", pauseList: true);
        using var secondProvider = new Provider(b, "active");
        using var firstClient = new HttpClient(firstProvider, disposeHandler: false);
        using var secondClient = new HttpClient(secondProvider, disposeHandler: false);
        var first = SyncAsync(Service(firstDb, firstClient), a);
        Task? second = null;
        try
        {
            await firstProvider.ListEntered.Task.WaitAsync(Timeout);
            second = SyncAsync(Service(secondDb, secondClient), b);
            await second.WaitAsync(Timeout);
            Require(!first.IsCompleted, "Independent user should complete while the first user holds its lock.");
        }
        finally
        {
            firstProvider.Release.TrySetResult(true);
            await (second is null ? first : Task.WhenAll(first, second)).WaitAsync(Timeout);
        }
        await using var read = createDb();
        Require(await read.SubscriptionEntitlements.CountAsync(e => e.UserId == a || e.UserId == b) == 2, "Independent user entitlements must remain isolated.");
    }

    private static async Task CheckRetryAfterFailureAsync(Func<FullWorthDbContext> createDb)
    {
        var userId = await CreateUserAsync(createDb); var eventId = EventId();
        await using (var firstDb = createDb())
        using (var provider = new Provider(userId, "active", failList: true))
        using (var client = new HttpClient(provider, disposeHandler: false))
        {
            try { await WebhookAsync(Service(firstDb, client), userId, eventId); throw new InvalidOperationException("Failed provider read unexpectedly succeeded."); }
            catch (StripeBillingException) { }
        }
        await using (var read = createDb())
        {
            Require(!await read.StripeWebhookEvents.AnyAsync(evt => evt.EventId == eventId), "Failed reconciliation must leave no receipt.");
            Require(!await read.SubscriptionEntitlements.AnyAsync(e => e.UserId == userId), "Failed reconciliation must not grant access.");
        }
        await using (var secondDb = createDb())
        using (var provider = new Provider(userId, "active"))
        using (var client = new HttpClient(provider, disposeHandler: false))
            await WebhookAsync(Service(secondDb, client), userId, eventId).WaitAsync(Timeout);
        await using var final = createDb();
        Require(await final.StripeWebhookEvents.CountAsync(evt => evt.EventId == eventId) == 1, "Retry after rollback must commit its receipt.");
        Require(await final.SubscriptionEntitlements.CountAsync(e => e.UserId == userId && !e.IsRevoked) == 1, "Retry after rollback must grant access once.");
    }

    private static async Task RequireAdvisoryWaitAsync(string connectionString, Provider waitingProvider, Task waitingTask)
    {
        await using var observer = new NpgsqlConnection(connectionString);
        await observer.OpenAsync();
        var deadline = DateTimeOffset.UtcNow + Timeout;
        while (DateTimeOffset.UtcNow < deadline)
        {
            Require(!waitingProvider.ListEntered.Task.IsCompleted, "Concurrent current-state read escaped before the account lock was released.");
            Require(!waitingTask.IsCompleted, "Reconciliation completed before waiting on the account lock.");
            await using var command = new NpgsqlCommand("SELECT EXISTS (SELECT 1 FROM pg_locks WHERE locktype = 'advisory' AND NOT granted)", observer);
            if (await command.ExecuteScalarAsync() is true) return;
            await Task.Delay(50);
        }
        throw new InvalidOperationException("Expected a real PostgreSQL advisory-lock waiter, but none appeared.");
    }

    private static void Require(bool condition, string description)
    {
        if (!condition) throw new InvalidOperationException(description);
    }
    private static string EventId() => "evt_" + Guid.NewGuid().ToString("N");
    private static string CustomerId(Guid userId) => "cus_" + userId.ToString("N");
    private static string SubscriptionId(Guid userId) => "sub_" + userId.ToString("N");
    private static Task SyncAsync(StripeBillingService service, Guid userId) => service.SyncCurrentSubscriptionAsync(userId, null, CancellationToken.None);
    private static Task WebhookAsync(StripeBillingService service, Guid userId, string eventId)
    {
        var payload = JsonSerializer.Serialize(new { id = eventId, type = "customer.subscription.updated", data = new
        { @object = new { id = SubscriptionId(userId), customer = CustomerId(userId), metadata = new { billwatch_user_id = userId } } } });
        var seconds = Now.ToUnixTimeSeconds();
        var signature = Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(WebhookSecret), Encoding.UTF8.GetBytes($"{seconds}.{payload}")));
        return service.HandleWebhookAsync(payload, $"t={seconds},v1={signature}", CancellationToken.None);
    }
    private static StripeBillingService Service(FullWorthDbContext db, HttpClient client) => new(client, new StripeBillingOptions
    {
        Enabled = true, SecretKey = "sk_test_synthetic_concurrency_fixture", WebhookSecret = WebhookSecret,
        MonthlyPriceId = MonthlyPrice, YearlyPriceId = YearlyPrice, PublicWebBaseUrl = "https://fullworth.org"
    }, db, new IdentityUserExistenceGateway(db), new FixedTime());
    private sealed class FixedTime : TimeProvider { public override DateTimeOffset GetUtcNow() => Now; }

    private sealed class Provider(Guid userId, string status, bool pauseList = false, bool failList = false) : HttpMessageHandler
    {
        public TaskCompletionSource<bool> ListEntered { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource<bool> Release { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Require(request.Method == HttpMethod.Get, "Relational fixture permits only synthetic Stripe reads.");
            var customerId = CustomerId(userId); var subscriptionId = SubscriptionId(userId);
            var subscription = new
            {
                id = subscriptionId, customer = customerId, status, latest_invoice = new { status = "paid" },
                items = new { data = new[] { new { price = new { id = MonthlyPrice }, current_period_start = Now.AddDays(-1).ToUnixTimeSeconds(), current_period_end = Now.AddDays(29).ToUnixTimeSeconds() } } }
            };
            var customer = new { id = customerId, metadata = new { billwatch_user_id = userId } };
            object response;
            switch (request.RequestUri!.AbsolutePath)
            {
                case "/v1/customers/search": response = new { data = new[] { customer } }; break;
                case "/v1/subscriptions":
                    ListEntered.TrySetResult(true);
                    if (pauseList) await Release.Task.WaitAsync(cancellationToken);
                    if (failList) throw new HttpRequestException("Synthetic provider unavailable.");
                    response = new { data = new[] { subscription }, has_more = false };
                    break;
                default:
                    if (request.RequestUri.AbsolutePath == "/v1/customers/" + customerId) response = customer;
                    else if (request.RequestUri.AbsolutePath == "/v1/subscriptions/" + subscriptionId) response = subscription;
                    else throw new InvalidOperationException("Unexpected synthetic provider read.");
                    break;
            }
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(response) };
        }
    }
}
