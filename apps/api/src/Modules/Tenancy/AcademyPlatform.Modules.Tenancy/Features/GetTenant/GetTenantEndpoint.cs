using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Tenancy.Features.GetTenant;

internal static class GetTenantEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("", async (Guid tenantId, GetTenantHandler handler, CancellationToken ct) => Results.Ok(await handler.Handle(ct)))
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin)
            .WithName("GetTenant")
            .WithTags("Tenants")
            .Produces<GetTenantResponse>()
            .ProducesProblem(StatusCodes.Status403Forbidden);
}
