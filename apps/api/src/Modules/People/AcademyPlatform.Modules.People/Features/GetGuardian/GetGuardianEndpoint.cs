using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.People.Features.GetGuardian;

internal static class GetGuardianEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/guardians/{guardianId:guid}", async (Guid tenantId, Guid guardianId, GetGuardianHandler handler, CancellationToken ct) =>
                (await handler.Handle(guardianId, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff, TenantRole.Viewer)
            .WithName("GetGuardian")
            .WithTags("Guardians")
            .Produces<GetGuardianResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);
}
