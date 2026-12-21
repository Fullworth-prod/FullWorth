using FullWorth.API.Data.Configurations;
using Microsoft.EntityFrameworkCore;

namespace FullWorth.API.Data.Entities;

// One current durable attempt per identity. Not a payment record; no card
// data, email, hosted URL, Stripe secret, or complete provider response.
[EntityTypeConfiguration(typeof(StripeCheckoutAttemptEntityConfiguration))]
public sealed class StripeCheckoutAttemptEntity
{
    public Guid UserId { get; set; }
    public Guid AttemptId { get; set; }
    public Guid Revision { get; set; }
    public string CustomerId { get; set; } = string.Empty;
    public bool LiveMode { get; set; }
    public string PriceId { get; set; } = string.Empty;
    public string BillingInterval { get; set; } = string.Empty;
    public int TrialDays { get; set; }
    public string TermsFingerprint { get; set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset ExpiresAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
    public string? SessionId { get; set; }

    public string IdempotencyKey => $"fullworth-checkout-v2-{AttemptId:D}";
}
