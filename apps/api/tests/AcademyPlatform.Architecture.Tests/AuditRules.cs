using System.Text.RegularExpressions;

namespace AcademyPlatform.Architecture.Tests;

/// <summary>Regla de auditoría (ADR 0023): en <c>src/</c> solo el interceptor de auditoría crea filas de <c>AuditLog</c>.</summary>
internal static partial class AuditRules
{
    private const string Allowed = "Shared/AcademyPlatform.Shared.Infrastructure/Persistence/AuditSaveChangesInterceptor.cs";

    [GeneratedRegex(@"\bnew\s+AuditLog\b(?!\w)")]
    private static partial Regex CreatesAuditLog();

    [GeneratedRegex(@"Set<AuditLog>\(\)\s*\.\s*(Add|AddAsync|AddRange|AddRangeAsync|Attach|Update|Remove)\b|\.\s*(Add|AddAsync|Attach)<AuditLog>")]
    private static partial Regex WritesAuditLogSet();

    public static IReadOnlyList<string> Validate(string srcRoot)
    {
        var violations = new List<string>();
        string separator = Path.DirectorySeparatorChar.ToString();
        foreach (string file in Directory.EnumerateFiles(srcRoot, "*.cs", SearchOption.AllDirectories))
        {
            string relative = Path.GetRelativePath(srcRoot, file).Replace('\\', '/');
            if (relative == Allowed || file.Contains($"{separator}obj{separator}") || file.Contains($"{separator}bin{separator}"))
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
            string line = lines[i];
            if (line.TrimStart().StartsWith("//", StringComparison.Ordinal))
            {
                continue;
            }

            if (CreatesAuditLog().IsMatch(line) || WritesAuditLogSet().IsMatch(line))
            {
                yield return $"{path}:{i + 1}: audit_logs solo lo escribe el interceptor de auditoría.";
            }
        }
    }
}
