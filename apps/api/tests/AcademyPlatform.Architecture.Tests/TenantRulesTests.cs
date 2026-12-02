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
}
