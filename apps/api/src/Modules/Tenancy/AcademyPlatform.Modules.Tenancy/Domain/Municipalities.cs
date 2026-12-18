using System.Collections.Frozen;

namespace AcademyPlatform.Modules.Tenancy.Domain;

/// <summary>DIVIPOLA codes of DANE, from the same source as <c>packages/domain</c>; a unit test keeps both lists equal.</summary>
public static class Municipalities
{
    private static readonly FrozenDictionary<string, string> NamesByCode = Load();

    public static IEnumerable<string> Codes => NamesByCode.Keys;

    public static bool Exists(string? code) => NameOf(code) is not null;

    public static string? NameOf(string? code) => code is null ? null : NamesByCode.GetValueOrDefault(code);

    private static FrozenDictionary<string, string> Load()
    {
        using Stream list = typeof(Municipalities).Assembly.GetManifestResourceStream("municipalities.csv")
            ?? throw new InvalidOperationException("Missing resource municipalities.csv.");
        using var reader = new StreamReader(list);
        return reader.ReadToEnd()
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(line => line.Split(';'))
            .ToFrozenDictionary(row => row[0], row => row[1], StringComparer.Ordinal);
    }
}
