using System.Data;
using System.Data.Common;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace AcademyPlatform.Shared.Infrastructure.Persistence;

public static class SerializableTransaction
{
    private const int AttemptsForTenSimultaneousRequests = 12;
    private const string SerializationFailure = "40001";
    private const string Deadlock = "40P01";
    private const string UniqueViolation = "23505";

    public static Task<Result> RunRetryingConflictsAsync(AppDbContext db, Func<Task<Result>> work, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(db);
        ArgumentNullException.ThrowIfNull(work);
        return CommitOnlySuccessAsync(db, work, result => result.IsSuccess, ct);
    }

    public static Task<Result<T>> RunRetryingConflictsAsync<T>(AppDbContext db, Func<Task<Result<T>>> work, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(db);
        ArgumentNullException.ThrowIfNull(work);
        return CommitOnlySuccessAsync(db, work, result => result.IsSuccess, ct);
    }

    private static async Task<TResult> CommitOnlySuccessAsync<TResult>(AppDbContext db, Func<Task<TResult>> work, Func<TResult, bool> isSuccess, CancellationToken ct)
    {
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
                TResult result = await work();
                if (isSuccess(result))
                {
                    await transaction.CommitAsync(ct);
                }

                return result;
            }
            catch (Exception ex) when (attempt < AttemptsForTenSimultaneousRequests && IsConflictWithAnotherRequest(ex))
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
