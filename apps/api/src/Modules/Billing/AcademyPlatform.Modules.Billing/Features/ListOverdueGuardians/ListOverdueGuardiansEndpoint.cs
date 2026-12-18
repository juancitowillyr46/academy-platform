using AcademyPlatform.Shared.Infrastructure.Tenancy;
using AcademyPlatform.Shared.Kernel.Paging;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Billing.Features.ListOverdueGuardians;

internal static class ListOverdueGuardiansEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/charges/overdue-by-guardian", async (int? page, int? pageSize, ListOverdueGuardiansHandler handler, CancellationToken ct) =>
                Results.Ok(await handler.Handle(page, pageSize, ct)))
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff)
            .WithName("ListOverdueGuardians")
            .WithTags("Billing")
            .Produces<PagedResult<OverdueGuardianListItem>>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden);
}
