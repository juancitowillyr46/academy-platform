using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using AcademyPlatform.Shared.Kernel.Paging;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.People.Features.SearchGuardians;

internal static class SearchGuardiansEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/guardians", async (Guid tenantId, string? search, string? documentType, string? documentNumber, int? page, int? pageSize, SearchGuardiansHandler handler, CancellationToken ct) =>
                (await handler.Handle(search, documentType, documentNumber, page, pageSize, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff, TenantRole.Viewer)
            .WithName("SearchGuardians")
            .WithTags("Guardians")
            .Produces<PagedResult<GuardianListItem>>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden);
}
