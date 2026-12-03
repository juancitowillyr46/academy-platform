namespace AcademyPlatform.Api.Configuration;

/// <summary>Barrier B2 in the pipeline: the token is authenticated first, then authorized.</summary>
public static class AuthenticationConfiguration
{
    public static IApplicationBuilder UseApiAuthentication(this IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);
        return app.UseAuthentication().UseAuthorization();
    }
}
