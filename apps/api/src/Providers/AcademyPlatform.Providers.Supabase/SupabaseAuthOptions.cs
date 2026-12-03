using System.ComponentModel.DataAnnotations;

namespace AcademyPlatform.Providers.Supabase;

/// <summary><c>SupabaseAuth</c> section. Environment-specific values go in User Secrets or environment variables.</summary>
public sealed class SupabaseAuthOptions
{
    public const string SectionName = "SupabaseAuth";

    /// <summary>Token issuer and base of the public keys (JWKS): <c>{Issuer}/.well-known/jwks.json</c>.</summary>
    [Required]
    [Url]
    public string Issuer { get; set; } = string.Empty;

    [Required]
    public string Audience { get; set; } = string.Empty;

    /// <summary>Fallback with a symmetric secret (HS256). Empty = off; only if Auth publishes no asymmetric keys.</summary>
    public string? JwtSecret { get; set; }
}
