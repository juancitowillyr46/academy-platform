using System.Globalization;
using System.Text;

namespace AcademyPlatform.Modules.Tenancy.Domain;

/// <summary>Generates an academy's slug from its name (HU-01.01; reused by HU-01.08).</summary>
public static class SlugGenerator
{
    public const int MaxLength = 40;

    /// <summary>Possible slugs in order (<c>x</c>, <c>x-2</c>, <c>x-3</c>…), without the reserved ones. Empty if the name has no letters or numbers.</summary>
    public static IEnumerable<string> Candidates(string name, IReadOnlyCollection<string> reserved)
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(reserved);
        string slug = Normalize(name);
        if (slug.Length == 0)
        {
            yield break;
        }

        for (int number = 1; ; number++)
        {
            string suffix = number == 1 ? "" : string.Create(CultureInfo.InvariantCulture, $"-{number}");
            string candidate = Cut(slug, MaxLength - suffix.Length) + suffix;
            if (!reserved.Contains(candidate))
            {
                yield return candidate;
            }
        }
    }

    private static string Normalize(string name)
    {
        var builder = new StringBuilder(name.Length);
        foreach (char c in name.Normalize(NormalizationForm.FormD))
        {
            if (c == '.' || CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            if (char.IsAsciiLetterOrDigit(c))
            {
                builder.Append(char.ToLowerInvariant(c));
            }
            else if (builder.Length > 0 && builder[^1] != '-')
            {
                builder.Append('-');
            }
        }

        return builder.ToString().Trim('-');
    }

    private static string Cut(string slug, int length)
    {
        if (slug.Length <= length)
        {
            return slug;
        }

        string cut = slug[..length];
        int hyphen = slug[length] == '-' ? -1 : cut.LastIndexOf('-');
        return (hyphen > 0 ? cut[..hyphen] : cut).Trim('-');
    }
}
