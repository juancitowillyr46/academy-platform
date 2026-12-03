using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Tenancy.Features.SaveLegalProfile;

internal static class SaveLegalProfileEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapPut("/legal-profile", async (Guid tenantId, SaveLegalProfileRequest request, SaveLegalProfileHandler handler, CancellationToken ct) =>
                Results.Ok(await handler.Handle(request, ct)))
            .RequireTenantRole(TenantRole.Owner)
            .WithValidation<SaveLegalProfileRequest>()
            .WithName("SaveLegalProfile")
            .WithTags("LegalProfile")
            .Produces<LegalProfileResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden);
}
