using System.Text.RegularExpressions;

namespace AcademyPlatform.Architecture.Tests;

/// <summary>
/// Bulk operations and raw SQL do not go through <c>SaveChanges</c>: they skip the audit interceptor (and soft delete).
/// In <c>src/</c> they are forbidden except in the justified files of <see cref="Allowed"/> (full relative path).
/// </summary>
internal static partial class RawSqlRules
{
    private static readonly string[] Allowed =
    [
        // Reads the membership with the function resolve_tenant_access (read only, B3).
        "Shared/AcademyPlatform.Shared.Infrastructure/Tenancy/TenantRouteFilter.cs",

        // Calls create_platform_tenant (HU-01.01): the admin is not a member and RLS blocks writing with EF; the function audits the creation.
        "Modules/Tenancy/AcademyPlatform.Modules.Tenancy/Features/CreateTenant/CreateTenantHandler.cs",

        // Calls list_my_tenants (HU-01.02): with no academy in the route RLS blocks reading with EF; read only, limited to the session user.
        "Modules/Tenancy/AcademyPlatform.Modules.Tenancy/Features/ListMyTenants/ListMyTenantsHandler.cs",

        // Calls member_status_by_email (HU-01.03): app_api cannot read auth.users; read only, limited to the session academy.
        "Modules/Tenancy/AcademyPlatform.Modules.Tenancy/Features/InviteMember/InviteMemberHandler.cs",

        // Calls renew_owner_invitation (HU-01.09): the admin is not a member and RLS blocks EF; the function audits the change.
        "Modules/Tenancy/AcademyPlatform.Modules.Tenancy/Features/SendOwnerInvitation/SendOwnerInvitationHandler.cs",

        // Calls accept_invitation (HU-01.04): with no academy in the route RLS blocks EF; the function audits the change.
        "Modules/Tenancy/AcademyPlatform.Modules.Tenancy/Features/AcceptInvitation/AcceptInvitationHandler.cs",

        // Calls preview_invitation (HU-01.12): with no session or academy RLS hides the invitation; read only. Joining reuses this handler.
        "Modules/Tenancy/AcademyPlatform.Modules.Tenancy/Features/PreviewInvitation/PreviewInvitationHandler.cs",

        // Calls tenant_member_identities (HU-01.05): RLS hides other profiles and app_api cannot read auth.users; read only, limited to the session academy.
        "Modules/Tenancy/AcademyPlatform.Modules.Tenancy/Features/ListMembers/ListMembersHandler.cs",

        // Calls receipt_issuer (HU-05.08): RLS hides the legal data from STAFF; read only, limited to the session academy.
        "Modules/Tenancy/AcademyPlatform.Modules.Tenancy/Infrastructure/ReceiptIssuers.cs",

        // Sets and clears user and academy in the Postgres session of each connection (B5); touches no tables.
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
                yield return $"{path}:{i + 1}: ExecuteUpdate/ExecuteDelete skip the audit interceptor; use SaveChanges.";
            }

            if (RawSql().IsMatch(line))
            {
                yield return $"{path}:{i + 1}: raw SQL (ExecuteSql/FromSql/SqlQuery) skips the audit interceptor and the filters.";
            }

            if (AdoNet().IsMatch(line))
            {
                yield return $"{path}:{i + 1}: direct ADO.NET access (CreateCommand/Npgsql*/ExecuteNonQuery...) skips the audit interceptor and the filters.";
            }
        }
    }
}
