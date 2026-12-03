using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace AcademyPlatform.Integration.Tests;

/// <summary>La API real con las claves públicas de Supabase sustituidas por una clave de prueba (la descarga del JWKS real la cubre la E2E).</summary>
public sealed class AuthApiFactory(string environment = "Development") : WebApplicationFactory<Program>
{
    public const string Issuer = "http://127.0.0.1:54321/auth/v1";
    public const string Audience = "authenticated";

    public static RsaSecurityKey SigningKey { get; } = new(System.Security.Cryptography.RSA.Create(2048)) { KeyId = "test" };

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.UseEnvironment(environment);
        builder.UseSetting("ConnectionStrings:Default", "Host=127.0.0.1;Port=1;Database=unused;Username=unused;Password=unused"); // obligatoria para arrancar; estas pruebas no tocan la base
        builder.ConfigureServices(services => services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
        {
            options.TokenValidationParameters.IssuerSigningKeyResolver = (_, _, _, _) => [SigningKey];
        }));
    }
}
