using System.Net.Http.Headers;
using System.Text.Json;
using FullWorth.API.Data;
using FullWorth.API.Data.Entities;
using FullWorth.API.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace FullWorth.API.Services.Subscriptions;

// Account deletion must not orphan renewable Stripe billing. This boundary
// is deliberately read-only: a user can cancel through the billing portal,
// or request assisted deletion when the provider cannot establish safety.
public sealed class AccountStripeBillingDeletionGateway(
    FullWorthDbContext dbContext,
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration) : IAccountBillingDeletionSafetyGateway
{
    private const string UserMetadataKey = "billwatch_user_id";
    private const int MaximumPages = 100;

    public async Task<IAsyncDisposable?> TryAcquireAccountLeaseAsync(
        Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            return await StripeAccountOperationLease.TryAcquireAsync(dbContext, userId, cancellationToken);
        }
        catch (Exception exception) when (exception is StripeBillingException or Npgsql.NpgsqlException or TimeoutException)
        {
            return null;
        }
    }

    public async Task<AccountBillingDeletionSafety> CheckAsync(
        Guid userId, string? email, CancellationToken cancellationToken = default)
    {
        var options = StripeBillingOptions.FromConfiguration(configuration);
        var hasPaidHistory = await dbContext.SubscriptionEntitlements.AsNoTracking().AnyAsync(
            entitlement => entitlement.UserId == userId && entitlement.Source == SubscriptionEntitlementSource.Paid,
            cancellationToken);

        var reservation = await new StripeCheckoutAttemptStore(dbContext, TimeProvider.System)
            .ReadAsync(userId, cancellationToken);

        // A never-configured beta environment without a paid history has no
        // Stripe profile to check. Disabling checkout must not hide billing
        // history or an existing credential capable of reading it.
        if (string.IsNullOrWhiteSpace(options.SecretKey))
            return options.Enabled || hasPaidHistory || reservation is not null ? AccountBillingDeletionSafety.Unverified : AccountBillingDeletionSafety.Clear;

        var mode = options.SecretKey.StartsWith("sk_test_", StringComparison.Ordinal) ||
                   options.SecretKey.StartsWith("rk_test_", StringComparison.Ordinal) ? false :
                   options.SecretKey.StartsWith("sk_live_", StringComparison.Ordinal) ||
                   options.SecretKey.StartsWith("rk_live_", StringComparison.Ordinal) ? true : (bool?)null;
        if (mode is not bool live || options.SecretKey.Length <= 8 ||
            !options.SecretKey.All(character => char.IsAsciiLetterOrDigit(character) || character == '_'))
            return AccountBillingDeletionSafety.Unverified;

        using var client = httpClientFactory.CreateClient();
        try
        {
            var customerIds = new HashSet<string>(StringComparer.Ordinal);
            if (reservation is not null)
            {
                if (reservation.LiveMode != live)
                    return AccountBillingDeletionSafety.Unverified;
                customerIds.Add(reservation.CustomerId);

                // An unbound durable reservation could mean a provider POST
                // was accepted but the response was lost. Before its fixed
                // expiry + skew buffer, an empty list cannot establish safety.
                if (reservation.SessionId is null &&
                    DateTimeOffset.UtcNow < reservation.ExpiresAtUtc.AddMinutes(5))
                    return AccountBillingDeletionSafety.BillingUnresolved;

                if (reservation.SessionId is null)
                {
                    var protocol = new StripeCheckoutSessionProtocol(
                        (path, token) => ReadAsync(client, options.SecretKey, path, token),
                        TimeProvider.System);
                    var recovery = await protocol.InspectAsync(userId, reservation.CustomerId, live, reservation, cancellationToken);
                    if (recovery.OpenSession is not null || !recovery.CanReplace)
                        return AccountBillingDeletionSafety.BillingUnresolved;
                }

                // For a bound session, verify its exact provider status even
                // if an eventually consistent list omits it.
                if (reservation.SessionId is { } sessionId)
                {
                    using var exactSession = await ReadAsync(client, options.SecretKey,
                        $"checkout/sessions/{Uri.EscapeDataString(sessionId)}", cancellationToken);
                    var session = exactSession.RootElement;
                    RequireCustomerObject(session, reservation.CustomerId, live, "checkout.session");
                    if (String(session, "id") != sessionId ||
                        !session.TryGetProperty("metadata", out var metadata) ||
                        String(metadata, UserMetadataKey) != userId.ToString("D") ||
                        String(metadata, "fullworth_checkout_attempt_id") != reservation.AttemptId.ToString("D") ||
                        String(metadata, "fullworth_checkout_terms") != reservation.TermsFingerprint ||
                        Integer(session, "expires_at") != reservation.ExpiresAtUtc.ToUnixTimeSeconds())
                        return AccountBillingDeletionSafety.Unverified;
                    if (String(session, "status") == "open")
                        return AccountBillingDeletionSafety.BillingUnresolved;
                    if (String(session, "status") is not ("complete" or "expired"))
                        return AccountBillingDeletionSafety.Unverified;
                    // A completed subscription with unsettled payment must not
                    // be orphaned by a missing completed-list result.
                    if (String(session, "status") == "complete")
                    {
                        if (String(session, "payment_status") is not ("paid" or "no_payment_required") ||
                            String(session, "subscription") is not { } subscriptionId ||
                            !subscriptionId.StartsWith("sub_", StringComparison.Ordinal))
                            return AccountBillingDeletionSafety.BillingUnresolved;
                        using var exactSubscription = await ReadAsync(client, options.SecretKey,
                            $"subscriptions/{Uri.EscapeDataString(subscriptionId)}?expand%5B%5D=latest_invoice", cancellationToken);
                        var subscription = exactSubscription.RootElement;
                        RequireCustomerObject(subscription, reservation.CustomerId, live, "subscription");
                        if (String(subscription, "id") != subscriptionId)
                            return AccountBillingDeletionSafety.Unverified;
                        if (String(subscription, "status") is not ("canceled" or "incomplete_expired") &&
                            !IsSettledAndEnding(subscription, reservation.CustomerId, live))
                            return AccountBillingDeletionSafety.BillingUnresolved;
                    }
                }
            }
            var query = Uri.EscapeDataString($"metadata['{UserMetadataKey}']:'{userId:D}'");
            using (var search = await ReadAsync(client, options.SecretKey,
                       $"customers/search?query={query}&limit=100", cancellationToken))
            {
                // Search pagination uses a different cursor. A partial result
                // is not proof of safety; unusually large histories need review.
                var root = search.RootElement;
                if (root.ValueKind != JsonValueKind.Object || String(root, "object") != "search_result" ||
                    Boolean(root, "has_more") != false || !root.TryGetProperty("data", out var data) ||
                    data.ValueKind != JsonValueKind.Array)
                    throw new StripeBillingException("Incomplete provider customer search.");

                foreach (var candidate in data.EnumerateArray())
                    customerIds.Add(RequireOwnedCustomer(candidate, userId, live));
            }

            // Customer Search is eventually consistent. Include immediate
            // exact-email list results, but never another account's metadata.
            if (!string.IsNullOrWhiteSpace(email))
            {
                var customers = await ListAsync(client, options.SecretKey,
                    $"customers?email={Uri.EscapeDataString(email.Trim())}&limit=100", cancellationToken);
                foreach (var candidate in customers)
                {
                    if (IsOwnedCustomer(candidate, userId))
                        customerIds.Add(RequireOwnedCustomer(candidate, userId, live));
                }
            }

            if (customerIds.Count == 0)
                return hasPaidHistory ? AccountBillingDeletionSafety.Unverified : AccountBillingDeletionSafety.Clear;

            foreach (var customerId in customerIds)
            {
                var escaped = Uri.EscapeDataString(customerId);
                using (var exact = await ReadAsync(client, options.SecretKey, $"customers/{escaped}", cancellationToken))
                {
                    if (RequireOwnedCustomer(exact.RootElement, userId, live) != customerId)
                        throw new StripeBillingException("Inconsistent provider customer.");
                }

                var subscriptions = await ListAsync(client, options.SecretKey,
                    $"subscriptions?customer={escaped}&status=all&limit=100&expand%5B%5D=data.latest_invoice", cancellationToken);
                var terminalSubscriptions = new HashSet<string>(StringComparer.Ordinal);
                foreach (var subscription in subscriptions)
                {
                    RequireCustomerObject(subscription, customerId, live, "subscription");
                    var status = String(subscription, "status");
                    if (status is "canceled" or "incomplete_expired")
                    {
                        terminalSubscriptions.Add(String(subscription, "id")!);
                        continue;
                    }
                    if (status is not ("active" or "trialing") || !IsSettledAndEnding(subscription, customerId, live))
                        return AccountBillingDeletionSafety.BillingUnresolved;
                }

                // An open Checkout can create a new subscription even if no
                // subscription is present yet. No provider mutation is issued.
                var sessions = await ListAsync(client, options.SecretKey,
                    $"checkout/sessions?customer={escaped}&status=open&limit=100", cancellationToken);
                foreach (var session in sessions)
                {
                    RequireCustomerObject(session, customerId, live, "checkout.session");
                    if (String(session, "status") != "open") throw new StripeBillingException("Inconsistent open checkout list.");
                    return AccountBillingDeletionSafety.BillingUnresolved;
                }

                // Completed Checkout can still be processing a delayed payment.
                var completed = await ListAsync(client, options.SecretKey,
                    $"checkout/sessions?customer={escaped}&status=complete&limit=100", cancellationToken);
                foreach (var session in completed)
                {
                    RequireCustomerObject(session, customerId, live, "checkout.session");
                    if (String(session, "status") != "complete") throw new StripeBillingException("Inconsistent completed checkout list.");
                    if (String(session, "mode") == "subscription" &&
                        String(session, "payment_status") is not ("paid" or "no_payment_required") &&
                        (String(session, "subscription") is not { } subscriptionId || !terminalSubscriptions.Contains(subscriptionId)))
                        return AccountBillingDeletionSafety.BillingUnresolved;
                }

                // Even a canceled/scheduled-to-end subscription can have an
                // invoice pending collection. Do not strand that payment.
                foreach (var status in new[] { "open", "draft" })
                {
                    var invoices = await ListAsync(client, options.SecretKey,
                        $"invoices?customer={escaped}&status={status}&limit=100", cancellationToken);
                    foreach (var invoice in invoices)
                    {
                        RequireCustomerObject(invoice, customerId, live, "invoice");
                        if (String(invoice, "status") != status) throw new StripeBillingException("Inconsistent invoice list.");
                        if (status == "draft" || Integer(invoice, "amount_remaining") is not 0)
                            return AccountBillingDeletionSafety.BillingUnresolved;
                    }
                }
            }

            return AccountBillingDeletionSafety.Clear;
        }
        catch (Exception exception) when (exception is StripeBillingException or HttpRequestException or JsonException ||
            (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            return AccountBillingDeletionSafety.Unverified;
        }
    }

    private static bool IsSettledAndEnding(JsonElement subscription, string customerId, bool live)
    {
        if (!subscription.TryGetProperty("latest_invoice", out var invoice) || invoice.ValueKind != JsonValueKind.Object ||
            String(invoice, "object") != "invoice" || String(invoice, "customer") != customerId ||
            Boolean(invoice, "livemode") != live || String(invoice, "status") != "paid") return false;

        // The supported FullWorth catalog uses one recurring item. Unusual
        // mixed-interval subscriptions need assisted review, not assumptions
        // about which renewal is prevented by a scheduled end.
        if (!subscription.TryGetProperty("items", out var items) || items.ValueKind != JsonValueKind.Object ||
            Boolean(items, "has_more") != false || !items.TryGetProperty("data", out var data) ||
            data.ValueKind != JsonValueKind.Array || data.GetArrayLength() != 1) return false;

        if (Boolean(subscription, "cancel_at_period_end") == true) return true;
        var cancelAt = Integer(subscription, "cancel_at");
        if (cancelAt is null or <= 0) return false;
        if (String(subscription, "status") == "trialing") return cancelAt == Integer(subscription, "trial_end");
        if (cancelAt == Integer(subscription, "current_period_end")) return true;
        // Current Stripe API versions place billing periods on the items.
        return Integer(data[0], "current_period_end") == cancelAt;
    }

    private static async Task<List<JsonElement>> ListAsync(HttpClient client, string key, string path, CancellationToken token)
    {
        var result = new List<JsonElement>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        string? cursor = null;
        for (var page = 0; page < MaximumPages; page++)
        {
            using var document = await ReadAsync(client, key, cursor is null ? path : $"{path}&starting_after={Uri.EscapeDataString(cursor)}", token);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object || String(root, "object") != "list" ||
                Boolean(root, "has_more") is not bool hasMore || !root.TryGetProperty("data", out var data) ||
                data.ValueKind != JsonValueKind.Array) throw new StripeBillingException("Incomplete provider list.");
            string? last = null;
            foreach (var item in data.EnumerateArray())
            {
                if (String(item, "id") is not { Length: > 0 } id || !seen.Add(id))
                    throw new StripeBillingException("Invalid provider list cursor.");
                last = id;
                result.Add(item.Clone());
            }
            if (!hasMore) return result;
            if (last is null) throw new StripeBillingException("Missing provider list cursor.");
            cursor = last;
        }
        throw new StripeBillingException("Provider list limit exceeded.");
    }

    private static async Task<JsonDocument> ReadAsync(HttpClient client, string key, string path, CancellationToken token)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "https://api.stripe.com/v1/" + path);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", key);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token);
        if (!response.IsSuccessStatusCode) throw new StripeBillingException("Provider read failed.");
        await using var stream = await response.Content.ReadAsStreamAsync(token);
        return await JsonDocument.ParseAsync(stream, cancellationToken: token);
    }

    private static string RequireOwnedCustomer(JsonElement customer, Guid userId, bool live)
    {
        var id = String(customer, "id");
        if (String(customer, "object") != "customer" || Boolean(customer, "livemode") != live ||
            Boolean(customer, "deleted") == true || id is null || !id.StartsWith("cus_", StringComparison.Ordinal) ||
            !IsOwnedCustomer(customer, userId)) throw new StripeBillingException("Unverified provider customer.");
        return id;
    }

    private static bool IsOwnedCustomer(JsonElement customer, Guid userId) =>
        customer.ValueKind == JsonValueKind.Object && customer.TryGetProperty("metadata", out var metadata) &&
        Guid.TryParse(String(metadata, UserMetadataKey), out var owner) && owner == userId;

    private static void RequireCustomerObject(JsonElement item, string customerId, bool live, string objectType)
    {
        if (String(item, "object") != objectType || String(item, "customer") != customerId || Boolean(item, "livemode") != live)
            throw new StripeBillingException("Unverified provider object.");
    }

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
