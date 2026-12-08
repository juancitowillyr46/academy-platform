using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.People.Features.UpdatePlayer;

internal static class UpdatePlayerEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapPatch("/players/{playerId:guid}", async (Guid playerId, UpdatePlayerRequest request, UpdatePlayerHandler handler, CancellationToken ct) =>
                (await handler.Handle(playerId, request, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin)
            .WithValidation<UpdatePlayerRequest>()
            .WithName("UpdatePlayer")
            .WithTags("Players")
            .Produces<UpdatePlayerResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);
}
