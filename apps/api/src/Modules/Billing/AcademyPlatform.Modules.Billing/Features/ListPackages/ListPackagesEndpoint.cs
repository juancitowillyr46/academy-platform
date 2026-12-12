using AcademyPlatform.Shared.Infrastructure.Tenancy;
using AcademyPlatform.Shared.Kernel.Paging;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Billing.Features.ListPackages;

internal static class ListPackagesEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/enrollment-packages", async (bool? available, int? page, int? pageSize, ListPackagesHandler handler, CancellationToken ct) =>
                Results.Ok(await handler.Handle(available, page, pageSize, ct)))
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff)
            .WithName("ListEnrollmentPackages")
            .WithTags("Billing")
            .Produces<PagedResult<PackageResponse>>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden);
}
