using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.People.Features.UnlinkGuardian;

internal static class UnlinkGuardianEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapDelete("/players/{playerId:guid}/guardians/{guardianId:guid}", async (Guid playerId, Guid guardianId, UnlinkGuardianHandler handler, CancellationToken ct) =>
                (await handler.Handle(playerId, guardianId, ct)).ToNoContent())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin)
            .WithName("UnlinkGuardian")
            .WithTags("Players")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
}
