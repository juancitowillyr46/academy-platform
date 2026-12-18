using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Tenancy.Features.RevokeInvitation;

internal static class RevokeInvitationEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapPost("/invitations/{invitationId:guid}/revoke", async (Guid tenantId, Guid invitationId, RevokeInvitationHandler handler, CancellationToken ct) =>
                (await handler.Handle(invitationId, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin)
            .WithName("RevokeInvitation")
            .WithTags("Invitations")
            .Produces<RevokeInvitationResponse>()
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
}
