using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using FullWorth.API.Data.Entities;

namespace FullWorth.API.Services.Subscriptions;

// Read-only provider reconciliation for durable Checkout reservations. No
// replacement key without either terminal provider evidence, or a complete
// provider search proving an expired, unbound attempt has no live session.
internal sealed class StripeCheckoutSessionProtocol(
    Func<string, CancellationToken, Task<JsonDocument>> read, TimeProvider clock)
{
    private const string UserKey = "billwatch_user_id";
    private const string AttemptKey = "fullworth_checkout_attempt_id";
    private const string TermsKey = "fullworth_checkout_terms";
    private const string Unresolved = "The previous checkout could not be safely resolved. Try again or contact support.";

    internal sealed record Recovery(JsonElement? OpenSession, bool CanReplace);

    internal static string Fingerprint(IReadOnlyDictionary<string, string> form) =>
        Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(
            form.OrderBy(item => item.Key, StringComparer.Ordinal).ToArray()))).ToLowerInvariant();

    internal static void AddReservationFields(IDictionary<string, string> form, StripeCheckoutAttemptEntity attempt)
    {
        form["expires_at"] = attempt.ExpiresAtUtc.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        form[$"metadata[{AttemptKey}]"] = attempt.AttemptId.ToString("D");
        form[$"metadata[{TermsKey}]"] = attempt.TermsFingerprint;
    }

    internal async Task<Recovery> InspectAsync(
        Guid userId, string customerId, bool live, StripeCheckoutAttemptEntity? attempt, CancellationToken token)
    {
        var path = $"checkout/sessions?customer={Uri.EscapeDataString(customerId)}&limit=100";
        var open = await ReadCompleteListAsync(path + "&status=open", token);
        JsonElement? openMatch = null;
        foreach (var session in open)
        {
            RequireCustomerSession(session, customerId, live);
            if (String(session, "status") != "open" || attempt is null || !MatchesAttempt(session, attempt))
                throw new StripeBillingException("Another checkout is already open. Finish it or wait for it to expire.");
            RequireOpenSession(session, attempt);
            if (openMatch is not null)
                throw new StripeBillingException(Unresolved);
            openMatch = session;
        }

        if (attempt is null)
        {
            // Legacy completed sessions can still be processing a subscription
            // payment. Existing completed/settled history need not block.
            foreach (var session in await ReadCompleteListAsync(path + "&status=complete", token))
            {
                RequireCustomerSession(session, customerId, live);
                if (String(session, "status") != "complete") throw new StripeBillingException(Unresolved);
                if (String(session, "mode") == "subscription" &&
                    String(session, "payment_status") is not ("paid" or "no_payment_required"))
                    await RequireTerminalSubscriptionAsync(session, customerId, live, token);
            }
            return new Recovery(null, false);
        }

        if (attempt.UserId != userId || attempt.CustomerId != customerId || attempt.LiveMode != live)
            throw new StripeBillingException(Unresolved);

        if (attempt.SessionId is { } bound)
        {
            using var exact = await read($"checkout/sessions/{Uri.EscapeDataString(bound)}", token);
            var session = exact.RootElement;
            RequireAttemptSession(session, attempt);
            if (String(session, "id") != bound) throw new StripeBillingException(Unresolved);
            if (String(session, "status") == "open")
            {
                RequireOpenSession(session, attempt);
                if (openMatch is { } listed && String(listed, "id") != bound)
                    throw new StripeBillingException(Unresolved);
                return new Recovery(session.Clone(), false);
            }
            if (openMatch is not null)
                throw new StripeBillingException(Unresolved);
            await RequireTerminalSessionAsync(session, attempt, token);
            return new Recovery(null, true);
        }

        // An unbound reservation may be a lost POST response. Search all
        // recent statuses, with a clock-skew buffer, not just open sessions.
        // A truncated/malformed result or unrecognized subscription checkout
        // is ambiguity, never authorization to rotate the key.
        var earliest = attempt.CreatedAtUtc.AddMinutes(-5).ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        var recent = await ReadCompleteListAsync(path + $"&created%5Bgte%5D={earliest}", token);
        JsonElement? match = null;
        foreach (var session in recent)
        {
            RequireCustomerSession(session, customerId, live);
            if (!MatchesAttempt(session, attempt))
            {
                if (String(session, "mode") == "subscription")
                {
                    if (String(session, "status") == "complete")
                        await RequireTerminalSubscriptionAsync(session, customerId, live, token);
                    else if (String(session, "status") != "expired")
                        throw new StripeBillingException(Unresolved);
                }
                continue;
            }
            RequireAttemptSession(session, attempt);
            if (match is not null)
                throw new StripeBillingException(Unresolved);
            match = session;
        }

        if (match is { } recovered)
        {
            if (openMatch is { } listed && String(listed, "id") != String(recovered, "id"))
                throw new StripeBillingException(Unresolved);
            if (String(recovered, "status") == "open")
            {
                RequireOpenSession(recovered, attempt);
                return new Recovery(recovered, false);
            }
            if (openMatch is not null)
                throw new StripeBillingException(Unresolved);
            await RequireTerminalSessionAsync(recovered, attempt, token);
            return new Recovery(null, true);
        }

        if (openMatch is not null)
            throw new StripeBillingException(Unresolved);

        // Do not rotate until the fixed provider expiration has passed, plus
        // a five-minute skew buffer. Before then retry only the same key/form.
        return new Recovery(null, clock.GetUtcNow() >= attempt.ExpiresAtUtc.AddMinutes(5));
    }

    internal void RequireOpenSession(JsonElement session, StripeCheckoutAttemptEntity attempt)
    {
        RequireAttemptSession(session, attempt);
        if (String(session, "status") != "open" || clock.GetUtcNow() >= attempt.ExpiresAtUtc)
            throw new StripeBillingException(Unresolved);
    }

    private async Task RequireTerminalSessionAsync(JsonElement session, StripeCheckoutAttemptEntity attempt, CancellationToken token)
    {
        RequireAttemptSession(session, attempt);
        if (String(session, "status") == "expired")
        {
            if (String(session, "subscription") is not null)
                throw new StripeBillingException(Unresolved);
            return;
        }
        if (String(session, "status") != "complete")
            throw new StripeBillingException(Unresolved);
        await RequireTerminalSubscriptionAsync(session, attempt.CustomerId, attempt.LiveMode, token);
    }

    private async Task RequireTerminalSubscriptionAsync(JsonElement session, string customerId, bool live, CancellationToken token)
    {
        if (String(session, "subscription") is not { } subscriptionId || !ValidId(subscriptionId, "sub_"))
            throw new StripeBillingException(Unresolved);
        using var exact = await read($"subscriptions/{Uri.EscapeDataString(subscriptionId)}", token);
        var subscription = exact.RootElement;
        if (String(subscription, "id") != subscriptionId || String(subscription, "object") != "subscription" ||
            String(subscription, "customer") != customerId || Boolean(subscription, "livemode") != live ||
            String(subscription, "status") is not ("canceled" or "incomplete_expired"))
            throw new StripeBillingException(Unresolved);

        foreach (var invoiceStatus in new[] { "open", "draft" })
        {
            var invoices = await ReadCompleteListAsync(
                $"invoices?customer={Uri.EscapeDataString(customerId)}&status={invoiceStatus}&limit=100", token);
            foreach (var invoice in invoices)
            {
                if (String(invoice, "object") != "invoice" || String(invoice, "customer") != customerId ||
                    Boolean(invoice, "livemode") != live || String(invoice, "status") != invoiceStatus ||
                    invoiceStatus == "draft" || Integer(invoice, "amount_remaining") is not 0)
                    throw new StripeBillingException(Unresolved);
            }
        }
    }

    private async Task<List<JsonElement>> ReadCompleteListAsync(string path, CancellationToken token)
    {
        using var response = await read(path, token);
        var root = response.RootElement;
        if (String(root, "object") != "list" || Boolean(root, "has_more") != false ||
            !root.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array)
            throw new StripeBillingException(Unresolved);
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var results = new List<JsonElement>();
        foreach (var row in data.EnumerateArray())
        {
            if (String(row, "id") is not { } id || !seen.Add(id))
                throw new StripeBillingException(Unresolved);
            results.Add(row.Clone());
        }
        return results;
    }

    private static bool MatchesAttempt(JsonElement session, StripeCheckoutAttemptEntity attempt) =>
        session.ValueKind == JsonValueKind.Object && session.TryGetProperty("metadata", out var metadata) &&
        String(metadata, AttemptKey) == attempt.AttemptId.ToString("D");

    private static void RequireAttemptSession(JsonElement session, StripeCheckoutAttemptEntity attempt)
    {
        RequireCustomerSession(session, attempt.CustomerId, attempt.LiveMode);
        if (!MatchesAttempt(session, attempt) || String(session, "mode") != "subscription" ||
            String(session, "client_reference_id") != attempt.UserId.ToString("D") ||
            (attempt.SessionId is not null && String(session, "id") != attempt.SessionId) ||
            Integer(session, "expires_at") != attempt.ExpiresAtUtc.ToUnixTimeSeconds() ||
            !session.TryGetProperty("metadata", out var metadata) ||
            String(metadata, UserKey) != attempt.UserId.ToString("D") ||
            String(metadata, TermsKey) != attempt.TermsFingerprint)
            throw new StripeBillingException(Unresolved);
    }

    private static void RequireCustomerSession(JsonElement session, string customer, bool live)
    {
        if (String(session, "object") != "checkout.session" ||
            !ValidId(String(session, "id"), "cs_") || String(session, "customer") != customer ||
            Boolean(session, "livemode") != live)
            throw new StripeBillingException(Unresolved);
    }

    private static bool ValidId(string? value, string prefix) =>
        value is not null && value.Length > prefix.Length && value.Length <= 255 &&
        value.StartsWith(prefix, StringComparison.Ordinal) &&
        value.All(c => char.IsAsciiLetterOrDigit(c) || c == '_');

    private static string? String(JsonElement item, string property) =>
        item.ValueKind == JsonValueKind.Object && item.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString() : null;
    private static bool? Boolean(JsonElement item, string property) =>
        item.ValueKind == JsonValueKind.Object && item.TryGetProperty(property, out var value) && value.ValueKind is JsonValueKind.True or JsonValueKind.False
            ? value.GetBoolean() : null;
    private static long? Integer(JsonElement item, string property) =>
        item.ValueKind == JsonValueKind.Object && item.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt64(out var number)
            ? number : null;
}
