using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Billing.Features.GetChargesSummary;

internal static class GetChargesSummaryEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/charges/summary", async (GetChargesSummaryHandler handler, CancellationToken ct) => Results.Ok(await handler.Handle(ct)))
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff)
            .WithName("GetChargesSummary")
            .WithTags("Billing")
            .Produces<ChargesSummaryResponse>()
            .ProducesProblem(StatusCodes.Status403Forbidden);
}
