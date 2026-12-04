using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using AcademyPlatform.Shared.Kernel.Paging;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.People.Features.ListConsents;

internal static class ListConsentsEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/consents", async (Guid tenantId, Guid? subjectPersonId, int? page, int? pageSize, ListConsentsHandler handler, CancellationToken ct) =>
                (await handler.Handle(subjectPersonId, page, pageSize, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff)
            .WithName("ListConsents")
            .WithTags("Consents")
            .Produces<PagedResult<ConsentResponse>>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden);
}
