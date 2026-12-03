using AcademyPlatform.Shared.Infrastructure.Http;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AcademyPlatform.Modules.Tenancy.Features.AcceptInvitation;

internal static class AcceptInvitationEndpoint
{
    public static void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/api/v1/invitations/{token}/accept", async (string token, AcceptInvitationHandler handler, CancellationToken ct) =>
                (await handler.Handle(token, ct)).ToOk())
            .RequireAuthorization()
            .WithName("AcceptInvitation")
            .WithTags("Me")
            .Produces<AcceptInvitationResponse>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status410Gone);
}
