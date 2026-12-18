using System.Data;
using System.Data.Common;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace AcademyPlatform.Modules.Billing.Features;

internal static class SerializableTransaction
{
    public const int AttemptsForTenSimultaneousPayments = 12;
    private const int DefaultAttempts = 5;
    private const string SerializationFailure = "40001";
    private const string Deadlock = "40P01";
    private const string UniqueViolation = "23505";

    public static async Task<T> RunRetryingConflictsAsync<T>(AppDbContext db, Func<Task<T>> work, CancellationToken ct, int maxAttempts = DefaultAttempts)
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
            catch (Exception ex) when (attempt < maxAttempts && IsConflictWithAnotherRequest(ex))
            {
                db.ChangeTracker.Clear();
                await WaitRandomlyToNotConflictAgainAsync(attempt, ct);
            }
        }
    }

    private static bool IsConflictWithAnotherRequest(Exception ex) =>
        ex.GetBaseException() is DbException { SqlState: SerializationFailure or Deadlock or UniqueViolation };

    private static Task WaitRandomlyToNotConflictAgainAsync(int attempt, CancellationToken ct) =>
        Task.Delay(Random.Shared.Next(5, 20 * attempt), ct);
}
