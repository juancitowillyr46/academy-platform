using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.People.Features.RegisterConsent;

internal static class RegisterConsentEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapPost("/consents", async (Guid tenantId, RegisterConsentRequest request, RegisterConsentHandler handler, CancellationToken ct) =>
                (await handler.Handle(request, ct)).ToCreated(c => $"/api/v1/tenants/{tenantId}/consents?subjectPersonId={c.SubjectPersonId}"))
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff)
            .WithValidation<RegisterConsentRequest>()
            .WithName("RegisterConsent")
            .WithTags("Consents")
            .Produces<ConsentResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status409Conflict);
}
