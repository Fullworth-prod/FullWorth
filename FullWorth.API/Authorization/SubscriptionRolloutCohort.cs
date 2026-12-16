using FullWorth.API.Data;
using FullWorth.API.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace FullWorth.API.Authorization;

internal enum SubscriptionRolloutCohort
{
    InternalTester,
    BetaTester,
    All
}

internal static class SubscriptionRolloutCohortRules
{
    internal static SubscriptionRolloutCohort? Parse(string? value) =>
        value?.ToUpperInvariant() switch
        {
            "INTERNALTESTER" => SubscriptionRolloutCohort.InternalTester,
            "BETATESTER" => SubscriptionRolloutCohort.BetaTester,
            "ALL" => SubscriptionRolloutCohort.All,
            _ => null
        };

    internal static Task<bool> IncludesUserAsync(
        FullWorthDbContext dbContext,
        SubscriptionRolloutCohort cohort,
        Guid userId,
        DateTimeOffset nowUtc,
        CancellationToken cancellationToken = default)
    {
        if (cohort == SubscriptionRolloutCohort.All)
        {
            return Task.FromResult(true);
        }

        return dbContext.UserProgramMemberships
            .AsNoTracking()
            .AnyAsync(
                membership => membership.UserId == userId &&
                    (membership.Program == UserProgramType.InternalTester ||
                     (cohort == SubscriptionRolloutCohort.BetaTester &&
                      membership.Program == UserProgramType.BetaTester)) &&
                    membership.IsActive &&
                    membership.StartsAtUtc <= nowUtc &&
                    (membership.EndsAtUtc == null ||
                     membership.EndsAtUtc > nowUtc),
                cancellationToken);
    }
}
