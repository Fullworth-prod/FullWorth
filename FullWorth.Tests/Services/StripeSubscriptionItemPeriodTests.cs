using FullWorth.Tests.Infrastructure;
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

public sealed class StripeSubscriptionItemPeriodTests
{
    private const string MonthlyPrice = "price_period_monthly";
    private const string YearlyPrice = "price_period_yearly";
    private const string SigningSecret = "whsec_synthetic_item_period";
    private static readonly DateTimeOffset Now =
        new(2026, 10, 24, 12, 0, 0, TimeSpan.Zero);

    public static IEnumerable<object[]> ItemOrdersAndAccessStates()
    {
        foreach (var yearly in new[] { false, true })
        foreach (var expired in new[] { false, true })
        foreach (var unrelatedFirst in new[] { false, true })
        foreach (var webhook in new[] { false, true })
            yield return [yearly, expired, unrelatedFirst, webhook];
    }

    [Theory]
    [MemberData(nameof(ItemOrdersAndAccessStates))]
    public async Task MatchedProductPeriodControlsAccessAndReconciliation(
        bool yearly, bool expired, bool unrelatedFirst, bool webhook)
    {
        var start = Now.AddDays(expired ? -60 : -5);
        var end = Now.AddDays(expired ? -1 : 25);
        var matching = Item(yearly ? YearlyPrice : MonthlyPrice, start, end);
        // Give the unrelated product the opposite access outcome.
        var unrelated = Item("price_unrelated", Now.AddDays(-365),
            Now.AddDays(expired ? 365 : -10));
        var items = unrelatedFirst ? new[] { unrelated, matching } : new[] { matching, unrelated };
        using var fixture = await CreateAsync(Subscription(items));

        var state = await fixture.Billing.GetCurrentSubscriptionAsync(
            fixture.UserId, null, CancellationToken.None);

        Assert.NotNull(state);
        Assert.Equal(start, state.CurrentPeriodStartUtc);
        Assert.Equal(end, state.CurrentPeriodEndUtc);
        Assert.Equal(yearly ? "yearly" : "monthly", state.BillingInterval);
        Assert.Equal(!expired, state.IsEntitled(Now));

        await ReconcileAsync(fixture, webhook);
        var entitlement = await fixture.Db.SubscriptionEntitlements.SingleAsync();
        Assert.Equal(expired, entitlement.IsRevoked);
        if (!expired)
        {
            Assert.Equal(start, entitlement.StartsAtUtc);
            Assert.Equal(end, entitlement.EndsAtUtc);
        }
        Assert.Equal(fixture.UserId, entitlement.UserId);
        Assert.Equal(webhook ? 1 : 0, await fixture.Db.StripeWebhookEvents.CountAsync());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task MissingMatchedPeriodCannotBorrowUnrelatedDates(bool webhook)
    {
        using var fixture = await CreateAsync(Subscription([
            Item("price_unrelated", Now.AddDays(-5), Now.AddYears(2)),
            Item(MonthlyPrice)
        ]));

        var state = await fixture.Billing.GetCurrentSubscriptionAsync(
            fixture.UserId, null, CancellationToken.None);
        Assert.NotNull(state);
        Assert.True(state.IsFullWorthPlan);
        Assert.Null(state.CurrentPeriodStartUtc);
        Assert.Null(state.CurrentPeriodEndUtc);
        Assert.False(state.IsEntitled(Now));

        await ReconcileAsync(fixture, webhook);
        Assert.True((await fixture.Db.SubscriptionEntitlements.SingleAsync()).IsRevoked);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task LegacyRootPeriodsRemainFallbackOnlyForTheMatchedProduct(bool webhook)
    {
        var start = Now.AddDays(-5);
        var end = Now.AddDays(25);
        using var fixture = await CreateAsync(Subscription([
            Item("price_unrelated", Now.AddYears(-1), Now.AddYears(2)),
            Item(YearlyPrice)
        ], start, end));

        var state = await fixture.Billing.GetCurrentSubscriptionAsync(
            fixture.UserId, null, CancellationToken.None);
        Assert.NotNull(state);
        Assert.Equal(start, state.CurrentPeriodStartUtc);
        Assert.Equal(end, state.CurrentPeriodEndUtc);
        await ReconcileAsync(fixture, webhook);
        var entitlement = await fixture.Db.SubscriptionEntitlements.SingleAsync();
        Assert.False(entitlement.IsRevoked);
        Assert.Equal(start, entitlement.StartsAtUtc);
        Assert.Equal(end, entitlement.EndsAtUtc);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task MatchedItemPeriodTakesPrecedenceOverAggregateRootDates(bool webhook)
    {
        var start = Now.AddDays(-3);
        var end = Now.AddDays(27);
        using var fixture = await CreateAsync(Subscription([
            Item(MonthlyPrice, start, end)
        ], Now.AddYears(-1), Now.AddYears(2)));

        var state = await fixture.Billing.GetCurrentSubscriptionAsync(
            fixture.UserId, null, CancellationToken.None);
        Assert.NotNull(state);
        Assert.Equal(start, state.CurrentPeriodStartUtc);
        Assert.Equal(end, state.CurrentPeriodEndUtc);
        await ReconcileAsync(fixture, webhook);
        var entitlement = await fixture.Db.SubscriptionEntitlements.SingleAsync();
        Assert.Equal(start, entitlement.StartsAtUtc);
        Assert.Equal(end, entitlement.EndsAtUtc);
    }

    [Theory]
    [InlineData(0, false, true)]
    [InlineData(1, false, false)]
    [InlineData(null, false, false)]
    [InlineData(null, true, true)]
    public async Task ScheduledCancellationMatchesTheFullWorthPeriodEnd(
        int? cancelOffsetDays, bool legacyCancelFlag, bool expectedCancellation)
    {
        var start = Now.AddDays(-5);
        var end = Now.AddDays(25);
        var unrelatedEnd = end.AddDays(1);
        var subscription = Subscription([
            Item("price_unrelated", start, unrelatedEnd),
            Item(MonthlyPrice, start, end)
        ], start, unrelatedEnd);
        subscription["cancel_at_period_end"] = legacyCancelFlag;
        long? cancelAt = cancelOffsetDays is { } offset ? end.AddDays(offset).ToUnixTimeSeconds() : null;
        subscription["cancel_at"] = JsonSerializer.SerializeToElement(cancelAt);
        using var fixture = await CreateAsync(subscription);

        var state = await fixture.Billing.GetCurrentSubscriptionAsync(
            fixture.UserId, null, CancellationToken.None);

        Assert.NotNull(state);
        Assert.Equal(expectedCancellation, state.CancelAtPeriodEnd);
        Assert.Equal(end, state.CurrentPeriodEndUtc);
        Assert.True(state.IsEntitled(Now));
        Assert.False(state.IsEntitled(end));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(-1)]
    [InlineData(5)]
    public async Task FailedRenewalPreservesPaidThroughDateUntilPaymentRecovers(
        int? paidThroughOffsetDays)
    {
        var subscription = Subscription([
            Item(MonthlyPrice, Now.AddDays(-1), Now.AddDays(29))
        ]);
        subscription["status"] = "past_due";
        using var fixture = await CreateAsync(subscription);
        var prior = await fixture.Db.SubscriptionEntitlements.SingleAsync();
        DateTimeOffset? paidThrough = paidThroughOffsetDays is { } offset ? Now.AddDays(offset) : null;
        if (paidThrough is { } end)
            prior.EndsAtUtc = end;
        else
            fixture.Db.SubscriptionEntitlements.Remove(prior);
        await fixture.Db.SaveChangesAsync();

        await ReconcileAsync(fixture, webhook: true, eventType: "customer.subscription.updated");

        var afterFailure = await fixture.Db.SubscriptionEntitlements.SingleOrDefaultAsync();
        Assert.Equal(paidThrough, afterFailure?.EndsAtUtc);
        Assert.NotEqual(true, afterFailure?.IsRevoked);
        Assert.Equal(1, await fixture.Db.StripeWebhookEvents.CountAsync());

        subscription["status"] = "active";
        await ReconcileAsync(fixture, webhook: false);

        var recovered = await fixture.Db.SubscriptionEntitlements.SingleAsync();
        Assert.Equal(Now.AddDays(29), recovered.EndsAtUtc);
        Assert.False(recovered.IsRevoked);
    }

    [Theory]
    [InlineData(7, true)]
    [InlineData(7, false)]
    [InlineData(-1, true)]
    [InlineData(null, true)]
    public async Task TrialAccessUsesProviderTrialEndRatherThanLongerBillingPeriod(
        int? trialEndOffsetDays, bool webhook)
    {
        var start = Now.AddDays(-1);
        var subscription = Subscription([Item(MonthlyPrice, start, Now.AddDays(30))]);
        subscription["status"] = "trialing";
        subscription["trial_start"] = start.ToUnixTimeSeconds();
        if (trialEndOffsetDays is { } offset)
            subscription["trial_end"] = Now.AddDays(offset).ToUnixTimeSeconds();

        using var fixture = await CreateAsync(subscription);
        var state = await fixture.Billing.GetCurrentSubscriptionAsync(
            fixture.UserId, null, CancellationToken.None);
        Assert.NotNull(state);
        DateTimeOffset? expectedEnd = trialEndOffsetDays is { } days ? Now.AddDays(days) : null;
        Assert.Equal(expectedEnd, state.CurrentPeriodEndUtc);
        Assert.Equal(trialEndOffsetDays > 0, state.IsEntitled(Now));

        await ReconcileAsync(fixture, webhook);
        var entitlement = await fixture.Db.SubscriptionEntitlements.SingleAsync();
        Assert.Equal(!(trialEndOffsetDays > 0), entitlement.IsRevoked);
        if (trialEndOffsetDays > 0)
        {
            Assert.Equal(expectedEnd, entitlement.EndsAtUtc);
            Assert.False(state.IsEntitled(expectedEnd!.Value));
        }
    }

    [Theory]
    [InlineData(false, null)]
    [InlineData(false, -1)]
    [InlineData(true, null)]
    [InlineData(true, 5)]
    public async Task InvoiceFailureAndRecoveryReconcileCurrentProviderEvidence(
        bool modernInvoice, int? paidThroughOffsetDays)
    {
        var subscription = Subscription([
            Item(MonthlyPrice, Now.AddDays(-1), Now.AddDays(29))
        ]);
        // Stripe may still report active while the next invoice is open.
        subscription["latest_invoice"] = new { id = "in_renewal", status = "open" };
        using var fixture = await CreateAsync(subscription);
        var prior = await fixture.Db.SubscriptionEntitlements.SingleAsync();
        DateTimeOffset? paidThrough = paidThroughOffsetDays is { } offset ? Now.AddDays(offset) : null;
        if (paidThrough is { } end)
            prior.EndsAtUtc = end;
        else
            fixture.Db.SubscriptionEntitlements.Remove(prior);
        await fixture.Db.SaveChangesAsync();

        // Direct reconciliation and invoice failure both preserve previously
        // earned access, but cannot advance the unpaid billing period.
        await fixture.Billing.SyncCurrentSubscriptionAsync(fixture.UserId, null, CancellationToken.None);
        Assert.Equal(paidThrough, (await fixture.Db.SubscriptionEntitlements.SingleOrDefaultAsync())?.EndsAtUtc);
        await SendInvoiceAsync(fixture, modernInvoice, "invoice.payment_failed", "evt_invoicefailed");
        var afterFailure = await fixture.Db.SubscriptionEntitlements.SingleOrDefaultAsync();
        Assert.Equal(paidThrough, afterFailure?.EndsAtUtc);
        Assert.NotEqual(true, afterFailure?.IsRevoked);
        Assert.Equal(1, await fixture.Db.StripeWebhookEvents.CountAsync());
        var calls = fixture.ProviderCalls.Count;

        // Replays perform no provider requests or entitlement changes.
        await SendInvoiceAsync(fixture, modernInvoice, "invoice.payment_failed", "evt_invoicefailed");
        Assert.Equal(calls, fixture.ProviderCalls.Count);
        Assert.Equal(1, await fixture.Db.StripeWebhookEvents.CountAsync());

        // A stale paid event cannot grant access while the current invoice is open.
        await SendInvoiceAsync(fixture, modernInvoice, "invoice.paid", "evt_stalepaid");
        Assert.Equal(paidThrough, (await fixture.Db.SubscriptionEntitlements.SingleOrDefaultAsync())?.EndsAtUtc);

        subscription["latest_invoice"] = new { id = "in_renewal", status = "paid" };
        await SendInvoiceAsync(fixture, modernInvoice, "invoice.paid", "evt_invoicerecovered");
        var recovered = await fixture.Db.SubscriptionEntitlements.SingleAsync();
        Assert.Equal(Now.AddDays(29), recovered.EndsAtUtc);
        Assert.False(recovered.IsRevoked);
        Assert.Equal(fixture.UserId, recovered.UserId);

        // A late failure after recovery must not revoke valid paid access.
        await SendInvoiceAsync(fixture, modernInvoice, "invoice.payment_failed", "evt_stalefailure");
        Assert.Equal(Now.AddDays(29), recovered.EndsAtUtc);
        Assert.False(recovered.IsRevoked);

        subscription["status"] = "canceled";
        await SendInvoiceAsync(fixture, modernInvoice, "invoice.paid", "evt_paidaftercancellation");
        Assert.True(recovered.IsRevoked);
        Assert.Equal(5, await fixture.Db.StripeWebhookEvents.CountAsync());
    }

    [Fact]
    public async Task PendingRenewalBlocksDuplicateCheckout()
    {
        var subscription = Subscription([
            Item(MonthlyPrice, Now.AddDays(-1), Now.AddDays(29))
        ]);
        subscription["latest_invoice"] = new { id = "in_renewal", status = "open" };
        using var fixture = await CreateAsync(subscription);

        var exception = await Assert.ThrowsAsync<StripeBillingException>(() =>
            fixture.Billing.CreateCheckoutUrlAsync(
                fixture.UserId, "test@example.invalid", "monthly", CancellationToken.None));
        Assert.Contains("Resolve the outstanding subscription payment", exception.Message);
        Assert.DoesNotContain("/v1/checkout/sessions", fixture.ProviderCalls);
    }

    [Theory]
    [InlineData("incomplete")]
    [InlineData("unpaid")]
    [InlineData("paused")]
    [InlineData("active")]
    [InlineData("trialing")]
    [InlineData("future_provider_state")]
    public async Task NonterminalSubscriptionWithNoCurrentAccessBlocksAnotherCheckout(string providerStatus)
    {
        var subscription = Subscription([Item(MonthlyPrice, Now.AddDays(-30), Now.AddDays(-1))]);
        subscription["status"] = providerStatus;
        using var fixture = await CreateAsync(subscription);
        var state = await fixture.Billing.GetCurrentSubscriptionAsync(fixture.UserId, null, CancellationToken.None);
        Assert.NotNull(state);
        Assert.False(state.IsEntitled(Now));
        Assert.True(state.BlocksNewCheckout);
        Assert.True(state.NeedsBillingAttention(Now));

        await Assert.ThrowsAsync<StripeBillingException>(() => fixture.Billing.CreateCheckoutUrlAsync(
            fixture.UserId, "test@example.invalid", "monthly", CancellationToken.None));
        Assert.DoesNotContain("/v1/checkout/sessions", fixture.ProviderCalls);
    }

    [Theory]
    [InlineData("canceled")]
    [InlineData("incomplete_expired")]
    public async Task TerminalSubscriptionsPermitNewPaidCheckout(string providerStatus)
    {
        var subscription = Subscription([Item(MonthlyPrice, Now.AddDays(-30), Now.AddDays(-1))]);
        subscription["status"] = providerStatus;
        using var fixture = await CreateAsync(subscription);
        var state = await fixture.Billing.GetCurrentSubscriptionAsync(fixture.UserId, null, CancellationToken.None);
        Assert.NotNull(state);
        Assert.False(state.BlocksNewCheckout);
        Assert.False(state.NeedsBillingAttention(Now));
        Assert.Equal("https://checkout.stripe.com/c/pay/synthetic",
            await fixture.Billing.CreateCheckoutUrlAsync(fixture.UserId, "test@example.invalid", "monthly", CancellationToken.None));
        Assert.Contains("/v1/checkout/sessions", fixture.ProviderCalls);
    }

    [Theory]
    [InlineData("active")]
    [InlineData("unpaid")]
    public async Task LaterPageCurrentSubscriptionCannotBeHiddenByCanceledHistory(string providerStatus)
    {
        var old = Subscription([Item(MonthlyPrice, Now.AddMonths(-2), Now.AddMonths(-1))]);
        old["status"] = "canceled";
        var current = Subscription([Item(YearlyPrice, Now.AddDays(-1), Now.AddYears(1))]);
        current["id"] = "sub_new";
        current["customer"] = "cus_synthetic_period";
        current["status"] = providerStatus;
        var pages = 0;
        using var fixture = await CreateAsync(old, listOverride: request =>
        {
            pages++;
            var query = request.RequestUri!.Query;
            return query.Contains("starting_after=sub_synthetic_period", StringComparison.Ordinal)
                ? JsonSerializer.Serialize(new { data = new[] { current }, has_more = false })
                : JsonSerializer.Serialize(new { data = new[] { old }, has_more = true });
        });

        var state = await fixture.Billing.GetCurrentSubscriptionAsync(fixture.UserId, null, CancellationToken.None);
        Assert.NotNull(state);
        Assert.Equal("yearly", state.BillingInterval);
        Assert.Equal(providerStatus, state.Status);
        Assert.Equal(providerStatus == "active", state.IsEntitled(Now));
        Assert.Equal(2, pages);
        await Assert.ThrowsAsync<StripeBillingException>(() => fixture.Billing.CreateCheckoutUrlAsync(
            fixture.UserId, "test@example.invalid", "monthly", CancellationToken.None));
        Assert.DoesNotContain("/v1/checkout/sessions", fixture.ProviderCalls);
        Assert.Equal(4, pages);
    }

    [Theory]
    [InlineData("missingdata")]
    [InlineData("missinghasmore")]
    [InlineData("emptycontinuedpage")]
    [InlineData("wrongcustomer")]
    [InlineData("repeatedcursor")]
    [InlineData("truncateditems")]
    public async Task IncompleteProviderReadDoesNotRevokeAccessOrPermitCheckout(string fault)
    {
        var old = Subscription([Item(MonthlyPrice, Now.AddMonths(-2), Now.AddMonths(-1))]);
        old["status"] = "canceled";
        using var fixture = await CreateAsync(old, listOverride: request => fault switch
        {
            "missingdata" => """{"has_more":false}""",
            "missinghasmore" => """{"data":[]}""",
            "emptycontinuedpage" => """{"data":[],"has_more":true}""",
            "wrongcustomer" => JsonSerializer.Serialize(new { data = new[] {
                new { id = "sub_wrong", customer = "cus_wrong", status = "active",
                    items = new { data = new[] { Item(MonthlyPrice, Now.AddDays(-1), Now.AddDays(29)) } } }
            }, has_more = false }),
            "repeatedcursor" => JsonSerializer.Serialize(new { data = new[] { old }, has_more = true }),
            "truncateditems" => JsonSerializer.Serialize(new { data = new[] {
                new { id = "sub_other", customer = "cus_synthetic_period", status = "active",
                    items = new { data = new[] { Item("price_other", Now.AddDays(-1), Now.AddDays(29)) }, has_more = true } }
            }, has_more = false }),
            _ => throw new InvalidOperationException("Unexpected fixture fault.")
        });
        var prior = await fixture.Db.SubscriptionEntitlements.SingleAsync();

        await Assert.ThrowsAsync<StripeBillingException>(() => fixture.Billing.SyncCurrentSubscriptionAsync(
            fixture.UserId, null, CancellationToken.None));
        Assert.False(prior.IsRevoked);
        Assert.Equal(Now.AddYears(1), prior.EndsAtUtc);

        await Assert.ThrowsAsync<StripeBillingException>(() => fixture.Billing.CreateCheckoutUrlAsync(
            fixture.UserId, "test@example.invalid", "monthly", CancellationToken.None));
        Assert.DoesNotContain("/v1/checkout/sessions", fixture.ProviderCalls);
    }

    [Fact]
    public async Task AuthenticatedSyncCannotGrantActiveAccessWithoutPaidInvoiceEvidence()
    {
        var subscription = Subscription([Item(MonthlyPrice, Now.AddDays(-1), Now.AddDays(29))]);
        subscription.Remove("latest_invoice");
        using var fixture = await CreateAsync(subscription);
        fixture.Db.SubscriptionEntitlements.Remove(await fixture.Db.SubscriptionEntitlements.SingleAsync());
        await fixture.Db.SaveChangesAsync();

        await fixture.Billing.SyncCurrentSubscriptionAsync(fixture.UserId, null, CancellationToken.None);
        Assert.Empty(await fixture.Db.SubscriptionEntitlements.ToListAsync());
    }

    [Theory]
    [InlineData("standalone")]
    [InlineData("wrongcustomer")]
    [InlineData("wrongsubscription")]
    [InlineData("unrelatedprice")]
    [InlineData("conflictingmetadata")]
    [InlineData("conflictingreferences")]
    [InlineData("historicalcustomer")]
    public async Task InvoiceCannotGrantOrRevokeAccessOutsideVerifiedProviderOwnership(string scenario)
    {
        var subscription = Subscription([
            Item(scenario == "unrelatedprice" ? "price_unrelated" : MonthlyPrice,
                Now.AddDays(-1), Now.AddDays(29))
        ]);
        subscription["latest_invoice"] = new { id = "in_renewal", status = "paid" };
        using var fixture = await CreateAsync(subscription,
            scenario == "historicalcustomer" ? "cus_current" : "cus_synthetic_period");
        var invoice = Invoice(modern: true);
        switch (scenario)
        {
            case "standalone":
                invoice.Remove("parent");
                break;
            case "wrongcustomer":
                invoice["customer"] = "cus_unrelated";
                break;
            case "wrongsubscription":
                subscription["id"] = "sub_other";
                break;
            case "conflictingmetadata":
                subscription["metadata"] = new { billwatch_user_id = Guid.NewGuid().ToString("D") };
                break;
            case "conflictingreferences":
                invoice["subscription"] = "sub_other";
                break;
        }

        await SendEventAsync(fixture, "invoice.paid", "evt_unrelatedinvoice", invoice);
        var prior = await fixture.Db.SubscriptionEntitlements.SingleAsync();
        Assert.Equal(Now.AddYears(1), prior.EndsAtUtc);
        Assert.False(prior.IsRevoked);
        Assert.Equal(1, await fixture.Db.StripeWebhookEvents.CountAsync());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task InvoiceWithoutExpandedPaymentEvidenceDoesNotGrantAccess(bool unexpanded)
    {
        var subscription = Subscription([
            Item(YearlyPrice, Now.AddDays(-1), Now.AddYears(1))
        ]);
        if (unexpanded)
            subscription["latest_invoice"] = "in_unexpanded";
        else
            subscription.Remove("latest_invoice");
        using var fixture = await CreateAsync(subscription);
        fixture.Db.SubscriptionEntitlements.Remove(await fixture.Db.SubscriptionEntitlements.SingleAsync());
        await fixture.Db.SaveChangesAsync();

        await SendInvoiceAsync(fixture, true, "invoice.paid", "evt_invoicemissingevidence");

        Assert.Empty(await fixture.Db.SubscriptionEntitlements.ToListAsync());
        Assert.Equal(1, await fixture.Db.StripeWebhookEvents.CountAsync());
    }

    private static Dictionary<string, object> Invoice(bool modern)
    {
        var invoice = new Dictionary<string, object>
        {
            ["id"] = "in_renewal",
            ["customer"] = "cus_synthetic_period",
            // Wrong invoice metadata must never determine the account.
            ["metadata"] = new { billwatch_user_id = Guid.NewGuid().ToString("D") }
        };
        if (modern)
            invoice["parent"] = new
            {
                type = "subscription_details",
                subscription_details = new { subscription = "sub_synthetic_period" }
            };
        else
            invoice["subscription"] = "sub_synthetic_period";
        return invoice;
    }

    private static Task SendInvoiceAsync(
        Fixture fixture, bool modern, string eventType, string eventId) =>
        SendEventAsync(fixture, eventType, eventId, Invoice(modern));

    private static async Task SendEventAsync(
        Fixture fixture, string eventType, string eventId, object eventObject)
    {
        var payload = JsonSerializer.Serialize(new
        {
            id = eventId,
            type = eventType,
            data = new { @object = eventObject }
        });
        var timestamp = Now.ToUnixTimeSeconds();
        var signature = Convert.ToHexString(HMACSHA256.HashData(
            Encoding.UTF8.GetBytes(SigningSecret),
            Encoding.UTF8.GetBytes($"{timestamp}.{payload}"))).ToLowerInvariant();
        await fixture.Billing.HandleWebhookAsync(
            payload, $"t={timestamp},v1={signature}", CancellationToken.None);
    }

    private static Dictionary<string, object> Item(
        string price, DateTimeOffset? start = null, DateTimeOffset? end = null)
    {
        var item = new Dictionary<string, object> { ["price"] = new { id = price } };
        if (start is not null) item["current_period_start"] = start.Value.ToUnixTimeSeconds();
        if (end is not null) item["current_period_end"] = end.Value.ToUnixTimeSeconds();
        return item;
    }

    private static Dictionary<string, object> Subscription(
        Dictionary<string, object>[] items, DateTimeOffset? start = null, DateTimeOffset? end = null)
    {
        var subscription = new Dictionary<string, object>
        {
            ["id"] = "sub_synthetic_period",
            ["status"] = "active",
            ["latest_invoice"] = new { id = "in_paid", status = "paid" },
            ["items"] = new { data = items }
        };
        if (start is not null) subscription["current_period_start"] = start.Value.ToUnixTimeSeconds();
        if (end is not null) subscription["current_period_end"] = end.Value.ToUnixTimeSeconds();
        return subscription;
    }

    private static async Task ReconcileAsync(
        Fixture fixture, bool webhook, string eventType = "checkout.session.completed")
    {
        if (!webhook)
        {
            await fixture.Billing.SyncCurrentSubscriptionAsync(
                fixture.UserId, null, CancellationToken.None);
            return;
        }

        var eventObject = SubscriptionEvent(fixture, eventType);
        await SendEventAsync(fixture, eventType, "evt_syntheticitemperiod", eventObject);
    }

    private static Dictionary<string, object> SubscriptionEvent(Fixture fixture, string eventType)
    {
        var eventObject = new Dictionary<string, object>
        {
            ["customer"] = "cus_synthetic_period",
            ["metadata"] = new { billwatch_user_id = fixture.UserId.ToString("D") }
        };
        if (eventType.StartsWith("checkout.", StringComparison.Ordinal))
        {
            eventObject["id"] = "cs_synthetic";
            eventObject["subscription"] = "sub_synthetic_period";
            eventObject["mode"] = "subscription";
            eventObject["status"] = "complete";
            eventObject["payment_status"] = "paid";
            eventObject["client_reference_id"] = fixture.UserId.ToString("D");
        }
        else
        {
            eventObject["id"] = "sub_synthetic_period";
            eventObject["status"] = "active";
        }

        return eventObject;
    }

    [Theory]
    [InlineData("checkout.session.completed")]
    [InlineData("checkout.session.async_payment_succeeded")]
    [InlineData("customer.subscription.updated")]
    [InlineData("customer.subscription.deleted")]
    public async Task DelayedEventForOldSubscriptionCannotRevokeNewPaidSubscription(string eventType)
    {
        var old = Subscription([Item(MonthlyPrice, Now.AddMonths(-2), Now.AddMonths(-1))]);
        old["status"] = "canceled";
        var current = Subscription([Item(YearlyPrice, Now.AddDays(-1), Now.AddYears(1))]);
        current["id"] = "sub_new";
        current["customer"] = "cus_synthetic_period";
        using var fixture = await CreateAsync(old, currentSubscriptions: [old, current]);

        await SendEventAsync(fixture, eventType, "evt_stalecheckout", SubscriptionEvent(fixture, eventType));

        var entitlement = await fixture.Db.SubscriptionEntitlements.SingleAsync();
        Assert.False(entitlement.IsRevoked);
        Assert.Equal(Now.AddYears(1), entitlement.EndsAtUtc);
        Assert.Equal(Now.AddDays(-1), entitlement.StartsAtUtc);
        Assert.Equal(1, await fixture.Db.StripeWebhookEvents.CountAsync());
    }

    [Theory]
    [InlineData("checkout.session.completed", "wrongcustomer")]
    [InlineData("checkout.session.completed", "wrongreference")]
    [InlineData("checkout.session.completed", "wrongmetadata")]
    [InlineData("checkout.session.completed", "wrongmode")]
    [InlineData("checkout.session.completed", "unpaid")]
    [InlineData("checkout.session.completed", "open")]
    [InlineData("checkout.session.async_payment_succeeded", "unpaid")]
    [InlineData("customer.subscription.updated", "wrongcustomer")]
    [InlineData("customer.subscription.updated", "wrongmetadata")]
    [InlineData("customer.subscription.deleted", "historicalcustomer")]
    public async Task CheckoutAndSubscriptionEventsRejectContradictoryOwnershipOrUnfinishedCheckout(
        string eventType, string scenario)
    {
        var subscription = Subscription([Item(MonthlyPrice, Now.AddDays(-1), Now.AddDays(29))]);
        using var fixture = await CreateAsync(subscription,
            scenario == "historicalcustomer" ? "cus_current" : "cus_synthetic_period");
        var eventObject = SubscriptionEvent(fixture, eventType);
        switch (scenario)
        {
            case "wrongcustomer": eventObject["customer"] = "cus_other"; break;
            case "wrongreference": eventObject["client_reference_id"] = Guid.NewGuid().ToString("D"); break;
            case "wrongmetadata": eventObject["metadata"] = new { billwatch_user_id = Guid.NewGuid().ToString("D") }; break;
            case "wrongmode": eventObject["mode"] = "payment"; break;
            case "unpaid": eventObject["payment_status"] = "unpaid"; break;
            case "open": eventObject["status"] = "open"; break;
        }

        await SendEventAsync(fixture, eventType, "evt_badcheckout", eventObject);
        var prior = await fixture.Db.SubscriptionEntitlements.SingleAsync();
        Assert.Equal(Now.AddYears(1), prior.EndsAtUtc);
        Assert.False(prior.IsRevoked);
        Assert.Equal(1, await fixture.Db.StripeWebhookEvents.CountAsync());
    }

    [Theory]
    [InlineData("checkout.session.completed")]
    [InlineData("checkout.session.async_payment_succeeded")]
    [InlineData("customer.subscription.updated")]
    public async Task ActiveWebhookWithoutCurrentPaidInvoiceDoesNotGrantAccess(string eventType)
    {
        var subscription = Subscription([Item(MonthlyPrice, Now.AddDays(-1), Now.AddDays(29))]);
        subscription.Remove("latest_invoice");
        using var fixture = await CreateAsync(subscription);
        fixture.Db.SubscriptionEntitlements.Remove(await fixture.Db.SubscriptionEntitlements.SingleAsync());
        await fixture.Db.SaveChangesAsync();

        await SendEventAsync(fixture, eventType, "evt_nopaidinvoice", SubscriptionEvent(fixture, eventType));

        Assert.Empty(await fixture.Db.SubscriptionEntitlements.ToListAsync());
        Assert.Equal(1, await fixture.Db.StripeWebhookEvents.CountAsync());
    }

    [Fact]
    public async Task VerifiedZeroPaymentTrialCheckoutGrantsOnlyActualTrialPeriod()
    {
        var subscription = Subscription([Item(MonthlyPrice, Now.AddDays(-1), Now.AddDays(29))]);
        subscription["status"] = "trialing";
        subscription["trial_start"] = Now.AddDays(-1).ToUnixTimeSeconds();
        subscription["trial_end"] = Now.AddDays(6).ToUnixTimeSeconds();
        using var fixture = await CreateAsync(subscription);
        fixture.Db.SubscriptionEntitlements.Remove(await fixture.Db.SubscriptionEntitlements.SingleAsync());
        await fixture.Db.SaveChangesAsync();
        var eventObject = SubscriptionEvent(fixture, "checkout.session.completed");
        eventObject["payment_status"] = "no_payment_required";

        await SendEventAsync(fixture, "checkout.session.completed", "evt_zerotrial", eventObject);

        var entitlement = await fixture.Db.SubscriptionEntitlements.SingleAsync();
        Assert.Equal(Now.AddDays(6), entitlement.EndsAtUtc);
        Assert.Equal(fixture.UserId, entitlement.UserId);
        Assert.False(entitlement.IsRevoked);
    }

    private static async Task<Fixture> CreateAsync(
        Dictionary<string, object> subscription, string canonicalCustomerId = "cus_synthetic_period",
        Dictionary<string, object>[]? currentSubscriptions = null,
        Func<HttpRequestMessage, string>? listOverride = null)
    {
        var userId = Guid.NewGuid();
        var db = new FullWorthDbContext(new DbContextOptionsBuilder<FullWorthDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N")).Options);
        db.Users.Add(new ApplicationUser { Id = userId, UserName = userId.ToString("N") });
        db.SubscriptionEntitlements.Add(new SubscriptionEntitlementEntity
        {
            UserId = userId,
            Tier = FullWorthSubscriptionTier.Standard,
            Source = SubscriptionEntitlementSource.Paid,
            StartsAtUtc = Now.AddDays(-90),
            EndsAtUtc = Now.AddYears(1),
            CreatedAtUtc = Now.AddDays(-90),
            UpdatedAtUtc = Now.AddDays(-90)
        });
        await db.SaveChangesAsync();
        subscription["customer"] = "cus_synthetic_period";
        var providerCalls = new List<string>();
        var client = new HttpClient(new Handler(request =>
        {
            providerCalls.Add(request.RequestUri!.AbsolutePath);
            return request.RequestUri.AbsolutePath switch
            {
            "/v1/prices/" + MonthlyPrice => JsonSerializer.Serialize(new
            {
                id = MonthlyPrice,
                active = true,
                unit_amount = 999,
                currency = "usd",
                type = "recurring",
                billing_scheme = "per_unit",
                recurring = new { interval = "month", interval_count = 1, usage_type = "licensed" }
            }),
            "/v1/customers/cus_synthetic_period" => JsonSerializer.Serialize(StripeCheckoutFixturePayload.Customer("cus_synthetic_period", userId)),
            "/v1/customers" => JsonSerializer.Serialize(StripeCheckoutFixturePayload.EmptyList()),
            "/v1/customers/search" => JsonSerializer.Serialize(new
            {
                @object = "search_result", has_more = false,
                data = new[] { StripeCheckoutFixturePayload.Customer(canonicalCustomerId, userId) }
            }),
            "/v1/subscriptions" => listOverride?.Invoke(request) ?? JsonSerializer.Serialize(new { data = currentSubscriptions ?? [subscription], has_more = false }),
            "/v1/checkout/sessions" when request.Method == HttpMethod.Get => JsonSerializer.Serialize(StripeCheckoutFixturePayload.EmptyList()),
            "/v1/checkout/sessions" => JsonSerializer.Serialize(StripeCheckoutFixturePayload.Open(
                request.Content!.ReadAsStringAsync().GetAwaiter().GetResult(), "https://checkout.stripe.com/c/pay/synthetic")),
            "/v1/subscriptions/sub_synthetic_period" => JsonSerializer.Serialize(subscription),
            _ => throw new InvalidOperationException("Unexpected provider request.")
            };
        }));
        var billing = new StripeBillingService(client, new StripeBillingOptions
        {
            Enabled = true,
            SecretKey = "sk_test_synthetic_period",
            WebhookSecret = SigningSecret,
            MonthlyPriceId = MonthlyPrice,
            YearlyPriceId = YearlyPrice,
            PublicWebBaseUrl = "https://fullworth.org"
        }, db, new IdentityUserExistenceGateway(db), new FixedTimeProvider());
        return new Fixture(userId, billing, db, client, providerCalls);
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Now;
    }

    private sealed class Handler(Func<HttpRequestMessage, string> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(respond(request), Encoding.UTF8, "application/json")
            });
    }

    private sealed record Fixture(
        Guid UserId, StripeBillingService Billing, FullWorthDbContext Db, HttpClient Client,
        List<string> ProviderCalls) : IDisposable
    {
        public void Dispose()
        {
            Client.Dispose();
            Db.Dispose();
        }
    }
}
