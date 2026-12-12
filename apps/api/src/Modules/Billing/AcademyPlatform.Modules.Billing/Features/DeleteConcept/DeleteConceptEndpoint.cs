using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Billing.Features.DeleteConcept;

internal static class DeleteConceptEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapDelete("/billing-concepts/{conceptId:guid}", async (Guid conceptId, DeleteConceptHandler handler, CancellationToken ct) =>
                (await handler.Handle(conceptId, ct)).ToNoContent())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin)
            .WithName("DeleteBillingConcept")
            .WithTags("Billing")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
}
