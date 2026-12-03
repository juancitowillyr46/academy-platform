using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Tenancy.Features.ListMyTenants;

internal static class ListMyTenantsEndpoint
{
    public static void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/api/v1/me/tenants", async (ListMyTenantsHandler handler, CancellationToken ct) => Results.Ok(await handler.Handle(ct)))
            .RequireAuthorization()
            .WithName("ListMyTenants")
            .WithTags("Me")
            .Produces<IReadOnlyList<MyTenantResponse>>()
            .ProducesProblem(StatusCodes.Status401Unauthorized);
}
