using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Modules.People.Contracts;
using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.EnrollPlayer;

public sealed class EnrollPlayerHandler(AppDbContext db, IPlayerDirectory players, IAcademyClock clock)
{
    // Serializable: a second enrollment, a delete of the player or a change of a price at the same time makes one of them read again.
    public async Task<Result<EnrollmentResponse>> Handle(EnrollPlayerRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        DateOnly today = await clock.TodayAsync(ct);
        return await SerializableTransaction.RunAsync<Result<EnrollmentResponse>>(db, async () =>
        {
            Result<Enrollment> enrolled = await EnrollAsync(request, today, ct);
            return enrolled.IsSuccess ? await EnrollmentResponse.ForAsync(db, enrolled.Value, ct) : enrolled.Error;
        }, ct);
    }

    /// <summary>Checks and saves, without a transaction of its own: the caller runs it serializable.</summary>
    internal async Task<Result<Enrollment>> EnrollAsync(EnrollPlayerRequest request, DateOnly today, CancellationToken ct)
    {
        Guid playerId = request.PlayerId!.Value; // the validator requires it, the day and the date
        DateOnly startDate = request.StartDate!.Value;
        if (await players.FindAsync(playerId, ct) is not { } player)
        {
            return EnrollmentErrors.PlayerNotFound;
        }

        if (!player.IsActive)
        {
            return EnrollmentErrors.PlayerNotActive;
        }

        if (await db.Set<Enrollment>().AnyAsync(e => e.PlayerId == playerId && e.Status != EnrollmentStatus.Ended, ct))
        {
            return EnrollmentErrors.AlreadyEnrolled;
        }

        if (EnrollmentWriter.CheckStartDate(startDate, today) is { } outOfRange)
        {
            return outOfRange;
        }

        var enrollment = new Enrollment
        {
            Id = Guid.CreateVersion7(),
            PlayerId = playerId,
            PackageId = request.PackageId,
            BillingDay = (short)request.BillingDay!.Value,
            StartDate = startDate,
        };
        db.Add(enrollment);
        if (!request.IsEmpty() && await db.AddChargesAsync(enrollment, request, player.PrimaryGuardianId, today, ct) is { } error)
        {
            return error;
        }

        await db.SaveChangesAsync(ct);
        return enrollment;
    }
}
