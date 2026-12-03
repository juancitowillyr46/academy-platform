using System.Text.RegularExpressions;

namespace AcademyPlatform.Architecture.Tests;

/// <summary>Isolation rules checked by reading the code of <c>src/</c> (barrier B4, docs/security.md 4.1).</summary>
internal static partial class TenantRules
{
    /// <summary>The only files that may touch <c>TenantId</c>: the interceptor assigns it and the request context stores it.</summary>
    private static readonly string[] Allowed =
    [
        "Shared/AcademyPlatform.Shared.Infrastructure/Tenancy/TenantSaveChangesInterceptor.cs",
        "Shared/AcademyPlatform.Shared.Infrastructure/Tenancy/TenantContext.cs",
    ];

    /// <summary>Exempt ONLY from the rule on assigning <c>TenantId</c> (it copies the audited row's to <c>audit_logs</c>); the other rules apply.</summary>
    private const string AuditInterceptor = "Shared/AcademyPlatform.Shared.Infrastructure/Persistence/AuditSaveChangesInterceptor.cs";

    [GeneratedRegex(@"\bTenantId\s*=(?![=>])")]
    private static partial Regex AssignsTenantId();

    [GeneratedRegex(@"SetProperty\([^)]*TenantId")]
    private static partial Regex SetsTenantId();

    [GeneratedRegex(@"\bTenantId""?\)\s*\.(Current|Original)Value\s*=(?![=>])")]
    private static partial Regex SetsTenantIdValue();

    [GeneratedRegex(@"IgnoreQueryFilters\(")]
    private static partial Regex IgnoresFilters();

    /// <summary>The only allowed form: disabling just the <c>SoftDelete</c> filter.</summary>
    [GeneratedRegex(@"IgnoreQueryFilters\(\s*(new\s*(string\s*)?\[\]\s*\{\s*""SoftDelete""\s*\}|\[\s*""SoftDelete""\s*\])\s*\)")]
    private static partial Regex IgnoresOnlySoftDelete();

    public static IReadOnlyList<string> Validate(string srcRoot)
    {
        var violations = new List<string>();
        foreach (string file in Directory.EnumerateFiles(srcRoot, "*.cs", SearchOption.AllDirectories))
        {
            string relative = Path.GetRelativePath(srcRoot, file).Replace('\\', '/');
            string separator = Path.DirectorySeparatorChar.ToString();
            if (Allowed.Contains(relative, StringComparer.Ordinal) || file.Contains($"{separator}obj{separator}") || file.Contains($"{separator}bin{separator}"))
            {
                continue;
            }

            violations.AddRange(ValidateSource(relative, File.ReadAllLines(file), allowTenantIdAssignment: relative == AuditInterceptor));
        }

        return violations;
    }

    public static IEnumerable<string> ValidateSource(string path, IReadOnlyList<string> lines, bool allowTenantIdAssignment = false)
    {
        ArgumentNullException.ThrowIfNull(lines);
        for (int i = 0; i < lines.Count; i++)
        {
            string line = lines[i];
            if (line.TrimStart().StartsWith("//", StringComparison.Ordinal) || line.TrimStart().StartsWith("///", StringComparison.Ordinal))
            {
                continue;
            }

            if (!allowTenantIdAssignment && AssignsTenantId().IsMatch(line))
            {
                yield return $"{path}:{i + 1}: only the SaveChanges interceptor assigns TenantId.";
            }

            if (SetsTenantId().IsMatch(line))
            {
                yield return $"{path}:{i + 1}: SetProperty on TenantId is forbidden.";
            }

            if (SetsTenantIdValue().IsMatch(line))
            {
                yield return $"{path}:{i + 1}: CurrentValue/OriginalValue of TenantId are never assigned by hand.";
            }

            if (IgnoresFilters().IsMatch(line) && !IgnoresOnlySoftDelete().IsMatch(line))
            {
                yield return $"{path}:{i + 1}: IgnoreQueryFilters only accepts [\"SoftDelete\"]; any other use disables the Tenant filter.";
            }
        }
    }
}
