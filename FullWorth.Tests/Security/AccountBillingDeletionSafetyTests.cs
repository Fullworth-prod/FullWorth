using System.Net;
using System.Net.Http.Json;
using FullWorth.API.Data;
using FullWorth.API.Services.Contracts;
using FullWorth.Tests.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FullWorth.Tests.Security;

public sealed class AccountBillingDeletionSafetyTests
{
    [Theory]
    [InlineData(AccountBillingDeletionSafety.BillingUnresolved, HttpStatusCode.Conflict, "billing is unresolved", false)]
    [InlineData(AccountBillingDeletionSafety.Unverified, HttpStatusCode.ServiceUnavailable, "could not verify billing safety", false)]
    [InlineData(AccountBillingDeletionSafety.Clear, HttpStatusCode.ServiceUnavailable, "could not verify billing safety", true)]
    public async Task BillingGuardRunsBeforeAnyBankRevocationOrIdentityDeletion(
        AccountBillingDeletionSafety safety, HttpStatusCode expected, string message, bool busy)
    {
        var billing = new BillingGuard(safety, busy);
        var bank = new BankGuard();
        await using var api = new FullWorthApiFactory();
        await using var factory = api.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<IAccountBillingDeletionSafetyGateway>(billing);
            services.AddSingleton<IAccountBankDeletionGateway>(bank);
        }));
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        { BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false });
        var session = await TestUserAuthentication.RegisterAndLoginAsync(client);
        TestUserAuthentication.Authorize(client, session);

        using var request = new HttpRequestMessage(HttpMethod.Delete, "/api/account")
        {
            Content = JsonContent.Create(new { confirmation = "DELETE", currentPassword = "FullWorth!Tests123" })
        };
        using var response = await client.SendAsync(request);
        Assert.Equal(expected, response.StatusCode);
        Assert.Contains(message, await response.Content.ReadAsStringAsync());
        Assert.Equal(busy ? 0 : 1, billing.Calls);
        Assert.Equal(0, bank.Calls);
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<FullWorthDbContext>();
        Assert.True(await db.Users.AnyAsync(user => user.Email == session.Email));
    }

    private sealed class BillingGuard(AccountBillingDeletionSafety result, bool busy) : IAccountBillingDeletionSafetyGateway
    {
        public int Calls { get; private set; }
        public Task<IAsyncDisposable?> TryAcquireAccountLeaseAsync(Guid userId, CancellationToken cancellationToken = default)
            => Task.FromResult<IAsyncDisposable?>(busy ? null : new FixtureLease());
        private sealed class FixtureLease : IAsyncDisposable
        {
            public ValueTask DisposeAsync() => ValueTask.CompletedTask;
        }
        public Task<AccountBillingDeletionSafety> CheckAsync(Guid userId, string? email, CancellationToken cancellationToken = default)
        { Calls++; return Task.FromResult(result); }
    }

    private sealed class BankGuard : IAccountBankDeletionGateway
    {
        public int Calls { get; private set; }
        public Task RevokeExternalAccessAsync(Guid userId, CancellationToken cancellationToken = default)
        { Calls++; throw new InvalidOperationException("Billing denial must precede bank revocation."); }
        public Task ApplyOwnedDataDeletionAsync(Guid userId, CancellationToken cancellationToken = default)
        { Calls++; throw new InvalidOperationException("Billing denial must precede deletion."); }
    }
}
