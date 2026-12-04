using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.People.Features.RegisterPlayer;

internal static class RegisterPlayerEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapPost("/players", async (Guid tenantId, RegisterPlayerRequest request, RegisterPlayerHandler handler, CancellationToken ct) =>
                (await handler.Handle(request, ct)).ToCreated(p => $"/api/v1/tenants/{tenantId}/players/{p.PlayerId}"))
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff)
            .WithValidation<RegisterPlayerRequest>()
            .WithName("RegisterPlayer")
            .WithTags("Players")
            .Produces<RegisterPlayerResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status409Conflict);
}
