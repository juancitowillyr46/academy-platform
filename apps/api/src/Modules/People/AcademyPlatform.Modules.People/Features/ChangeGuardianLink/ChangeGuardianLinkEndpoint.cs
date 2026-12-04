using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.People.Features.ChangeGuardianLink;

internal static class ChangeGuardianLinkEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapPatch("/players/{playerId:guid}/guardians/{guardianId:guid}", async (Guid playerId, Guid guardianId, ChangeGuardianLinkRequest request, ChangeGuardianLinkHandler handler, CancellationToken ct) =>
                (await handler.Handle(playerId, guardianId, request, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin)
            .WithValidation<ChangeGuardianLinkRequest>()
            .WithName("ChangeGuardianLink")
            .WithTags("Players")
            .Produces<ChangeGuardianLinkResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);
}
