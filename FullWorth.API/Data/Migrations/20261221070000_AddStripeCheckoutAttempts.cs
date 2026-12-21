using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FullWorth.API.Data.Migrations;

[DbContext(typeof(FullWorthDbContext))]
[Migration("20261221070000_AddStripeCheckoutAttempts")]
public sealed class AddStripeCheckoutAttempts : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "StripeCheckoutAttempts",
            columns: table => new
            {
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                AttemptId = table.Column<Guid>(type: "uuid", nullable: false),
                Revision = table.Column<Guid>(type: "uuid", nullable: false),
                CustomerId = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                LiveMode = table.Column<bool>(type: "boolean", nullable: false),
                PriceId = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                BillingInterval = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                TrialDays = table.Column<int>(type: "integer", nullable: false),
                TermsFingerprint = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ExpiresAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                SessionId = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StripeCheckoutAttempts", attempt => attempt.UserId);
                table.ForeignKey("FK_StripeCheckoutAttempts_AspNetUsers_UserId",
                    attempt => attempt.UserId, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade);
                table.CheckConstraint("CK_StripeCheckoutAttempts_TrialDays", "\"TrialDays\" IN (0, 7)");
                table.CheckConstraint("CK_StripeCheckoutAttempts_Interval", "\"BillingInterval\" IN ('monthly', 'yearly')");
                table.CheckConstraint("CK_StripeCheckoutAttempts_Expiry", "\"ExpiresAtUtc\" > \"CreatedAtUtc\" AND \"UpdatedAtUtc\" >= \"CreatedAtUtc\"");
            });

        migrationBuilder.CreateIndex("IX_StripeCheckoutAttempts_AttemptId", "StripeCheckoutAttempts", "AttemptId", unique: true);
        migrationBuilder.CreateIndex("IX_StripeCheckoutAttempts_LiveMode_CustomerId", "StripeCheckoutAttempts",
            new[] { "LiveMode", "CustomerId" }, unique: true);
        migrationBuilder.CreateIndex("IX_StripeCheckoutAttempts_LiveMode_SessionId", "StripeCheckoutAttempts",
            new[] { "LiveMode", "SessionId" }, unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropTable("StripeCheckoutAttempts");
}
