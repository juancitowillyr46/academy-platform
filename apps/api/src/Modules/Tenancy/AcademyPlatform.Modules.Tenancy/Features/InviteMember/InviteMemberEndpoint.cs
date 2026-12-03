using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Tenancy.Features.InviteMember;

internal static class InviteMemberEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapPost("/invitations", async (Guid tenantId, InviteMemberRequest request, InviteMemberHandler handler, CancellationToken ct) =>
                (await handler.Handle(request, ct)).ToCreated(i => $"/api/v1/tenants/{tenantId}/invitations/{i.Id}"))
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin)
            .WithValidation<InviteMemberRequest>()
            .WithName("InviteMember")
            .WithTags("Invitations")
            .Produces<InviteMemberResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);
}
