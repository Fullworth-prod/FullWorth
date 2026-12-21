using FullWorth.API.Data;
using FullWorth.API.Data.Entities;
using FullWorth.API.Services.Subscriptions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

internal static class StripeCheckoutAttemptStorageChecks
{
    public static async Task<int> RunAsync(Func<FullWorthDbContext> dbFactory, string connection)
    {
        var count = 0;
        var owner = Guid.NewGuid();
        var other = Guid.NewGuid();
        var terms = new string('b', 64);
        void Require(bool value, string description)
        {
            if (!value) throw new InvalidOperationException(description);
            count++;
        }
        async Task Reject(Func<Task> operation, string description)
        {
            try { await operation(); }
            catch (StripeBillingException) { count++; return; }
            throw new InvalidOperationException(description);
        }
        await using var first = dbFactory();
        await using var second = dbFactory();
        first.Users.AddRange(new ApplicationUser { Id = owner, UserName = $"checkout-{owner:N}" },
            new ApplicationUser { Id = other, UserName = $"checkout-{other:N}" });
        await first.SaveChangesAsync();
        var store = new StripeCheckoutAttemptStore(first, TimeProvider.System);
        var secondStore = new StripeCheckoutAttemptStore(second, TimeProvider.System);
        await using (var lease = await StripeAccountOperationLease.TryAcquireAsync(first, owner))
        {
            Require(lease is not null, "First checkout lease must be granted.");
            await using var competing = await StripeAccountOperationLease.TryAcquireAsync(second, owner);
            Require(competing is null, "Concurrent account operation must not acquire the same lease.");
            await using var unrelated = await StripeAccountOperationLease.TryAcquireAsync(second, other);
            Require(unrelated is not null, "Unrelated account operations remain independent.");
            // Confirm compatibility with entitlement reconciliation's transaction lock.
            await using var raw = new NpgsqlConnection(connection);
            await raw.OpenAsync();
            await using var tx = await raw.BeginTransactionAsync();
            await using var cmd = new NpgsqlCommand("SELECT pg_try_advisory_xact_lock(@key)", raw, tx);
            cmd.Parameters.AddWithValue("key", StripeAccountOperationLease.KeyForAccount(owner));
            Require(await cmd.ExecuteScalarAsync() is false, "Entitlement transaction uses the same lock namespace.");

            var attempt = await store.ReserveAsync(owner, "cus_fixture_checkout", false, "price_fixture", "monthly", 7, terms);
            var durable = await secondStore.ReadAsync(owner);
            Require(durable is not null && durable.IdempotencyKey == attempt.IdempotencyKey && durable.ExpiresAtUtc == attempt.ExpiresAtUtc,
                "Reservation must commit while the advisory lock remains held.");
            await Reject(() => secondStore.ReserveAsync(owner, "cus_fixture_checkout", false, "price_fixture", "monthly", 7, terms),
                "Duplicate account reservation must be rejected.");
            await Reject(() => secondStore.ReserveAsync(other, "cus_fixture_checkout", false, "price_fixture", "monthly", 7, terms),
                "Another account must not reuse a Stripe customer in the same mode.");
            var foreign = await secondStore.ReserveAsync(other, "cus_fixture_other", false, "price_fixture", "monthly", 7, terms);
            await Reject(() => secondStore.RecordSessionAsync(other, attempt.AttemptId, attempt.Revision, "cs_fixture", attempt.ExpiresAtUtc),
                "Cannot bind another account's attempt.");
            var bound = await store.RecordSessionAsync(owner, attempt.AttemptId, attempt.Revision, "cs_fixture", attempt.ExpiresAtUtc);
            Require(bound.IdempotencyKey == attempt.IdempotencyKey, "Recording provider response must preserve the idempotency key.");
            await Reject(() => secondStore.RecordSessionAsync(other, foreign.AttemptId, foreign.Revision, "cs_fixture", foreign.ExpiresAtUtc),
                "Duplicate provider session across accounts must be rejected by the database.");
            await Reject(() => secondStore.ReplaceVerifiedTerminalAsync(owner, attempt.Revision, "cus_fixture_checkout", false, "price_new", "yearly", 0, terms),
                "A stale revision must not rotate the idempotency key.");
        }
        await using (var retry = await StripeAccountOperationLease.TryAcquireAsync(second, owner))
            Require(retry is not null, "Completed operation must release the advisory transaction lock.");

        // Simulate a stale writer at the database boundary (not merely a preliminary read check).
        await using (var a = dbFactory())
        await using (var b = dbFactory())
        {
            var aRow = await a.StripeCheckoutAttempts.SingleAsync(r => r.UserId == owner);
            var bRow = await b.StripeCheckoutAttempts.SingleAsync(r => r.UserId == owner);
            aRow.Revision = Guid.NewGuid();
            bRow.Revision = Guid.NewGuid();
            await a.SaveChangesAsync();
            var rejected = false;
            try { await b.SaveChangesAsync(); }
            catch (DbUpdateConcurrencyException) { rejected = true; }
            Require(rejected, "Stale checkout revision must fail at the database.");
        }

        // Synthetic disposable fixture only: cascade on actual identity deletion.
        await using (var cleanup = dbFactory())
        {
            cleanup.Users.Remove(await cleanup.Users.SingleAsync(u => u.Id == owner));
            await cleanup.SaveChangesAsync();
            Require(!await cleanup.StripeCheckoutAttempts.AnyAsync(a => a.UserId == owner),
                "Identity erasure must remove the owner's internal checkout reservation.");
            Require(await cleanup.StripeCheckoutAttempts.AnyAsync(a => a.UserId == other),
                "Identity erasure must preserve the other owner's reservation.");
        }
        return count;
    }
}
