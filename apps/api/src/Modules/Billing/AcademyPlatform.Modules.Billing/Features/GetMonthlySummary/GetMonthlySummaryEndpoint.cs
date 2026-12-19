using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Billing.Features.GetMonthlySummary;

internal static class GetMonthlySummaryEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/payments/monthly-summary", async (GetMonthlySummaryHandler handler, CancellationToken ct) => Results.Ok(await handler.Handle(ct)))
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin)
            .WithName("GetMonthlySummary")
            .WithTags("Billing")
            .Produces<MonthlySummaryResponse>()
            .ProducesProblem(StatusCodes.Status403Forbidden);
}
