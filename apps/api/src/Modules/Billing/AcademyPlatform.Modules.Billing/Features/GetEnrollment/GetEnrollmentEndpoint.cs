using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Billing.Features.GetEnrollment;

internal static class GetEnrollmentEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/players/{playerId:guid}/enrollment", async (Guid playerId, GetEnrollmentHandler handler, CancellationToken ct) =>
                (await handler.Handle(playerId, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff)
            .WithName("GetPlayerEnrollment")
            .WithTags("Billing")
            .Produces<EnrollmentResponse>()
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound);
}
