using FullWorth.API.Data;
using FullWorth.API.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FullWorth.API.Services.Identity;

internal sealed class FullWorthUserStore(
    FullWorthDbContext context,
    IdentityErrorDescriber describer)
    : UserStore<ApplicationUser, IdentityRole<Guid>, FullWorthDbContext, Guid>(context, describer)
{
    public override async Task<IList<UserPasskeyInfo>> GetPasskeysAsync(
        ApplicationUser user,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ThrowIfDisposed();
        ArgumentNullException.ThrowIfNull(user);

        // Materialize the existing jsonb value before projecting the transport
        // array. The relational projection cannot read it through the converter.
        var passkeys = await Context.Set<IdentityUserPasskey<Guid>>()
            .AsNoTracking()
            .Where(passkey => passkey.UserId == user.Id)
            .ToListAsync(cancellationToken);

        return passkeys.Select(passkey =>
        {
            var data = passkey.Data;
            return new UserPasskeyInfo(
                passkey.CredentialId,
                data.PublicKey,
                data.CreatedAt,
                data.SignCount,
                data.Transports,
                data.IsUserVerified,
                data.IsBackupEligible,
                data.IsBackedUp,
                data.AttestationObject,
                data.ClientDataJson)
            {
                Name = data.Name
            };
        }).ToList();
    }
}
