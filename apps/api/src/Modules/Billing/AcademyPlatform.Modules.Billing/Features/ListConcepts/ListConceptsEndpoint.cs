using AcademyPlatform.Shared.Infrastructure.Tenancy;
using AcademyPlatform.Shared.Kernel.Paging;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Billing.Features.ListConcepts;

internal static class ListConceptsEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/billing-concepts", async (int? page, int? pageSize, ListConceptsHandler handler, CancellationToken ct) =>
                Results.Ok(await handler.Handle(page, pageSize, ct)))
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff)
            .WithName("ListBillingConcepts")
            .WithTags("Billing")
            .Produces<PagedResult<ConceptResponse>>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden);
}
