using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.People.Features.ChangePlayerStatus;

internal static class ChangePlayerStatusEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapPatch("/players/{playerId:guid}", async (Guid playerId, ChangePlayerStatusRequest request, ChangePlayerStatusHandler handler, CancellationToken ct) =>
                (await handler.Handle(playerId, request, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin)
            .WithValidation<ChangePlayerStatusRequest>()
            .WithName("ChangePlayerStatus")
            .WithTags("Players")
            .Produces<ChangePlayerStatusResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);
}
