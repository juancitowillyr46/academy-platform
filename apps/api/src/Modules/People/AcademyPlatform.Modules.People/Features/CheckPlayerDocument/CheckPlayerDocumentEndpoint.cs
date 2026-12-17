using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.People.Features.CheckPlayerDocument;

internal static class CheckPlayerDocumentEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/players/document-in-use", async (Guid tenantId, [AsParameters] CheckPlayerDocumentRequest request, CheckPlayerDocumentHandler handler, CancellationToken ct) =>
                (await handler.Handle(request, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff)
            .WithValidation<CheckPlayerDocumentRequest>()
            .WithName("CheckPlayerDocument")
            .WithTags("Players")
            .Produces<CheckPlayerDocumentResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden);
}
