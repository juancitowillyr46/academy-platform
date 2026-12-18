using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Billing.Features.GetAccountStatement;

internal static class GetAccountStatementEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/guardians/{guardianId:guid}/account-statement", async (Guid guardianId, GetAccountStatementHandler handler, CancellationToken ct) =>
                (await handler.Handle(guardianId, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff)
            .WithName("GetAccountStatement")
            .WithTags("Billing")
            .Produces<AccountStatementResponse>()
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);
}
