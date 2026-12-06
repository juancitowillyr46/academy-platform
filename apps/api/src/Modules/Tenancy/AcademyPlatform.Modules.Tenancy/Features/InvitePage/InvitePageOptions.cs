using System.ComponentModel.DataAnnotations;

namespace AcademyPlatform.Modules.Tenancy.Features.InvitePage;

/// <summary>
/// <c>InvitePage</c> section (HU-01.13). Only public values: the page sends them to the browser.
/// All are optional; an empty value means "not configured".
/// </summary>
public sealed class InvitePageOptions : IValidatableObject
{
    public const string SectionName = "InvitePage";

    /// <summary>Supabase URL as the phone's browser reaches it (e.g. the PC's LAN address locally).</summary>
    public string? SupabaseUrl { get; init; }

    /// <summary>Supabase public (anon/publishable) key; never the secret key.</summary>
    public string? PublicKey { get; init; }

    public string? IosInstallUrl { get; init; }

    public string? AndroidInstallUrl { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        foreach ((string name, string? value) in new[]
        {
            (nameof(SupabaseUrl), SupabaseUrl), (nameof(IosInstallUrl), IosInstallUrl), (nameof(AndroidInstallUrl), AndroidInstallUrl),
        })
        {
            if (!string.IsNullOrWhiteSpace(value) && ToHttpUri(value) is null)
            {
                yield return new ValidationResult("Must be an absolute http or https URL.", [name]);
            }
        }
    }

    /// <summary>The value as an absolute http/https URI, or null when empty or invalid.</summary>
    internal static Uri? ToHttpUri(string? value) =>
        !string.IsNullOrWhiteSpace(value)
        && Uri.TryCreate(value, UriKind.Absolute, out Uri? uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            ? uri
            : null;
}
