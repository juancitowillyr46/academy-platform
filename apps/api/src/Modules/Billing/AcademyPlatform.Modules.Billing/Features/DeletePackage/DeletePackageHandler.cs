using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.DeletePackage;

public sealed class DeletePackageHandler(AppDbContext db)
{
    public async Task<Result> Handle(Guid packageId, CancellationToken ct)
    {
        EnrollmentPackage? package = await db.Set<EnrollmentPackage>().SingleOrDefaultAsync(p => p.Id == packageId, ct);
        if (package is null)
        {
            return PackageErrors.NotFound;
        }

        db.Remove(package); // soft delete; its items stay and no longer count as use of a concept
        await db.SaveChangesAsync(ct);
        return Result.Success();
    }
}
