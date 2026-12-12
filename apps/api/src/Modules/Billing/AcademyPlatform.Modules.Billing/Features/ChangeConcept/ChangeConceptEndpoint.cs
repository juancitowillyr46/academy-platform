using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Billing.Features.ChangeConcept;

internal static class ChangeConceptEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapPatch("/billing-concepts/{conceptId:guid}", async (Guid conceptId, ChangeConceptRequest request, ChangeConceptHandler handler, CancellationToken ct) =>
                (await handler.Handle(conceptId, request, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin)
            .WithValidation<ChangeConceptRequest>()
            .WithName("ChangeBillingConcept")
            .WithTags("Billing")
            .Produces<ConceptResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
}
