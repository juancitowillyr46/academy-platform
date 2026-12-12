using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Paging;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.ListPackages;

public sealed class ListPackagesHandler(AppDbContext db, IAcademyClock clock)
{
    private const int DefaultPageSize = 20;

    public async Task<PagedResult<PackageResponse>> Handle(bool? available, int? page, int? pageSize, CancellationToken ct)
    {
        int size = Math.Clamp(pageSize ?? DefaultPageSize, 1, PagedResult<PackageResponse>.MaxPageSize);
        int number = Math.Clamp(page ?? 1, 1, int.MaxValue / size); // the offset must fit in an int
        IQueryable<EnrollmentPackage> packages = db.Set<EnrollmentPackage>();
        if (available == true)
        {
            // To enroll with today (academy time zone): active, inside its dates and with every concept active.
            DateOnly today = await clock.TodayAsync(ct);
            packages = packages.Where(p => p.IsActive
                && (p.ValidFrom == null || p.ValidFrom <= today)
                && (p.ValidTo == null || p.ValidTo >= today)
                && !db.Set<PackageItem>().Any(i => i.PackageId == p.Id && db.Set<BillingConcept>().Any(c => c.Id == i.ConceptId && !c.IsActive)));
        }

        int total = await packages.CountAsync(ct);
        List<EnrollmentPackage> rows = await packages.AsNoTracking()
            .OrderBy(p => SearchText.Normalize(p.Name)).ThenBy(p => p.Id)
            .Skip((number - 1) * size).Take(size)
            .ToListAsync(ct);
        return PagedResult<PackageResponse>.Create(await PackageResponse.ForAsync(db, rows, ct), number, size, total);
    }
}
