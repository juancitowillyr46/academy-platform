using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.GetEnrollment;

public sealed class GetEnrollmentHandler(AppDbContext db)
{
    /// <summary>The open enrollment of the player; a deleted player has only ended ones.</summary>
    public async Task<Result<EnrollmentResponse>> Handle(Guid playerId, CancellationToken ct)
    {
        Enrollment? enrollment = await db.Set<Enrollment>().AsNoTracking()
            .SingleOrDefaultAsync(e => e.PlayerId == playerId && e.Status != EnrollmentStatus.Ended, ct);
        return enrollment is null ? EnrollmentErrors.EnrollmentNotFound : await EnrollmentResponse.ForAsync(db, enrollment, ct);
    }
}
