using System.Text.RegularExpressions;

namespace AcademyPlatform.Architecture.Tests;

/// <summary>
/// Las operaciones masivas y el SQL directo no pasan por <c>SaveChanges</c>: se saltan el interceptor de auditoría (y el borrado lógico).
/// En <c>src/</c> están prohibidas salvo en los archivos justificados de <see cref="Allowed"/> (ruta relativa completa).
/// </summary>
internal static partial class RawSqlRules
{
    private static readonly string[] Allowed =
    [
        // Lee la membresía con la función resolve_tenant_access (solo lectura, B3).
        "Shared/AcademyPlatform.Shared.Infrastructure/Tenancy/TenantRouteFilter.cs",

        // Llama a create_platform_tenant (HU-01.01): el administrador no es miembro y RLS no le deja escribir con EF; la función audita el alta.
        "Modules/Tenancy/AcademyPlatform.Modules.Tenancy/Features/CreateTenant/CreateTenantHandler.cs",

        // Llama a list_my_tenants (HU-01.02): sin academia en la ruta RLS no deja leer con EF; solo lee, acotada al usuario de la sesión.
        "Modules/Tenancy/AcademyPlatform.Modules.Tenancy/Features/ListMyTenants/ListMyTenantsHandler.cs",

        // Fija y borra usuario y academia en la sesión de Postgres de cada conexión (B5); no toca tablas.
        "Shared/AcademyPlatform.Shared.Infrastructure/Persistence/RlsSessionInterceptor.cs",
    ];

    [GeneratedRegex(@"\b(ExecuteUpdate|ExecuteDelete)(Async)?\s*\(")]
    private static partial Regex BulkOperation();

    [GeneratedRegex(@"\b(ExecuteSql|FromSql|SqlQuery)\w*\s*[(<]")]
    private static partial Regex RawSql();

    [GeneratedRegex(@"\b(CreateCommand|GetDbConnection|NpgsqlCommand|NpgsqlConnection|NpgsqlDataSource)\b|\bExecute(NonQuery|Scalar|Reader)\w*\s*\(")]
    private static partial Regex AdoNet();

    public static IReadOnlyList<string> Validate(string srcRoot)
    {
        var violations = new List<string>();
        string separator = Path.DirectorySeparatorChar.ToString();
        foreach (string file in Directory.EnumerateFiles(srcRoot, "*.cs", SearchOption.AllDirectories))
        {
            string relative = Path.GetRelativePath(srcRoot, file).Replace('\\', '/');
            if (Allowed.Contains(relative, StringComparer.Ordinal) || file.Contains($"{separator}obj{separator}") || file.Contains($"{separator}bin{separator}"))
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

            if (BulkOperation().IsMatch(line))
            {
                yield return $"{path}:{i + 1}: ExecuteUpdate/ExecuteDelete se saltan el interceptor de auditoría; usa SaveChanges.";
            }

            if (RawSql().IsMatch(line))
            {
                yield return $"{path}:{i + 1}: el SQL directo (ExecuteSql/FromSql/SqlQuery) se salta el interceptor de auditoría y los filtros.";
            }

            if (AdoNet().IsMatch(line))
            {
                yield return $"{path}:{i + 1}: el acceso ADO.NET directo (CreateCommand/Npgsql*/ExecuteNonQuery...) se salta el interceptor de auditoría y los filtros.";
            }
        }
    }
}
