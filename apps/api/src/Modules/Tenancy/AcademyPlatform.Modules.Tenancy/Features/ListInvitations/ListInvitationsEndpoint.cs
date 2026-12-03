using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using AcademyPlatform.Shared.Kernel.Paging;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Tenancy.Features.ListInvitations;

internal static class ListInvitationsEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/invitations", async (Guid tenantId, string? status, int? page, int? pageSize, ListInvitationsHandler handler, CancellationToken ct) =>
                (await handler.Handle(status, page, pageSize, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin)
            .WithName("ListInvitations")
            .WithTags("Invitations")
            .Produces<PagedResult<InvitationListItem>>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden);
}
