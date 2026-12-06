using System.Text.RegularExpressions;

namespace AcademyPlatform.Architecture.Tests;

/// <summary>
/// ADR 0033: the Supabase secret key (or the old <c>service_role</c> key) is used only by the accounts adapter.
/// In <c>src/</c> it may appear only in the files of <see cref="Allowed"/> (full relative path).
/// </summary>
internal static partial class SecretKeyRules
{
    private static readonly string[] Allowed =
    [
        "Providers/AcademyPlatform.Providers.Supabase/SupabaseAuthOptions.cs",
        "Providers/AcademyPlatform.Providers.Supabase/SupabaseUserAccounts.cs",

        // Names service_role only in a comment: the migration does not touch it (HU-00.05).
        "Hosts/AcademyPlatform.Api/Migrations/20261207120000_RevokeClientRolePrivileges.cs",
    ];

    // HU-01.13: the files of the invitation page are checked too.
    private static readonly string[] SourceExtensions = [".cs", ".json", ".html", ".js", ".css"];

    [GeneratedRegex(@"SecretKey|service_role|sb_secret_", RegexOptions.IgnoreCase)]
    private static partial Regex SecretKey();

    public static IReadOnlyList<string> Validate(string srcRoot)
    {
        var violations = new List<string>();
        string separator = Path.DirectorySeparatorChar.ToString();
        foreach (string file in Directory.EnumerateFiles(srcRoot, "*.*", SearchOption.AllDirectories))
        {
            string relative = Path.GetRelativePath(srcRoot, file).Replace('\\', '/');
            bool source = SourceExtensions.Any(e => file.EndsWith(e, StringComparison.Ordinal));
            if (!source || Allowed.Contains(relative, StringComparer.Ordinal) || file.Contains($"{separator}obj{separator}") || file.Contains($"{separator}bin{separator}"))
            {
                continue;
            }

            violations.AddRange(ValidateSource(relative, File.ReadAllLines(file)));
        }

        return violations;
    }

    public static IEnumerable<string> ValidateSource(string path, IReadOnlyList<string> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        for (int i = 0; i < lines.Count; i++)
        {
            if (SecretKey().IsMatch(lines[i]))
            {
                yield return $"{path}:{i + 1}: the Supabase secret key is used only by the accounts adapter (ADR 0033).";
            }
        }
    }
}
