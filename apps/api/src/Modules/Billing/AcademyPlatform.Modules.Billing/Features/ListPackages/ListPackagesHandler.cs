using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Paging;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.ListPackages;

public sealed class ListPackagesHandler(AppDbContext db, IAcademyClock clock)
{
    public async Task<PagedResult<PackageResponse>> Handle(bool? available, int? page, int? pageSize, CancellationToken ct)
    {
        var window = PageWindow.From(page, pageSize);
        IQueryable<EnrollmentPackage> packages = db.Set<EnrollmentPackage>();
        if (available == true)
        {
            DateOnly today = await clock.TodayAsync(ct);
            packages = packages.AvailableOn(db, today);
        }

        int total = await packages.CountAsync(ct);
        List<EnrollmentPackage> rows = await packages.AsNoTracking()
            .OrderBy(p => SearchText.Normalize(p.Name)).ThenBy(p => p.Id)
            .Skip(window.Skip).Take(window.Size)
            .ToListAsync(ct);
        return window.ToResult(await PackageResponse.ForAsync(db, rows, ct), total);
    }
}
