using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using AcademyPlatform.Shared.Kernel.Paging;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Billing.Features.ListCharges;

internal static class ListChargesEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/charges", async (Guid? playerId, Guid? guardianId, string? status, bool? overdue, bool? newestFirst, int? page, int? pageSize, ListChargesHandler handler, CancellationToken ct) =>
                (await handler.Handle(playerId, guardianId, status, overdue, newestFirst, page, pageSize, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff)
            .WithName("ListCharges")
            .WithTags("Billing")
            .Produces<PagedResult<ChargeListItem>>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);
}
