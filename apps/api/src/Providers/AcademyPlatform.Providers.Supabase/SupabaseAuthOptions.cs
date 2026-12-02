using System.ComponentModel.DataAnnotations;

namespace AcademyPlatform.Providers.Supabase;

/// <summary>Sección <c>SupabaseAuth</c>. Los valores propios del entorno van en User Secrets o variables de entorno.</summary>
public sealed class SupabaseAuthOptions
{
    public const string SectionName = "SupabaseAuth";

    /// <summary>Emisor del token y base de las claves públicas (JWKS): <c>{Issuer}/.well-known/jwks.json</c>.</summary>
    [Required]
    [Url]
    public string Issuer { get; set; } = string.Empty;

    [Required]
    public string Audience { get; set; } = string.Empty;

    /// <summary>Respaldo con secreto simétrico (HS256). Vacío = desactivado; solo si el Auth no publica claves asimétricas.</summary>
    public string? JwtSecret { get; set; }
}
