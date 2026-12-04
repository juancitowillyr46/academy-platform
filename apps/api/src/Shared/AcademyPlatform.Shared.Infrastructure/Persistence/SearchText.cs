namespace AcademyPlatform.Shared.Infrastructure.Persistence;

/// <summary>Accent- and case-insensitive text for EF queries.</summary>
public static class SearchText
{
    /// <summary>Database function <c>public.normalize_search</c>; only inside an EF query.</summary>
    public static string Normalize(string value) =>
        throw new InvalidOperationException("Only for EF queries.");

    /// <summary><c>LIKE</c> pattern that finds the text anywhere, with its wildcards as plain text (escape character: backslash).</summary>
    public static string ContainsPattern(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        string escaped = text.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("%", "\\%", StringComparison.Ordinal).Replace("_", "\\_", StringComparison.Ordinal);
        return $"%{escaped}%";
    }
}
