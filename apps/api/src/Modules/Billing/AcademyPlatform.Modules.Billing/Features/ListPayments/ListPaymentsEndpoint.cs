using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using AcademyPlatform.Shared.Kernel.Paging;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Billing.Features.ListPayments;

internal static class ListPaymentsEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/payments", async (DateOnly? paidOn, Guid? playerId, Guid? guardianId, int? page, int? pageSize, ListPaymentsHandler handler, CancellationToken ct) =>
                (await handler.Handle(paidOn, playerId, guardianId, page, pageSize, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff)
            .WithName("ListPayments")
            .WithTags("Billing")
            .Produces<PagedResult<PaymentListItem>>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);
}
