using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Tenancy.Features.ChangeMemberStatus;

internal static class ChangeMemberStatusEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapPatch("/members/{memberId:guid}", async (Guid tenantId, Guid memberId, ChangeMemberStatusRequest request, ChangeMemberStatusHandler handler, CancellationToken ct) =>
                (await handler.Handle(memberId, request, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner)
            .WithValidation<ChangeMemberStatusRequest>()
            .WithName("ChangeMemberStatus")
            .WithTags("Members")
            .Produces<ChangeMemberStatusResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status409Conflict);
}
