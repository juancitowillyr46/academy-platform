using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Tenancy.Features.GetReceiptIssuer;

internal static class GetReceiptIssuerEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/receipt-issuer", async (GetReceiptIssuerHandler handler, CancellationToken ct) =>
                (await handler.Handle(ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff)
            .WithName("GetReceiptIssuer")
            .WithTags("LegalProfile")
            .Produces<ReceiptIssuerResponse>()
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status409Conflict);
}
