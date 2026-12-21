using FullWorth.API.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FullWorth.API.Data.Configurations;

internal sealed class StripeCheckoutAttemptEntityConfiguration : IEntityTypeConfiguration<StripeCheckoutAttemptEntity>
{
    public void Configure(EntityTypeBuilder<StripeCheckoutAttemptEntity> entity)
    {
        entity.ToTable("StripeCheckoutAttempts", table =>
        {
            table.HasCheckConstraint("CK_StripeCheckoutAttempts_TrialDays", "\"TrialDays\" IN (0, 7)");
            table.HasCheckConstraint("CK_StripeCheckoutAttempts_Interval", "\"BillingInterval\" IN ('monthly', 'yearly')");
            table.HasCheckConstraint("CK_StripeCheckoutAttempts_Expiry", "\"ExpiresAtUtc\" > \"CreatedAtUtc\" AND \"UpdatedAtUtc\" >= \"CreatedAtUtc\"");
        });
        entity.HasKey(attempt => attempt.UserId);
        entity.Property(attempt => attempt.UserId).ValueGeneratedNever();
        entity.Property(attempt => attempt.AttemptId).IsConcurrencyToken();
        entity.Property(attempt => attempt.Revision).IsConcurrencyToken();
        entity.Property(attempt => attempt.CustomerId).HasMaxLength(255).IsRequired();
        entity.Property(attempt => attempt.PriceId).HasMaxLength(255).IsRequired();
        entity.Property(attempt => attempt.BillingInterval).HasMaxLength(7).IsRequired();
        entity.Property(attempt => attempt.TermsFingerprint).HasMaxLength(64).IsRequired();
        entity.Property(attempt => attempt.SessionId).HasMaxLength(255);
        entity.Ignore(attempt => attempt.IdempotencyKey);
        entity.HasIndex(attempt => attempt.AttemptId).IsUnique();
        entity.HasIndex(attempt => new { attempt.LiveMode, attempt.CustomerId }).IsUnique();
        entity.HasIndex(attempt => new { attempt.LiveMode, attempt.SessionId }).IsUnique();
        entity.HasOne<ApplicationUser>().WithMany()
            .HasForeignKey(attempt => attempt.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
