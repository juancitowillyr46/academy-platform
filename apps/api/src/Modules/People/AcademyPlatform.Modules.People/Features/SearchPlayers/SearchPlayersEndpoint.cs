using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using AcademyPlatform.Shared.Kernel.Paging;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.People.Features.SearchPlayers;

internal static class SearchPlayersEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/players", async (Guid tenantId, string? search, string? status, bool? withoutConsent, bool? withoutCharges, int? page, int? pageSize, SearchPlayersHandler handler, CancellationToken ct) =>
                (await handler.Handle(search, status, withoutConsent, withoutCharges, page, pageSize, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff, TenantRole.Viewer)
            .WithName("SearchPlayers")
            .WithTags("Players")
            .Produces<PagedResult<PlayerListItem>>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden);
}
