using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features.ChangePackage;

public sealed class ChangePackageHandler(AppDbContext db)
{
    public Task<Result<PackageResponse>> Handle(Guid packageId, ChangePackageRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SerializableTransaction.RunAsync<Result<PackageResponse>>(db, async () =>
        {
            EnrollmentPackage? package = await db.Set<EnrollmentPackage>().SingleOrDefaultAsync(p => p.Id == packageId, ct);
            if (package is null)
            {
                return PackageErrors.NotFound;
            }

            package.IsActive = request.IsActive ?? package.IsActive;
            if (!request.OnlyActivation)
            {
                package.Name = request.Name!.Trim(); // the validator requires the name and the items
                package.Description = PackageWriter.Optional(request.Description);
                package.ValidFrom = request.ValidFrom;
                package.ValidTo = request.ValidTo;
                if (await db.SetItemsAsync(package.Id, request.Items!, ct) is { } error)
                {
                    return error;
                }
            }

            await db.SaveChangesAsync(ct);
            return (await PackageResponse.ForAsync(db, [package], ct))[0];
        }, ct);
    }
}
