using Xunit;

namespace AcademyPlatform.Architecture.Tests;

[Trait("Category", "Architecture")]
public sealed class AuditRulesTests
{
    // [Arq] En src/ nadie crea AuditLog fuera del interceptor de auditoría.
    [Fact]
    public void Source_does_not_write_audit_logs_outside_the_audit_interceptor()
    {
        var violations = AuditRules.Validate(Path.Combine(ProjectGraph.ApiRoot, "src"));
        Assert.True(violations.Count == 0, string.Join(Environment.NewLine, violations));
    }

    // [Arq] La regla detecta cada forma de escribir audit_logs e indica archivo y línea.
    [Fact]
    public void Rule_reports_file_and_line_of_each_audit_log_write()
    {
        string[] lines =
        [
            "var a = new AuditLog { Entity = \"x\" };",
            "db.Set<AuditLog>().Add(a);",
            "db.Set<AuditLog>().AddRange(list);",
            "db.Add<AuditLog>(a);",
            "var ok = db.Set<AuditLog>().Where(l => l.Entity == \"x\");",
            "services.AddScoped<IEntityTypeConfiguration<AuditLog>, AuditLogConfiguration>();",
            "// new AuditLog();",
        ];

        string[] found = [.. AuditRules.ValidateSource("Feature.cs", lines)];

        Assert.Equal(4, found.Length);
        Assert.StartsWith("Feature.cs:1:", found[0], StringComparison.Ordinal);
        Assert.StartsWith("Feature.cs:4:", found[3], StringComparison.Ordinal);
    }
}
