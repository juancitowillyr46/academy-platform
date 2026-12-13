using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;

namespace AcademyPlatform.Modules.Billing.Features;

internal static class PackageAvailability
{
    /// <summary>To enroll with on that day: active, inside its dates and with every concept active (HU-04.02).</summary>
    public static IQueryable<EnrollmentPackage> AvailableOn(this IQueryable<EnrollmentPackage> packages, AppDbContext db, DateOnly today) =>
        packages.Where(p => p.IsActive
            && (p.ValidFrom == null || p.ValidFrom <= today)
            && (p.ValidTo == null || p.ValidTo >= today)
            && !db.Set<PackageItem>().Any(i => i.PackageId == p.Id && db.Set<BillingConcept>().Any(c => c.Id == i.ConceptId && !c.IsActive)));
}
