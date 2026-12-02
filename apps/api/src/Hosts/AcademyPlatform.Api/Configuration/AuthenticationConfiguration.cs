namespace AcademyPlatform.Api.Configuration;

/// <summary>Barrera B2 en el pipeline: primero se autentica el token y después se autoriza.</summary>
public static class AuthenticationConfiguration
{
    public static IApplicationBuilder UseApiAuthentication(this IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);
        return app.UseAuthentication().UseAuthorization();
    }
}
