using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Tenancy.Features.RenameTenant;

internal static class RenameTenantEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapPatch("", async (Guid tenantId, RenameTenantRequest request, RenameTenantHandler handler, CancellationToken ct) =>
                Results.Ok(await handler.Handle(request, ct)))
            .RequireTenantRole(TenantRole.Owner)
            .WithValidation<RenameTenantRequest>()
            .WithName("RenameTenant")
            .WithTags("Tenants")
            .Produces<RenameTenantResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden);
}
