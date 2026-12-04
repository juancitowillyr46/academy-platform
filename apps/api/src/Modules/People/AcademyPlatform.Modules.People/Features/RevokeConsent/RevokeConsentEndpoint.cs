using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.People.Features.RevokeConsent;

internal static class RevokeConsentEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapPost("/consents/{consentId:guid}/revoke", async (Guid tenantId, Guid consentId, RevokeConsentHandler handler, CancellationToken ct) =>
                (await handler.Handle(consentId, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin)
            .WithName("RevokeConsent")
            .WithTags("Consents")
            .Produces<RevokeConsentResponse>()
            .ProducesProblem(StatusCodes.Status403Forbidden);
}
