using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.People.Features.CheckGuardianPhone;

internal static class CheckGuardianPhoneEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapGet("/guardians/phone-in-use", async (Guid tenantId, [AsParameters] CheckGuardianPhoneRequest request, CheckGuardianPhoneHandler handler, CancellationToken ct) =>
                (await handler.Handle(request, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin, TenantRole.Staff)
            .WithValidation<CheckGuardianPhoneRequest>()
            .WithName("CheckGuardianPhone")
            .WithTags("Guardians")
            .Produces<CheckGuardianPhoneResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden);
}
