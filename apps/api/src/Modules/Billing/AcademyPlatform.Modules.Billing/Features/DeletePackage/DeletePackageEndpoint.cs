using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Billing.Features.DeletePackage;

internal static class DeletePackageEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapDelete("/enrollment-packages/{packageId:guid}", async (Guid packageId, DeletePackageHandler handler, CancellationToken ct) =>
                (await handler.Handle(packageId, ct)).ToNoContent())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin)
            .WithName("DeleteEnrollmentPackage")
            .WithTags("Billing")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);
}
