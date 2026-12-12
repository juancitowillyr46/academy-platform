using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Billing.Features.CreatePackage;

internal static class CreatePackageEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapPost("/enrollment-packages", async (Guid tenantId, CreatePackageRequest request, CreatePackageHandler handler, CancellationToken ct) =>
                (await handler.Handle(request, ct)).ToCreated(p => $"/api/v1/tenants/{tenantId}/enrollment-packages/{p.Id}"))
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin)
            .WithValidation<CreatePackageRequest>()
            .WithName("CreateEnrollmentPackage")
            .WithTags("Billing")
            .Produces<PackageResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden);
}
