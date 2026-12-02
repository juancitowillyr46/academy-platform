using Xunit;

namespace AcademyPlatform.Architecture.Tests;

[Trait("Category", "Architecture")]
public sealed class TenantRulesTests
{
    // [Arq] En src/ nadie asigna TenantId, usa SetProperty sobre TenantId ni IgnoreQueryFilters() sin argumentos.
    [Fact]
    public void Source_does_not_bypass_tenant_isolation()
    {
        var violations = TenantRules.Validate(Path.Combine(ProjectGraph.ApiRoot, "src"));
        Assert.True(violations.Count == 0, string.Join(Environment.NewLine, violations));
    }

    // [Arq] La regla detecta cada patrón prohibido e indica archivo y línea.
    [Fact]
    public void Rule_reports_file_and_line_of_each_forbidden_pattern()
    {
        string[] lines =
        [
            "var ok = db.Set<X>().IgnoreQueryFilters([\"SoftDelete\"]);",
            "widget.TenantId = other;",
            "var x = new Widget { TenantId = other };",
            "db.Set<X>().ExecuteUpdate(s => s.SetProperty(w => w.TenantId, other));",
            "db.Set<X>().IgnoreQueryFilters().ToList();",
            "var same = a.TenantId == b.TenantId;",
            "// widget.TenantId = ignored;",
        ];

        string[] found = [.. TenantRules.ValidateSource("Feature.cs", lines)];

        Assert.Equal(4, found.Length);
        Assert.StartsWith("Feature.cs:2:", found[0], StringComparison.Ordinal);
        Assert.StartsWith("Feature.cs:3:", found[1], StringComparison.Ordinal);
        Assert.StartsWith("Feature.cs:4:", found[2], StringComparison.Ordinal);
        Assert.StartsWith("Feature.cs:5:", found[3], StringComparison.Ordinal);
    }

    // [Arq] IgnoreQueryFilters solo admite ["SoftDelete"] (y sus variantes de sintaxis); lo demás falla.
    [Fact]
    public void Rule_allows_only_SoftDelete_in_IgnoreQueryFilters()
    {
        string[] allowed =
        [
            "q.IgnoreQueryFilters([\"SoftDelete\"]);",
            "q.IgnoreQueryFilters(new[] { \"SoftDelete\" });",
            "q.IgnoreQueryFilters(new string[] { \"SoftDelete\" });",
        ];
        string[] forbidden =
        [
            "q.IgnoreQueryFilters();",
            "q.IgnoreQueryFilters([\"Tenant\"]);",
            "q.IgnoreQueryFilters([]);",
            "q.IgnoreQueryFilters([\"SoftDelete\", \"Tenant\"]);",
            "q.IgnoreQueryFilters(filters);",
        ];

        Assert.Empty(TenantRules.ValidateSource("F.cs", allowed));
        Assert.All(forbidden, line => Assert.Single(TenantRules.ValidateSource("F.cs", [line])));
    }

    // [Arq] Las excepciones son por ruta relativa completa, no por nombre de archivo.
    [Fact]
    public void Rule_exceptions_match_the_full_relative_path()
    {
        string root = Path.Combine(Path.GetTempPath(), "tenant-rules-" + Guid.NewGuid().ToString("N"));
        try
        {
            string allowedDir = Path.Combine(root, "Shared", "AcademyPlatform.Shared.Infrastructure", "Tenancy");
            string otherDir = Path.Combine(root, "Modules", "Groups");
            Directory.CreateDirectory(allowedDir);
            Directory.CreateDirectory(otherDir);
            File.WriteAllText(Path.Combine(allowedDir, "TenantContext.cs"), "x.TenantId = y;");
            Assert.Empty(TenantRules.Validate(root));

            File.WriteAllText(Path.Combine(otherDir, "TenantContext.cs"), "x.TenantId = y;");
            string violation = Assert.Single(TenantRules.Validate(root));
            Assert.StartsWith("Modules/Groups/TenantContext.cs:1:", violation, StringComparison.Ordinal);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    // [Arq] También se detecta la asignación de CurrentValue/OriginalValue de TenantId.
    [Fact]
    public void Rule_detects_CurrentValue_and_OriginalValue_assignments()
    {
        string[] lines =
        [
            "entry.Property(e => e.TenantId).CurrentValue = other;",
            "entry.Property(e => e.TenantId).OriginalValue = other;",
            "entry.Property(\"TenantId\").CurrentValue = other;",
            "var same = entry.Property(e => e.TenantId).CurrentValue == other;",
            "var read = entry.Property(e => e.TenantId).OriginalValue;",
        ];

        Assert.Equal(3, TenantRules.ValidateSource("F.cs", lines).Count());
    }

    // [Arq] El interceptor de auditoría queda exento SOLO de asignar TenantId: IgnoreQueryFilters, SetProperty y el resto le siguen aplicando.
    [Fact]
    public void Audit_interceptor_is_exempt_only_from_the_TenantId_assignment_rule()
    {
        string[] lines =
        [
            "var log = new AuditLog { TenantId = row.TenantId };",
            "db.Set<X>().IgnoreQueryFilters().ToList();",
            "db.Set<X>().ExecuteUpdate(s => s.SetProperty(w => w.TenantId, other));",
            "entry.Property(\"TenantId\").CurrentValue = other;",
        ];

        Assert.Empty(TenantRules.ValidateSource("Audit.cs", lines.Take(1).ToArray(), allowTenantIdAssignment: true));
        Assert.Single(TenantRules.ValidateSource("Audit.cs", lines.Take(1).ToArray()));
        string[] stillForbidden = [.. TenantRules.ValidateSource("Audit.cs", lines.Skip(1).ToArray(), allowTenantIdAssignment: true)];
        Assert.Equal(3, stillForbidden.Length);
    }
}
