using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.People.Features.FindPersonByDocument;

internal static class FindPersonByDocumentEndpoint
{
    // Only for the roles that register people: the document tells whether someone exists (HU-02.14).
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/people/by-document", async (Guid tenantId, string? documentType, string? documentNumber, FindPersonByDocumentHandler handler, CancellationToken ct) =>
                (await handler.Handle(documentType, documentNumber, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff)
            .WithName("FindPersonByDocument")
            .WithTags("People")
            .Produces<PersonByDocumentResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden);
}
