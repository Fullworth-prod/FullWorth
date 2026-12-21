using FullWorth.API.Data;
using FullWorth.API.Services.Subscriptions;
using Microsoft.EntityFrameworkCore;

namespace FullWorth.Tests.Services;

public sealed class StripeCheckoutAttemptStoreTests
{
    private static readonly string Terms = new('a', 64);
    private static DbContextOptions<FullWorthDbContext> Options() =>
        new DbContextOptionsBuilder<FullWorthDbContext>()
            .UseInMemoryDatabase($"checkout-attempt-{Guid.NewGuid():N}").Options;

    [Fact]
    public async Task ForeignOwner_CannotReadOrBindAnotherAccountAttempt()
    {
        await using var db = new FullWorthDbContext(Options());
        var store = new StripeCheckoutAttemptStore(db, TimeProvider.System);
        var owner = Guid.NewGuid();
        var foreign = Guid.NewGuid();
        var attempt = await store.ReserveAsync(owner, "cus_fixture", false, "price_monthly", "monthly", 7, Terms);
        Assert.Null(await store.ReadAsync(foreign));
        await Assert.ThrowsAsync<StripeBillingException>(() =>
            store.RecordSessionAsync(foreign, attempt.AttemptId, attempt.Revision, "cs_fixture", attempt.ExpiresAtUtc));
        await Assert.ThrowsAsync<StripeBillingException>(() =>
            store.ReplaceVerifiedTerminalAsync(foreign, attempt.Revision, "cus_fixture", false, "price_annual", "yearly", 0, Terms));
        Assert.Equal(attempt.Revision, (await store.ReadAsync(owner))!.Revision);
        Assert.Null((await store.ReadAsync(owner))!.SessionId);
    }

    [Fact]
    public async Task ReopenedContext_RetainsKeyAndExpiry_AndCannotRebind()
    {
        var options = Options();
        var owner = Guid.NewGuid();
        FullWorth.API.Data.Entities.StripeCheckoutAttemptEntity attempt;
        await using (var db = new FullWorthDbContext(options))
            attempt = await new StripeCheckoutAttemptStore(db, TimeProvider.System)
                .ReserveAsync(owner, "cus_fixture", false, "price_monthly", "monthly", 7, Terms);

        await using var reopened = new FullWorthDbContext(options);
        var store = new StripeCheckoutAttemptStore(reopened, TimeProvider.System);
        var persisted = Assert.IsType<FullWorth.API.Data.Entities.StripeCheckoutAttemptEntity>(await store.ReadAsync(owner));
        Assert.Equal(attempt.IdempotencyKey, persisted.IdempotencyKey);
        Assert.Equal(attempt.ExpiresAtUtc, persisted.ExpiresAtUtc);
        Assert.Equal(TimeSpan.FromHours(23), persisted.ExpiresAtUtc - persisted.CreatedAtUtc);
        await Assert.ThrowsAsync<StripeBillingException>(() =>
            store.ReserveAsync(owner, "cus_fixture", false, "price_monthly", "monthly", 7, Terms));
        await Assert.ThrowsAsync<StripeBillingException>(() =>
            store.RecordSessionAsync(owner, persisted.AttemptId, persisted.Revision, "cs_fixture", persisted.ExpiresAtUtc.AddSeconds(1)));
        var bound = await store.RecordSessionAsync(owner, persisted.AttemptId, persisted.Revision, "cs_fixture", persisted.ExpiresAtUtc);
        Assert.Equal(persisted.IdempotencyKey, bound.IdempotencyKey);
        Assert.NotEqual(persisted.Revision, bound.Revision);
        await Assert.ThrowsAsync<StripeBillingException>(() =>
            store.RecordSessionAsync(owner, bound.AttemptId, bound.Revision, "cs_other", bound.ExpiresAtUtc));
        await Assert.ThrowsAsync<StripeBillingException>(() =>
            store.ReplaceVerifiedTerminalAsync(owner, persisted.Revision, "cus_fixture", false, "price_annual", "yearly", 0, Terms));
        var same = await store.RecordSessionAsync(owner, bound.AttemptId, bound.Revision, "cs_fixture", bound.ExpiresAtUtc);
        Assert.Equal(bound.Revision, same.Revision);
        var rotated = await store.ReplaceVerifiedTerminalAsync(owner, bound.Revision, "cus_fixture", false, "price_annual", "yearly", 0, Terms);
        Assert.NotEqual(bound.IdempotencyKey, rotated.IdempotencyKey);
        Assert.Null(rotated.SessionId);
    }

    [Theory]
    [InlineData("cus_fixture", "price_monthly", "weekly", 7)]
    [InlineData("cus_fixture", "price_monthly", "monthly", 30)]
    [InlineData("invalid", "price_monthly", "monthly", 7)]
    [InlineData("cus_fixture", "price_bad/value", "monthly", 7)]
    public async Task InvalidReservationFailsClosed(string customer, string price, string interval, int trial)
    {
        await using var db = new FullWorthDbContext(Options());
        var store = new StripeCheckoutAttemptStore(db, TimeProvider.System);
        var owner = Guid.NewGuid();
        await Assert.ThrowsAsync<StripeBillingException>(() =>
            store.ReserveAsync(owner, customer, false, price, interval, trial, Terms));
        Assert.Null(await store.ReadAsync(owner));
    }
}
