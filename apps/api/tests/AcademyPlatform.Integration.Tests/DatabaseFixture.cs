using AcademyPlatform.Api.Configuration;
using AcademyPlatform.Modules.Billing;
using AcademyPlatform.Modules.People;
using AcademyPlatform.Modules.Platform;
using AcademyPlatform.Modules.Tenancy;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;
using Testcontainers.PostgreSql;

namespace AcademyPlatform.Integration.Tests;

/// <summary>
/// <c>supabase/postgres</c> container once per run. Order from docs/testing.md:
/// migrations → SQL in <c>database/</c> → <c>app_api</c> role → seed.
/// </summary>
public sealed class DatabaseFixture : IAsyncLifetime
{
    private const string AppApiPassword = "app_api_test_password";

    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder(TestImages.SupabasePostgres)
        .WithDatabase("postgres")
        .WithCommand("-D", "/etc/postgresql") // the image needs its configuration directory (listen_addresses)
        .WithPassword("supabase_test_pw")
        .WithUsername("supabase_admin") // the image creates its roles (incl. postgres) from this superuser
        .Build();

    /// <summary>Migrations user: different from <c>app_api</c> and not subject to RLS because it is the owner.</summary>
    public string AdminConnectionString =>
        new NpgsqlConnectionStringBuilder(_container.GetConnectionString()) { Username = "postgres", Host = "127.0.0.1" }.ConnectionString;

    public string AppApiConnectionString =>
        new NpgsqlConnectionStringBuilder(AdminConnectionString) { Username = "app_api", Password = AppApiPassword }.ConnectionString;

    public Task InitializeAsync() => InitializeCoreAsync();

    public async Task DisposeAsync() => await _container.DisposeAsync();

    public async Task ExecuteAsync(string sql)
    {
        await using var connection = new NpgsqlConnection(AdminConnectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<T?> ScalarAsync<T>(string sql, string? connectionString = null)
    {
        await using var connection = new NpgsqlConnection(connectionString ?? AdminConnectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        object? value = await command.ExecuteScalarAsync();
        return value is null or DBNull ? default : (T)value;
    }

    public Task LoadSeedAsync() => ExecuteAsync(File.ReadAllText(RepoPath("database", "seed", "seed_local.sql")));

    private async Task InitializeCoreAsync()
    {
        await _container.StartAsync();
        await WaitUntilReadyAsync();

        var modelOptions = new ModelConfigurationOptions();
        modelOptions.Assemblies.Add(typeof(TenancyModule).Assembly);
        modelOptions.Assemblies.Add(typeof(PlatformModule).Assembly);
        modelOptions.Assemblies.Add(typeof(PeopleModule).Assembly);
        modelOptions.Assemblies.Add(typeof(BillingModule).Assembly);
        var builder = new DbContextOptionsBuilder<AppDbContext>();
        builder.UseAppDatabase(AdminConnectionString);
        await using (var db = new AppDbContext(builder.Options, Options.Create(modelOptions), new TenantContext()))
        {
            await db.Database.MigrateAsync();
        }

        await ExecuteAsync(File.ReadAllText(RepoPath("database", "roles", "app_api.sql")));
        await ExecuteAsync($"alter role app_api password '{AppApiPassword}'");

        // The image ships an old auth.users; real Supabase Auth has these columns (HU-01.01, HU-01.12). Its owner is not postgres.
        await using (var admin = new NpgsqlConnection(_container.GetConnectionString()))
        {
            await admin.OpenAsync();
            await using var command = new NpgsqlCommand("alter table auth.users add column if not exists email_confirmed_at timestamptz, add column if not exists raw_user_meta_data jsonb", admin);
            await command.ExecuteNonQueryAsync();
        }

        await LoadSeedAsync();
    }

    // The image restarts Postgres while booting: wait until the auth schema exists.
    private async Task WaitUntilReadyAsync()
    {
        Exception? last = null;
        for (int attempt = 0; attempt < 60; attempt++)
        {
            try
            {
                await ScalarAsync<int>("select count(*)::int from auth.users");
                return;
            }
            catch (Exception ex) when (ex is NpgsqlException or InvalidOperationException)
            {
                last = ex;
                await Task.Delay(1000);
            }
        }

        throw new TimeoutException("The test database did not become ready.", last);
    }

    private static string RepoPath(params string[] parts)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "database")))
        {
            dir = dir.Parent;
        }

        return Path.Combine([dir?.FullName ?? throw new DirectoryNotFoundException("database/ not found."), .. parts]);
    }
}

[CollectionDefinition(Name)]
public sealed class DatabaseTests : ICollectionFixture<DatabaseFixture>
{
    public const string Name = "database";
}
