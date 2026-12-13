using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Modules.People.Contracts;
using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.AssignCharges;

public sealed class AssignChargesHandler(AppDbContext db, IPlayerDirectory players, IAcademyClock clock)
{
    // Serializable: two assignments at once make one read again and find the charges.
    public async Task<Result<EnrollmentResponse>> Handle(Guid enrollmentId, AssignChargesRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        DateOnly today = await clock.TodayAsync(ct);
        return await SerializableTransaction.RunAsync(db, () => AssignAsync(enrollmentId, request, today, ct), ct);
    }

    private async Task<Result<EnrollmentResponse>> AssignAsync(Guid enrollmentId, AssignChargesRequest request, DateOnly today, CancellationToken ct)
    {
        DateOnly startDate = request.StartDate!.Value; // the validator requires it and the day
        Enrollment? enrollment = await db.Set<Enrollment>().SingleOrDefaultAsync(e => e.Id == enrollmentId && e.Status != EnrollmentStatus.Ended, ct);
        if (enrollment is null || await players.FindAsync(enrollment.PlayerId, ct) is not { } player)
        {
            return EnrollmentErrors.EnrollmentNotFound;
        }

        if (!player.IsActive)
        {
            return EnrollmentErrors.PlayerNotActive;
        }

        if (await db.Set<EnrollmentItem>().AnyAsync(i => i.EnrollmentId == enrollmentId && i.VoidedAt == null, ct)
            || await db.Set<Charge>().AnyAsync(c => c.EnrollmentId == enrollmentId && c.Status != ChargeStatus.Void, ct))
        {
            return EnrollmentErrors.HasCharges;
        }

        if (EnrollmentWriter.CheckStartDate(startDate, today) is { } outOfRange)
        {
            return outOfRange;
        }

        enrollment.PackageId = request.PackageId;
        enrollment.BillingDay = (short)request.BillingDay!.Value;
        enrollment.StartDate = startDate;
        if (await db.AddChargesAsync(enrollment, request, player.PrimaryGuardianId, today, ct) is { } error)
        {
            return error;
        }

        await db.SaveChangesAsync(ct);
        return await EnrollmentResponse.ForAsync(db, enrollment, ct);
    }
}
