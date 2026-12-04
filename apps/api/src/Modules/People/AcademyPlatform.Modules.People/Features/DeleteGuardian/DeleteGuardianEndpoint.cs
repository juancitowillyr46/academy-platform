using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.People.Features.DeleteGuardian;

internal static class DeleteGuardianEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapDelete("/guardians/{guardianId:guid}", async (Guid guardianId, DeleteGuardianHandler handler, CancellationToken ct) =>
                (await handler.Handle(guardianId, ct)).ToNoContent())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin)
            .WithName("DeleteGuardian")
            .WithTags("Guardians")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
}
