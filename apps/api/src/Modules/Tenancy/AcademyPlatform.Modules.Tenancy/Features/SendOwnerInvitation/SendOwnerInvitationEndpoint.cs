using AcademyPlatform.Modules.Platform.Contracts;
using AcademyPlatform.Shared.Infrastructure.Http;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Tenancy.Features.SendOwnerInvitation;

internal static class SendOwnerInvitationEndpoint
{
    public static void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/api/v1/platform/tenants/{id:guid}/owner-invitation/send", async (Guid id, SendOwnerInvitationHandler handler, CancellationToken ct) =>
                (await handler.Handle(id, ct)).ToOk())
            .RequireAuthorization(PlatformPolicies.PlatformAdmin)
            .WithName("SendOwnerInvitation")
            .WithTags("Platform")
            .Produces<SendOwnerInvitationResponse>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);
}
