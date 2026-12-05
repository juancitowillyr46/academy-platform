using System.Text;
using AcademyPlatform.Shared.Contracts;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AcademyPlatform.Providers.Supabase;

public static class SupabaseAuthenticationExtensions
{
    /// <summary>Barrier B2: validates signature (JWKS), issuer, audience and expiration of Supabase JWTs and registers <see cref="ICurrentUser"/> and <see cref="IUserAccounts"/>.</summary>
    public static IServiceCollection AddSupabaseAuthentication(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddOptions<SupabaseAuthOptions>()
            .BindConfiguration(SupabaseAuthOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddHttpClient<IUserAccounts, SupabaseUserAccounts>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<SupabaseAuthOptions>>(Configure);
        services.AddAuthorization();
        return services;
    }

    private static void Configure(JwtBearerOptions options, IOptions<SupabaseAuthOptions> supabase)
    {
        SupabaseAuthOptions auth = supabase.Value;
        var jwks = new JwksSigningKeyProvider(auth.Issuer);

        options.MapInboundClaims = false;
        options.RequireHttpsMetadata = false;
        SymmetricSecurityKey? fallback = string.IsNullOrWhiteSpace(auth.JwtSecret)
            ? null
            : new SymmetricSecurityKey(Encoding.UTF8.GetBytes(auth.JwtSecret));

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            ValidateIssuer = true,
            ValidIssuer = auth.Issuer,
            ValidateAudience = true,
            ValidAudience = auth.Audience,
            ValidateLifetime = true,
            RequireSignedTokens = true,
            RequireExpirationTime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            IssuerSigningKeyResolver = (_, _, _, _) => fallback is null ? jwks.GetKeys() : jwks.GetKeys().Append(fallback),
        };
    }
}
