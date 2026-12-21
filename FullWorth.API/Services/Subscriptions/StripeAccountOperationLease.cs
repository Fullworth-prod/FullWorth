using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using FullWorth.API.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FullWorth.API.Services.Subscriptions;

// Dedicated transaction-scoped advisory lease. Its connection is intentionally
// separate from the scoped context: reservations MUST commit while this lock is
// held, before an external provider side effect. The same key namespace is
// shared with entitlement reconciliation. No process-local fallback in production.
internal sealed class StripeAccountOperationLease : IAsyncDisposable
{
    private static readonly SemaphoreSlim[] FixtureLocks =
        Enumerable.Range(0, 1024).Select(_ => new SemaphoreSlim(1, 1)).ToArray();

    private NpgsqlConnection? connection;
    private NpgsqlTransaction? transaction;
    private SemaphoreSlim? fixtureLock;

    private StripeAccountOperationLease() { }

    internal static long KeyForAccount(Guid userId)
    {
        var digest = SHA256.HashData(Encoding.UTF8.GetBytes($"FullWorth.Stripe.Entitlement:v1:{userId:D}"));
        return BinaryPrimitives.ReadInt64LittleEndian(digest);
    }

    internal static async Task<StripeAccountOperationLease?> TryAcquireAsync(
        FullWorthDbContext db, Guid userId, CancellationToken ct = default)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID required.", nameof(userId));

        var key = KeyForAccount(userId);
        if (db.Database.ProviderName == "Microsoft.EntityFrameworkCore.InMemory")
        {
            var gate = FixtureLocks[(int)(unchecked((ulong)key) % (ulong)FixtureLocks.Length)];
            return await gate.WaitAsync(0, ct)
                ? new StripeAccountOperationLease { fixtureLock = gate }
                : null;
        }

        if (db.Database.ProviderName != "Npgsql.EntityFrameworkCore.PostgreSQL")
            throw new StripeBillingException("FullWorth could not safely coordinate billing.");

        var lease = new StripeAccountOperationLease();
        try
        {
            lease.connection = new NpgsqlConnection(db.Database.GetConnectionString());
            await lease.connection.OpenAsync(ct);
            lease.transaction = await lease.connection.BeginTransactionAsync(ct);
            using var command = new NpgsqlCommand("SELECT pg_try_advisory_xact_lock(@key)",
                lease.connection, lease.transaction);
            command.Parameters.AddWithValue("key", key);
            if (await command.ExecuteScalarAsync(ct) is true)
                return lease;
        }
        catch
        {
            await lease.DisposeAsync();
            throw;
        }

        await lease.DisposeAsync();
        return null;
    }

    public async ValueTask DisposeAsync()
    {
        var gate = Interlocked.Exchange(ref fixtureLock, null);
        var tx = Interlocked.Exchange(ref transaction, null);
        var conn = Interlocked.Exchange(ref connection, null);
        try
        {
            if (tx is not null)
                await tx.DisposeAsync();
        }
        finally
        {
            try
            {
                if (conn is not null)
                    await conn.DisposeAsync();
            }
            finally { gate?.Release(); }
        }
    }
}
