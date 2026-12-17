using System.Data;
using System.Data.Common;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace AcademyPlatform.Modules.Billing.Features;

/// <summary>
/// Saving a package and deleting or changing a concept run serializable, so one of two crossing requests reads again (HU-04.02):
/// a concept cannot be deleted or change its period while a package takes it. Payments too (HU-05.01).
/// </summary>
internal static class SerializableTransaction
{
    private const int DefaultAttempts = 5;

    // Serialization failure, deadlock and the same item inserted twice at once.
    private static readonly string[] Retryable = ["40001", "40P01", "23505"];

    // Payments ask for more attempts: all of an academy take the next number of the same receipt counter.
    public static async Task<T> RunAsync<T>(AppDbContext db, Func<Task<T>> work, CancellationToken ct, int maxAttempts = DefaultAttempts)
    {
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
                T result = await work();
                await transaction.CommitAsync(ct);
                return result;
            }
            catch (Exception ex) when (attempt < maxAttempts && ex.GetBaseException() is DbException { SqlState: { } state } && Retryable.Contains(state))
            {
                db.ChangeTracker.Clear();
                // A short random wait, so the requests that crossed do not cross again.
                await Task.Delay(Random.Shared.Next(5, 20 * attempt), ct);
            }
        }
    }
}
