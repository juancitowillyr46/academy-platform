using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;

namespace AcademyPlatform.Modules.Billing.Features.CreatePackage;

public sealed class CreatePackageHandler(AppDbContext db)
{
    public Task<Result<PackageResponse>> Handle(CreatePackageRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SerializableTransaction.RunAsync<Result<PackageResponse>>(db, async () =>
        {
            var package = new EnrollmentPackage
            {
                Id = Guid.CreateVersion7(),
                Name = request.Name!.Trim(), // the validator requires the name and the items
                Description = PackageWriter.Optional(request.Description),
                ValidFrom = request.ValidFrom,
                ValidTo = request.ValidTo,
                IsActive = request.IsActive ?? true,
            };
            db.Add(package);
            if (await db.SetItemsAsync(package.Id, request.Items!, ct) is { } error)
            {
                return error;
            }

            await db.SaveChangesAsync(ct);
            return (await PackageResponse.ForAsync(db, [package], ct))[0];
        }, ct);
    }
}
