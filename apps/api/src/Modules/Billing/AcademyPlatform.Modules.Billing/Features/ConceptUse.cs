using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features;

internal static class ConceptUse
{
    /// <summary>
    /// In a package that is not deleted (HU-04.01, criteria 3 and 4), in a monthly item still charged or in a charge that is not void (HU-04.03).
    /// </summary>
    public static async Task<bool> IsConceptInUseAsync(this AppDbContext db, Guid conceptId, CancellationToken ct) =>
        await db.Set<PackageItem>().AnyAsync(i => i.ConceptId == conceptId && db.Set<EnrollmentPackage>().Any(p => p.Id == i.PackageId), ct)
        || await db.Set<EnrollmentItem>().AnyAsync(i => i.ConceptId == conceptId && i.VoidedAt == null
            && db.Set<Enrollment>().Any(e => e.Id == i.EnrollmentId && e.Status != EnrollmentStatus.Ended), ct)
        || await db.Set<Charge>().AnyAsync(c => c.ConceptId == conceptId && c.Status != ChargeStatus.Void, ct);
}
