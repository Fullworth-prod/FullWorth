using FullWorth.API.Data;
using FullWorth.API.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace FullWorth.API.Services.Subscriptions;

// A durable reservation must commit before the first provider POST. The caller
// holds the account operation lease across provider reads, reserve, POST and bind.
// A timeout or lost response never authorizes replacing the idempotency key.
internal sealed class StripeCheckoutAttemptStore(FullWorthDbContext db, TimeProvider clock)
{
    private static readonly TimeSpan AttemptLifetime = TimeSpan.FromHours(23);
    private const string Conflict = "FullWorth could not safely confirm the checkout attempt. Please retry or contact support.";

    public Task<StripeCheckoutAttemptEntity?> ReadAsync(Guid userId, CancellationToken ct = default) =>
        db.StripeCheckoutAttempts.AsNoTracking().SingleOrDefaultAsync(a => a.UserId == userId, ct);

    public Task<StripeCheckoutAttemptEntity> ReserveAsync(
        Guid userId, string customerId, bool liveMode, string priceId,
        string interval, int trialDays, string termsFingerprint, CancellationToken ct = default) =>
        ReserveCoreAsync(userId, null, customerId, liveMode, priceId, interval, trialDays, termsFingerprint, ct);

    // Only after the caller has verified terminal provider state, including any
    // ambiguous response from an earlier POST. Passage of time alone is not proof.
    public Task<StripeCheckoutAttemptEntity> ReplaceVerifiedTerminalAsync(
        Guid userId, Guid previousRevision, string customerId, bool liveMode, string priceId,
        string interval, int trialDays, string termsFingerprint, CancellationToken ct = default)
    {
        if (previousRevision == Guid.Empty)
            throw new StripeBillingException(Conflict);

        return ReserveCoreAsync(userId, previousRevision, customerId, liveMode, priceId,
            interval, trialDays, termsFingerprint, ct);
    }

    private async Task<StripeCheckoutAttemptEntity> ReserveCoreAsync(
        Guid userId, Guid? previousRevision, string customerId, bool liveMode, string priceId,
        string interval, int trialDays, string termsFingerprint, CancellationToken ct)
    {
        if (userId == Guid.Empty || !ValidId(customerId, "cus_") || !ValidId(priceId, "price_") ||
            interval is not ("monthly" or "yearly") || trialDays is not (0 or 7) ||
            termsFingerprint is null || termsFingerprint.Length != 64 ||
            !termsFingerprint.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f'))
            throw new StripeBillingException(Conflict);

        var current = await ReadAsync(userId, ct);
        if ((current is null) != (previousRevision is null) ||
            (current is not null && (current.Revision != previousRevision ||
                current.CustomerId != customerId || current.LiveMode != liveMode)))
            throw new StripeBillingException(Conflict);

        var now = DateTimeOffset.FromUnixTimeSeconds(clock.GetUtcNow().ToUnixTimeSeconds());
        var attempt = current ?? new StripeCheckoutAttemptEntity { UserId = userId };
        if (current is not null)
            db.StripeCheckoutAttempts.Attach(attempt);

        attempt.AttemptId = Guid.NewGuid();
        attempt.Revision = Guid.NewGuid();
        attempt.CustomerId = customerId;
        attempt.LiveMode = liveMode;
        attempt.PriceId = priceId;
        attempt.BillingInterval = interval;
        attempt.TrialDays = trialDays;
        attempt.TermsFingerprint = termsFingerprint;
        attempt.CreatedAtUtc = now;
        attempt.UpdatedAtUtc = now;
        attempt.ExpiresAtUtc = now.Add(AttemptLifetime);
        attempt.SessionId = null;

        if (current is null)
            db.StripeCheckoutAttempts.Add(attempt);

        await PersistAsync(attempt, ct);
        return attempt;
    }

    public async Task<StripeCheckoutAttemptEntity> RecordSessionAsync(
        Guid userId, Guid attemptId, Guid expectedRevision, string sessionId,
        DateTimeOffset providerExpiryUtc, CancellationToken ct = default)
    {
        var current = await ReadAsync(userId, ct);
        if (current is null || current.AttemptId != attemptId || current.Revision != expectedRevision ||
            !ValidId(sessionId, "cs_") || current.ExpiresAtUtc != providerExpiryUtc ||
            (current.SessionId is not null && current.SessionId != sessionId))
            throw new StripeBillingException(Conflict);

        if (current.SessionId == sessionId)
            return current;

        db.StripeCheckoutAttempts.Attach(current);
        current.SessionId = sessionId;
        current.Revision = Guid.NewGuid();
        var now = DateTimeOffset.FromUnixTimeSeconds(clock.GetUtcNow().ToUnixTimeSeconds());
        if (now > current.UpdatedAtUtc)
            current.UpdatedAtUtc = now;
        await PersistAsync(current, ct);
        return current;
    }

    private async Task PersistAsync(StripeCheckoutAttemptEntity attempt, CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // Unique constraints and optimistic concurrency violations fail closed.
            // Never expose a provider ID, SQL or connection detail in a receipt.
            throw new StripeBillingException(Conflict);
        }
        finally
        {
            db.Entry(attempt).State = EntityState.Detached;
        }
    }

    private static bool ValidId(string? value, string prefix) =>
        value is not null && value.Length > prefix.Length && value.Length <= 255 &&
        value.StartsWith(prefix, StringComparison.Ordinal) &&
        value.All(c => char.IsAsciiLetterOrDigit(c) || c == '_');
}
