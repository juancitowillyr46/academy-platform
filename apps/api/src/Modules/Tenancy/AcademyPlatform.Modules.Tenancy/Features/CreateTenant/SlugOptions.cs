using System.ComponentModel.DataAnnotations;

namespace AcademyPlatform.Modules.Tenancy.Features.CreateTenant;

/// <summary>Slugs que ninguna academia puede usar (docs/security.md 4.5).</summary>
public sealed class SlugOptions
{
    public const string SectionName = "Slugs";

    [Required, MinLength(1)]
    public string[] Reserved { get; init; } = [];
}
