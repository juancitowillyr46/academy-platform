using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.People.Features.GetPlayersSummary;

internal static class GetPlayersSummaryEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/players/summary", async (GetPlayersSummaryHandler handler, CancellationToken ct) => Results.Ok(await handler.Handle(ct)))
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff, TenantRole.Viewer)
            .WithName("GetPlayersSummary")
            .WithTags("Players")
            .Produces<PlayersSummaryResponse>()
            .ProducesProblem(StatusCodes.Status403Forbidden);
}
