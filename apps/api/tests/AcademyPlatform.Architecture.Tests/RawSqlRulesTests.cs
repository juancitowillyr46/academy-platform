using Xunit;

namespace AcademyPlatform.Architecture.Tests;

[Trait("Category", "Architecture")]
public sealed class RawSqlRulesTests
{
    // [Arq] En src/ no hay operaciones masivas ni SQL directo fuera de los archivos justificados.
    [Fact]
    public void Source_has_no_bulk_operations_or_raw_sql_outside_the_allowed_files()
    {
        var violations = RawSqlRules.Validate(Path.Combine(ProjectGraph.ApiRoot, "src"));
        Assert.True(violations.Count == 0, string.Join(Environment.NewLine, violations));
    }

    // [Arq] La regla detecta cada patrón prohibido.
    [Theory]
    [InlineData("db.Set<X>().ExecuteUpdate(s => s.SetProperty(x => x.Name, \"a\"));")]
    [InlineData("await db.Set<X>().ExecuteUpdateAsync(s => s.SetProperty(x => x.Name, \"a\"));")]
    [InlineData("db.Set<X>().Where(x => x.Id == id).ExecuteDelete();")]
    [InlineData("await db.Set<X>().ExecuteDeleteAsync(ct);")]
    [InlineData("await db.Database.ExecuteSqlAsync($\"delete from x\");")]
    [InlineData("db.Database.ExecuteSqlRaw(\"delete from x\");")]
    [InlineData("db.Set<X>().FromSql($\"select * from x\");")]
    [InlineData("db.Set<X>().FromSqlRaw(\"select * from x\");")]
    [InlineData("db.Database.SqlQuery<int>($\"select 1\");")]
    [InlineData("using var command = connection.CreateCommand();")]
    [InlineData("var connection = db.Database.GetDbConnection();")]
    [InlineData("await using var command = new NpgsqlCommand(sql, connection);")]
    [InlineData("await using var connection = new NpgsqlConnection(cs);")]
    [InlineData("await using var source = NpgsqlDataSource.Create(cs);")]
    [InlineData("command.ExecuteNonQuery();")]
    [InlineData("await command.ExecuteNonQueryAsync(ct);")]
    [InlineData("var n = await command.ExecuteScalarAsync(ct);")]
    [InlineData("await using var reader = await command.ExecuteReaderAsync(ct);")]
    public void Rule_reports_each_forbidden_pattern(string line)
    {
        string violation = Assert.Single(RawSqlRules.ValidateSource("Feature.cs", [line]));
        Assert.StartsWith("Feature.cs:1:", violation, StringComparison.Ordinal);
    }

    // [Arq] Comentarios y código normal no se marcan.
    [Fact]
    public void Rule_ignores_comments_and_regular_queries()
    {
        string[] lines = ["// db.Set<X>().ExecuteDelete();", "var b = new NpgsqlConnectionStringBuilder(cs);", "var x = await db.Set<X>().Where(i => i.Id == id).ToListAsync(ct);"];
        Assert.Empty(RawSqlRules.ValidateSource("F.cs", lines));
    }
}
