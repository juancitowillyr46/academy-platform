using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Billing.Features.CreateConcept;

internal static class CreateConceptEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapPost("/billing-concepts", async (Guid tenantId, CreateConceptRequest request, CreateConceptHandler handler, CancellationToken ct) =>
                (await handler.Handle(request, ct)).ToCreated(c => $"/api/v1/tenants/{tenantId}/billing-concepts/{c.Id}"))
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin)
            .WithValidation<CreateConceptRequest>()
            .WithName("CreateBillingConcept")
            .WithTags("Billing")
            .Produces<ConceptResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden);
}
