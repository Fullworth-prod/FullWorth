using System.Text.Json;

namespace FullWorth.API.Services.Subscriptions;

/// <summary>
/// Resolves risk events through Stripe's charge/payment/invoice/subscription graph.
/// It never accepts invoice or event metadata as a subscription association.
/// </summary>
internal static class StripeChargeRiskResolver
{
    private const int MaxInvoicePaymentPages = 100;

    internal static async Task<IReadOnlyCollection<string>> ResolveAsync(
        string eventType,
        JsonElement eventObject,
        Func<string, CancellationToken, Task<JsonDocument>> retrieve,
        Func<JsonElement, bool> isFullWorthPlan,
        CancellationToken cancellationToken)
    {
        var chargeId = ReadId(eventObject,
            eventType == "charge.refunded" ? "id" : "charge", "ch_");
        if (chargeId is null)
            return [];

        using var chargeDocument = await retrieve(
            $"charges/{Uri.EscapeDataString(chargeId)}", cancellationToken);
        var charge = chargeDocument.RootElement;
        RequireId(charge, chargeId, "ch_");

        var customerId = ReadId(charge, "customer", "cus_");
        if (customerId is null)
            return [];

        var invoiceIds = new HashSet<string>(StringComparer.Ordinal);
        // The older Charge response has an invoice field; newer API versions
        // omit it and use InvoicePayment to associate payments and invoices.
        if (charge.TryGetProperty("invoice", out var legacyInvoice))
        {
            if (legacyInvoice.ValueKind == JsonValueKind.Null)
                return [];
            var invoiceId = ReadId(charge, "invoice", "in_") ?? throw InvalidGraph();
            invoiceIds.Add(invoiceId);
        }
        else
        {
            var paymentIntentId = ReadId(charge, "payment_intent", "pi_");
            if (paymentIntentId is null)
                return [];

            var eventPaymentIntentId = ReadId(eventObject, "payment_intent", "pi_");
            if (eventPaymentIntentId is not null &&
                !string.Equals(eventPaymentIntentId, paymentIntentId, StringComparison.Ordinal))
                throw InvalidGraph();

            await CollectInvoiceIdsAsync(
                paymentIntentId, invoiceIds, retrieve, cancellationToken);
        }

        var subscriptions = new HashSet<string>(StringComparer.Ordinal);
        foreach (var invoiceId in invoiceIds)
        {
            using var invoiceDocument = await retrieve(
                $"invoices/{Uri.EscapeDataString(invoiceId)}", cancellationToken);
            var invoice = invoiceDocument.RootElement;
            RequireId(invoice, invoiceId, "in_");
            if (!string.Equals(ReadId(invoice, "customer", "cus_"), customerId, StringComparison.Ordinal))
                throw InvalidGraph();

            var subscriptionId = ReadSubscriptionId(invoice);
            if (subscriptionId is null)
                continue;

            using var subscriptionDocument = await retrieve(
                $"subscriptions/{Uri.EscapeDataString(subscriptionId)}", cancellationToken);
            var subscription = subscriptionDocument.RootElement;
            RequireId(subscription, subscriptionId, "sub_");
            if (!string.Equals(ReadId(subscription, "customer", "cus_"), customerId, StringComparison.Ordinal))
                throw InvalidGraph();

            if (isFullWorthPlan(subscription))
                subscriptions.Add(subscriptionId);
        }

        return subscriptions.OrderBy(id => id, StringComparer.Ordinal).ToArray();
    }

    private static async Task CollectInvoiceIdsAsync(
        string paymentIntentId,
        HashSet<string> invoiceIds,
        Func<string, CancellationToken, Task<JsonDocument>> retrieve,
        CancellationToken cancellationToken)
    {
        string? startingAfter = null;
        var pageCursors = new HashSet<string>(StringComparer.Ordinal);
        for (var page = 0; page < MaxInvoicePaymentPages; page++)
        {
            var path = $"invoice_payments?payment%5Btype%5D=payment_intent&payment%5Bpayment_intent%5D={Uri.EscapeDataString(paymentIntentId)}&status=paid&limit=100";
            if (startingAfter is not null)
                path += $"&starting_after={Uri.EscapeDataString(startingAfter)}";

            using var document = await retrieve(path, cancellationToken);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object ||
                !root.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array ||
                !root.TryGetProperty("has_more", out var hasMore) ||
                hasMore.ValueKind is not (JsonValueKind.True or JsonValueKind.False))
                throw InvalidGraph();

            string? lastId = null;
            foreach (var payment in data.EnumerateArray())
            {
                var paymentId = ReadId(payment, "id", "inpay_");
                var invoiceId = ReadId(payment, "invoice", "in_");
                if (paymentId is null || invoiceId is null ||
                    ReadString(payment, "status") != "paid" ||
                    !payment.TryGetProperty("payment", out var source) ||
                    ReadString(source, "type") != "payment_intent" ||
                    !string.Equals(ReadId(source, "payment_intent", "pi_"), paymentIntentId, StringComparison.Ordinal))
                    throw InvalidGraph();

                invoiceIds.Add(invoiceId);
                lastId = paymentId;
            }

            if (!hasMore.GetBoolean())
                return;

            if (lastId is null || !pageCursors.Add(lastId))
                throw InvalidGraph();

            startingAfter = lastId;
        }

        // Refuse silent truncation: retry/review instead of acknowledging a
        // partially resolved risk event.
        throw InvalidGraph();
    }

    private static string? ReadSubscriptionId(JsonElement invoice)
    {
        var legacy = ReadId(invoice, "subscription", "sub_");
        string? current = null;
        if (invoice.TryGetProperty("parent", out var parent) &&
            ReadString(parent, "type") == "subscription_details" &&
            parent.TryGetProperty("subscription_details", out var details))
        {
            current = ReadId(details, "subscription", "sub_") ?? throw InvalidGraph();
        }

        if (legacy is not null && current is not null &&
            !string.Equals(legacy, current, StringComparison.Ordinal))
            throw InvalidGraph();

        return current ?? legacy;
    }

    private static void RequireId(JsonElement element, string expectedId, string prefix)
    {
        if (!string.Equals(ReadId(element, "id", prefix), expectedId, StringComparison.Ordinal))
            throw InvalidGraph();
    }

    private static string? ReadId(JsonElement owner, string name, string prefix)
    {
        if (owner.ValueKind != JsonValueKind.Object || !owner.TryGetProperty(name, out var property))
            return null;
        var id = property.ValueKind == JsonValueKind.String
            ? property.GetString()
            : ReadString(property, "id");
        return id is not null && id.Length > prefix.Length && id.Length <= 255 &&
            id.StartsWith(prefix, StringComparison.Ordinal) &&
            id.All(character => char.IsAsciiLetterOrDigit(character) || character == '_')
                ? id
                : null;
    }

    private static string? ReadString(JsonElement owner, string name) =>
        owner.ValueKind == JsonValueKind.Object &&
        owner.TryGetProperty(name, out var property) &&
        property.ValueKind == JsonValueKind.String
            ? property.GetString()
            : null;

    private static StripeBillingException InvalidGraph() =>
        new("The billing provider returned inconsistent charge, invoice or subscription data.");
}
