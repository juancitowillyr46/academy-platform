using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Billing.Features.RemoveCharges;

internal static class RemoveChargesEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapPost("/enrollments/{enrollmentId:guid}/charges/void", async (Guid enrollmentId, RemoveChargesRequest request, RemoveChargesHandler handler, CancellationToken ct) =>
                (await handler.Handle(enrollmentId, request, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin)
            .WithValidation<RemoveChargesRequest>()
            .WithName("VoidEnrollmentCharges")
            .WithTags("Billing")
            .Produces<EnrollmentResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
}
