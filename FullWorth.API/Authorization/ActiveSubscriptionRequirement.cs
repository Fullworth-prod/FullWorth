using System.Security.Claims;
using FullWorth.API.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace FullWorth.API.Authorization;

public sealed class ActiveSubscriptionRequirement
    : IAuthorizationRequirement;

public sealed class ActiveSubscriptionAuthorizationHandler(
    FullWorthDbContext dbContext,
    TimeProvider timeProvider,
    IConfiguration configuration,
    SubscriptionAuthorizationTelemetry telemetry)
    : AuthorizationHandler<ActiveSubscriptionRequirement>
{
    public ActiveSubscriptionAuthorizationHandler(
        FullWorthDbContext dbContext,
        TimeProvider timeProvider)
        : this(
            dbContext,
            timeProvider,
            new ConfigurationBuilder().Build(),
            new SubscriptionAuthorizationTelemetry())
    {
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ActiveSubscriptionRequirement requirement)
    {
        if (IsSubscriptionAccessExempt(context.Resource))
        {
            context.Succeed(requirement);
            return;
        }

        var userIdValue =
            context.User.FindFirstValue(
                ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
        {
            telemetry.RecordDenial("missing_user");
            return;
        }

        var nowUtc = timeProvider.GetUtcNow();

        var cohort = SubscriptionRolloutCohortRules.Parse(
                configuration["Subscription:EnforcementCohort"])
            ?? SubscriptionRolloutCohort.All;
        if (!await SubscriptionRolloutCohortRules.IncludesUserAsync(
                dbContext,
                cohort,
                userId,
                nowUtc))
        {
            context.Succeed(requirement);
            return;
        }

        var hasActiveEntitlement =
            await dbContext.Set<Data.Entities.SubscriptionEntitlementEntity>()
                .AsNoTracking()
                .AnyAsync(
                    entitlement =>
                        entitlement.UserId == userId &&
                        !entitlement.IsRevoked &&
                        entitlement.StartsAtUtc <= nowUtc &&
                        (entitlement.EndsAtUtc == null ||
                         entitlement.EndsAtUtc > nowUtc));

        if (hasActiveEntitlement)
        {
            context.Succeed(requirement);
            return;
        }

        telemetry.RecordDenial("inactive_subscription");
    }

    private static bool IsSubscriptionAccessExempt(object? resource)
    {
        var endpoint = resource switch
        {
            HttpContext httpContext => httpContext.GetEndpoint(),
            AuthorizationFilterContext filterContext =>
                filterContext.HttpContext.GetEndpoint(),
            Endpoint directEndpoint => directEndpoint,
            _ => null
        };

        return endpoint?.Metadata
            .GetMetadata<SubscriptionAccessExemptAttribute>()
            is not null;
    }
}
