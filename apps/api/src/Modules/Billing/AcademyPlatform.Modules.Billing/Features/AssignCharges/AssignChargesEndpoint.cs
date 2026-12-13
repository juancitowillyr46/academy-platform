using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Billing.Features.AssignCharges;

internal static class AssignChargesEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapPost("/enrollments/{enrollmentId:guid}/charges", async (Guid enrollmentId, AssignChargesRequest request, AssignChargesHandler handler, CancellationToken ct) =>
                (await handler.Handle(enrollmentId, request, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff)
            .WithValidation<AssignChargesRequest>()
            .WithName("AssignEnrollmentCharges")
            .WithTags("Billing")
            .Produces<EnrollmentResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
}
