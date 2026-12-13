using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.RemoveCharges;

public sealed class RemoveChargesHandler(AppDbContext db, TimeProvider time)
{
    // Serializable: two removals or an assignment at once make one read again.
    public Task<Result<EnrollmentResponse>> Handle(Guid enrollmentId, RemoveChargesRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        string reason = request.Reason!.Trim(); // the validator requires it
        return SerializableTransaction.RunAsync(db, () => RemoveAsync(enrollmentId, reason, ct), ct);
    }

    private async Task<Result<EnrollmentResponse>> RemoveAsync(Guid enrollmentId, string reason, CancellationToken ct)
    {
        Enrollment? enrollment = await db.Set<Enrollment>().SingleOrDefaultAsync(e => e.Id == enrollmentId && e.Status != EnrollmentStatus.Ended, ct);
        if (enrollment is null)
        {
            return EnrollmentErrors.EnrollmentNotFound;
        }

        List<Charge> charges = await db.Set<Charge>().Where(c => c.EnrollmentId == enrollmentId && c.Status != ChargeStatus.Void).ToListAsync(ct);
        if (charges.Count == 0)
        {
            return EnrollmentErrors.WithoutCharges;
        }

        // EP-05 must add the payment allocations to this rule.
        if (charges.Any(c => c.HasPayments))
        {
            return EnrollmentErrors.ChargeHasPayments;
        }

        foreach (Charge charge in charges)
        {
            charge.Void(reason);
        }

        DateTimeOffset now = time.GetUtcNow();
        foreach (EnrollmentItem item in await db.Set<EnrollmentItem>().Where(i => i.EnrollmentId == enrollmentId && i.VoidedAt == null).ToListAsync(ct))
        {
            item.VoidedAt = now;
        }

        enrollment.PackageId = null;
        await db.SaveChangesAsync(ct);
        return await EnrollmentResponse.ForAsync(db, enrollment, ct);
    }
}
