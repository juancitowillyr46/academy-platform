using System.Security.Claims;

namespace AcademyPlatform.Api.Configuration;

/// <summary>Respuesta de <c>GET /dev/me</c>: lo que dice el token.</summary>
public sealed record DevMeResponse(string? Sub, string? Role, string? Aud, string? Iss, long? Exp);

/// <summary>Endpoints de desarrollo; no existen en Production.</summary>
public static class AuthenticationDevEndpoints
{
    public static IEndpointRouteBuilder MapDevEndpoints(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);
        if (app.Environment.IsProduction())
        {
            return app;
        }

        app.MapGet("/dev/me", (ClaimsPrincipal user) => Results.Ok(new DevMeResponse(
                user.FindFirstValue("sub"),
                user.FindFirstValue("role"),
                user.FindFirstValue("aud"),
                user.FindFirstValue("iss"),
                long.TryParse(user.FindFirstValue("exp"), out long exp) ? exp : null)))
            .RequireAuthorization()
            .Produces<DevMeResponse>();
        return app;
    }
}
