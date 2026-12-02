using System.Text.RegularExpressions;

namespace AcademyPlatform.Architecture.Tests;

/// <summary>Reglas de aislamiento que se verifican leyendo el código de <c>src/</c> (barrera B4, docs/security.md 4.1).</summary>
internal static partial class TenantRules
{
    /// <summary>Únicos archivos que pueden tocar <c>TenantId</c>: el interceptor lo asigna y el contexto de la petición lo guarda.</summary>
    private static readonly string[] Allowed = ["TenantSaveChangesInterceptor.cs", "TenantContext.cs"];

    [GeneratedRegex(@"\bTenantId\s*=(?![=>])")]
    private static partial Regex AssignsTenantId();

    [GeneratedRegex(@"SetProperty\([^)]*TenantId")]
    private static partial Regex SetsTenantId();

    [GeneratedRegex(@"IgnoreQueryFilters\(\s*\)")]
    private static partial Regex IgnoresAllFilters();

    public static IReadOnlyList<string> Validate(string srcRoot)
    {
        var violations = new List<string>();
        foreach (string file in Directory.EnumerateFiles(srcRoot, "*.cs", SearchOption.AllDirectories))
        {
            string name = Path.GetFileName(file);
            string separator = Path.DirectorySeparatorChar.ToString();
            if (Allowed.Contains(name) || file.Contains($"{separator}obj{separator}") || file.Contains($"{separator}bin{separator}"))
            {
                continue;
            }

            violations.AddRange(ValidateSource(Path.GetRelativePath(srcRoot, file), File.ReadAllLines(file)));
        }

        return violations;
    }

    public static IEnumerable<string> ValidateSource(string path, IReadOnlyList<string> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        for (int i = 0; i < lines.Count; i++)
        {
            string line = lines[i];
            if (line.TrimStart().StartsWith("//", StringComparison.Ordinal) || line.TrimStart().StartsWith("///", StringComparison.Ordinal))
            {
                continue;
            }

            if (AssignsTenantId().IsMatch(line))
            {
                yield return $"{path}:{i + 1}: TenantId solo lo asigna el interceptor de SaveChanges.";
            }

            if (SetsTenantId().IsMatch(line))
            {
                yield return $"{path}:{i + 1}: SetProperty sobre TenantId está prohibido.";
            }

            if (IgnoresAllFilters().IsMatch(line))
            {
                yield return $"{path}:{i + 1}: IgnoreQueryFilters() sin argumentos desactiva el filtro Tenant; usa IgnoreQueryFilters([\"SoftDelete\"]).";
            }
        }
    }
}
