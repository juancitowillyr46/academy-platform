using AcademyPlatform.Shared.Infrastructure.Tenancy;
using AcademyPlatform.Shared.Kernel.Paging;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Tenancy.Features.ListMembers;

internal static class ListMembersEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/members", async (Guid tenantId, int? page, int? pageSize, ListMembersHandler handler, CancellationToken ct) =>
                Results.Ok(await handler.Handle(page, pageSize, ct)))
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin)
            .WithName("ListMembers")
            .WithTags("Members")
            .Produces<PagedResult<MemberListItem>>()
            .ProducesProblem(StatusCodes.Status403Forbidden);
}
