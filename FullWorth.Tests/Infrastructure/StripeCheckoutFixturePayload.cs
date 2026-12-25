using Microsoft.AspNetCore.WebUtilities;

namespace FullWorth.Tests.Infrastructure;

// Synthetic provider response echoes only the fields that actual Checkout
// returns for a reservation. No real provider or hosted session is contacted.
internal static class StripeCheckoutFixturePayload
{
    internal static object Open(string encoded, string? url, string sessionId = "cs_test_fixture")
    {
        var form = QueryHelpers.ParseQuery(encoded);
        return new
        {
            @object = "checkout.session",
            id = sessionId,
            customer = form["customer"].ToString(),
            livemode = false,
            mode = "subscription",
            status = "open",
            client_reference_id = form["client_reference_id"].ToString(),
            expires_at = long.Parse(form["expires_at"].ToString(), System.Globalization.CultureInfo.InvariantCulture),
            metadata = new Dictionary<string, string>
            {
                ["billwatch_user_id"] = form["metadata[billwatch_user_id]"].ToString(),
                ["fullworth_checkout_attempt_id"] = form["metadata[fullworth_checkout_attempt_id]"].ToString(),
                ["fullworth_checkout_terms"] = form["metadata[fullworth_checkout_terms]"].ToString()
            },
            url
        };
    }

    internal static object Customer(string id, Guid userId) =>
        new { @object = "customer", id, livemode = false, metadata = new { billwatch_user_id = userId.ToString("D") } };

    internal static object EmptyList() => new { @object = "list", data = Array.Empty<object>(), has_more = false };
}
