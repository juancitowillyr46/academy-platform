using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Billing.Features.EnrollPlayer;

internal static class EnrollPlayerEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapPost("/enrollments", async (Guid tenantId, EnrollPlayerRequest request, EnrollPlayerHandler handler, CancellationToken ct) =>
                (await handler.Handle(request, ct)).ToCreated(e => $"/api/v1/tenants/{tenantId}/players/{e.PlayerId}/enrollment"))
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff)
            .WithValidation<EnrollPlayerRequest>()
            .WithName("EnrollPlayer")
            .WithTags("Billing")
            .Produces<EnrollmentResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
}
