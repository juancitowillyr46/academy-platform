using Npgsql;
using Testcontainers.PostgreSql;

namespace AcademyPlatform.Integration.Tests.Conventions;

public sealed class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder(TestImages.SupabasePostgres)
        .WithCommand("-D", "/etc/postgresql")
        .WithUsername("supabase_admin")
        .WithPassword("supabase_test_pw")
        .Build();

    public string ConnectionString => _container.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        // La imagen de Supabase reinicia Postgres durante su arranque: se espera a que acepte conexiones estables.
        for (int attempt = 0; ; attempt++)
        {
            try
            {
                await using var connection = new NpgsqlConnection(ConnectionString);
                await connection.OpenAsync();
                await using var command = new NpgsqlCommand("select count(*) from auth.users", connection);
                await command.ExecuteScalarAsync();
                return;
            }
            catch (Exception ex) when (attempt < 60 && ex is NpgsqlException or InvalidOperationException)
            {
                await Task.Delay(1000);
            }
        }
    }

    async Task IAsyncLifetime.DisposeAsync() => await _container.DisposeAsync();
}

public class EnumCheckVerifierTests : IClassFixture<PostgresFixture>
{
    private readonly PostgresFixture _postgres;

    public EnumCheckVerifierTests(PostgresFixture postgres) => _postgres = postgres;

    [Fact]
    public async Task Matching_enum_and_check_have_no_differences()
    {
        await using NpgsqlConnection connection = await OpenAsync(
            "create table sample_ok (id int, state text check (state in ('ACTIVE','PAST_DUE')))");

        var differences = await EnumCheckVerifier.VerifyAsync(connection, [new EnumColumn(typeof(SampleState), "sample_ok", "state")]);

        Assert.Empty(differences);
    }

    [Fact]
    public async Task Differences_name_the_enum_column_and_value()
    {
        await using NpgsqlConnection connection = await OpenAsync(
            "create table sample_bad (id int, state text check (state in ('ACTIVE','CANCELLED')))");

        var differences = await EnumCheckVerifier.VerifyAsync(connection, [new EnumColumn(typeof(SampleState), "sample_bad", "state")]);

        Assert.Contains(differences, d => d.Contains("SampleState vs sample_bad.state", StringComparison.Ordinal) && d.Contains("'PAST_DUE'", StringComparison.Ordinal));
        Assert.Contains(differences, d => d.Contains("'CANCELLED'", StringComparison.Ordinal));
    }

    private async Task<NpgsqlConnection> OpenAsync(string? setupSql = null)
    {
        var connection = new NpgsqlConnection(_postgres.ConnectionString);
        await connection.OpenAsync();
        if (setupSql is not null)
        {
            await using var command = new NpgsqlCommand(setupSql, connection);
            await command.ExecuteNonQueryAsync();
        }

        return connection;
    }
}
