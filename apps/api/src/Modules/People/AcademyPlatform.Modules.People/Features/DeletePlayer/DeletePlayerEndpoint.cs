using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.People.Features.DeletePlayer;

internal static class DeletePlayerEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapDelete("/players/{playerId:guid}", async (Guid playerId, DeletePlayerHandler handler, CancellationToken ct) =>
                (await handler.Handle(playerId, ct)).ToNoContent())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin)
            .WithName("DeletePlayer")
            .WithTags("Players")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
}
