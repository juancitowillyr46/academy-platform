using System.Text.RegularExpressions;

namespace AcademyPlatform.Architecture.Tests;

/// <summary>Reglas de aislamiento que se verifican leyendo el código de <c>src/</c> (barrera B4, docs/security.md 4.1).</summary>
internal static partial class TenantRules
{
    /// <summary>Únicos archivos que pueden tocar <c>TenantId</c>: el interceptor lo asigna y el contexto de la petición lo guarda.</summary>
    private static readonly string[] Allowed =
    [
        "Shared/AcademyPlatform.Shared.Infrastructure/Tenancy/TenantSaveChangesInterceptor.cs",
        "Shared/AcademyPlatform.Shared.Infrastructure/Tenancy/TenantContext.cs",
    ];

    /// <summary>Exento SOLO de la regla de asignar <c>TenantId</c> (copia el de la fila auditada a <c>audit_logs</c>); el resto de reglas le aplican.</summary>
    private const string AuditInterceptor = "Shared/AcademyPlatform.Shared.Infrastructure/Persistence/AuditSaveChangesInterceptor.cs";

    [GeneratedRegex(@"\bTenantId\s*=(?![=>])")]
    private static partial Regex AssignsTenantId();

    [GeneratedRegex(@"SetProperty\([^)]*TenantId")]
    private static partial Regex SetsTenantId();

    [GeneratedRegex(@"\bTenantId""?\)\s*\.(Current|Original)Value\s*=(?![=>])")]
    private static partial Regex SetsTenantIdValue();

    [GeneratedRegex(@"IgnoreQueryFilters\(")]
    private static partial Regex IgnoresFilters();

    /// <summary>Única forma permitida: desactivar solo el filtro <c>SoftDelete</c>.</summary>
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
                yield return $"{path}:{i + 1}: TenantId solo lo asigna el interceptor de SaveChanges.";
            }

            if (SetsTenantId().IsMatch(line))
            {
                yield return $"{path}:{i + 1}: SetProperty sobre TenantId está prohibido.";
            }

            if (SetsTenantIdValue().IsMatch(line))
            {
                yield return $"{path}:{i + 1}: CurrentValue/OriginalValue de TenantId no se asignan a mano.";
            }

            if (IgnoresFilters().IsMatch(line) && !IgnoresOnlySoftDelete().IsMatch(line))
            {
                yield return $"{path}:{i + 1}: IgnoreQueryFilters solo admite [\"SoftDelete\"]; cualquier otro uso desactiva el filtro Tenant.";
            }
        }
    }
}
