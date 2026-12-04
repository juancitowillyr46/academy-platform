using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.People.Features.GetPlayer;

internal static class GetPlayerEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/players/{playerId:guid}", async (Guid tenantId, Guid playerId, GetPlayerHandler handler, CancellationToken ct) =>
                (await handler.Handle(playerId, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff, TenantRole.Viewer)
            .WithName("GetPlayer")
            .WithTags("Players")
            .Produces<GetPlayerResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);
}
