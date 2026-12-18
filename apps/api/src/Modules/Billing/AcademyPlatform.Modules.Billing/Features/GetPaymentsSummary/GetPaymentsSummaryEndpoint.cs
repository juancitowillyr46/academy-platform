using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Billing.Features.GetPaymentsSummary;

internal static class GetPaymentsSummaryEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/payments/summary", async (DateOnly? paidOn, GetPaymentsSummaryHandler handler, CancellationToken ct) =>
                (await handler.Handle(paidOn, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff)
            .WithName("GetPaymentsSummary")
            .WithTags("Billing")
            .Produces<PaymentsSummaryResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden);
}
