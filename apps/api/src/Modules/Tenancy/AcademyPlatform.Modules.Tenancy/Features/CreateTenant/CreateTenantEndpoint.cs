using AcademyPlatform.Modules.Platform.Contracts;
using AcademyPlatform.Shared.Infrastructure.Http;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Tenancy.Features.CreateTenant;

internal static class CreateTenantEndpoint
{
    private const string Route = "/api/v1/platform/tenants";

    public static void Map(IEndpointRouteBuilder app) =>
        app.MapPost(Route, async (CreateTenantRequest request, CreateTenantHandler handler, CancellationToken ct) =>
                (await handler.Handle(request, ct)).ToCreated(t => $"{Route}/{t.Id}"))
            .RequireAuthorization(PlatformPolicies.PlatformAdmin)
            .WithValidation<CreateTenantRequest>()
            .WithName("CreateTenant")
            .WithTags("Platform")
            .Produces<CreateTenantResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status409Conflict);
}
