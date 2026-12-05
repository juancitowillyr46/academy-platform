using AcademyPlatform.Shared.Infrastructure.Http;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Tenancy.Features.JoinWithInvitation;

internal static class JoinWithInvitationEndpoint
{
    // An action (6.2): it creates no resource that can be read, so 200 and not 201.
    public static void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/api/v1/invitations/{token}/join", async (string token, JoinWithInvitationRequest request, JoinWithInvitationHandler handler, CancellationToken ct) =>
                (await handler.Handle(token, request, ct)).ToOk())
            .AllowAnonymous()
            .WithValidation<JoinWithInvitationRequest>()
            .WithName("JoinWithInvitation")
            .WithTags("Invitations")
            .Produces<JoinWithInvitationResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status410Gone);
}
