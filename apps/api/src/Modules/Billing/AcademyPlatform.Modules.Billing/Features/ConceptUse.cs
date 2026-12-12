using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features;

internal static class ConceptUse
{
    /// <summary>In a package that is not deleted (HU-04.01, criteria 3 and 4).</summary>
    public static Task<bool> IsInAPackageAsync(this AppDbContext db, Guid conceptId, CancellationToken ct) =>
        db.Set<PackageItem>().AnyAsync(i => i.ConceptId == conceptId && db.Set<EnrollmentPackage>().Any(p => p.Id == i.PackageId), ct);
}
