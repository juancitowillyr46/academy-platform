using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.People.Features.LinkGuardian;

internal static class LinkGuardianEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapPost("/players/{playerId:guid}/guardians", async (Guid tenantId, Guid playerId, LinkGuardianRequest request, LinkGuardianHandler handler, CancellationToken ct) =>
                (await handler.Handle(playerId, request, ct)).ToCreated(l => $"/api/v1/tenants/{tenantId}/players/{l.PlayerId}"))
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff)
            .WithValidation<LinkGuardianRequest>()
            .WithName("LinkGuardian")
            .WithTags("Players")
            .Produces<LinkGuardianResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
}
