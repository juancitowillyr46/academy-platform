using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Billing.Features.ChangePackage;

internal static class ChangePackageEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapPatch("/enrollment-packages/{packageId:guid}", async (Guid packageId, ChangePackageRequest request, ChangePackageHandler handler, CancellationToken ct) =>
                (await handler.Handle(packageId, request, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin)
            .WithValidation<ChangePackageRequest>()
            .WithName("ChangeEnrollmentPackage")
            .WithTags("Billing")
            .Produces<PackageResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);
}
