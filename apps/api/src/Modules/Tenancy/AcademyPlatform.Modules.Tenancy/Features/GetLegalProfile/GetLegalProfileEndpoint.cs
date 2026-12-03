using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Tenancy.Features.GetLegalProfile;

internal static class GetLegalProfileEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/legal-profile", async (Guid tenantId, GetLegalProfileHandler handler, CancellationToken ct) =>
                (await handler.Handle(ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin)
            .WithName("GetLegalProfile")
            .WithTags("LegalProfile")
            .Produces<LegalProfileResponse>()
            .ProducesProblem(StatusCodes.Status403Forbidden);
}
