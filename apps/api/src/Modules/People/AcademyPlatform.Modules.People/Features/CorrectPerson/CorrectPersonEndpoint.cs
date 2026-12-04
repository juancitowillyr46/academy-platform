using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.People.Features.CorrectPerson;

internal static class CorrectPersonEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>
        tenant.MapPatch("/people/{personId:guid}", async (Guid personId, CorrectPersonRequest request, CorrectPersonHandler handler, CancellationToken ct) =>
                (await handler.Handle(personId, request, ct)).ToOk())
            .RequireTenantRole(TenantRole.Owner, TenantRole.Admin)
            .WithValidation<CorrectPersonRequest>()
            .WithName("CorrectPerson")
            .WithTags("People")
            .Produces<CorrectPersonResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
}
