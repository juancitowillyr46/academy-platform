using AcademyPlatform.Api.Configuration;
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
/// Contenedor <c>supabase/postgres</c> una vez por corrida. Orden de docs/testing.md:
/// migraciones → SQL de <c>database/</c> → rol <c>app_api</c> → seed.
/// </summary>
public sealed class DatabaseFixture : IAsyncLifetime
{
    private const string AppApiPassword = "app_api_test_password";

    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder(TestImages.SupabasePostgres)
        .WithDatabase("postgres")
        .WithCommand("-D", "/etc/postgresql") // la imagen necesita su directorio de configuración (listen_addresses)
        .WithPassword("supabase_test_pw")
        .WithUsername("supabase_admin") // la imagen crea sus roles (incl. postgres) a partir de este superusuario
        .Build();

    /// <summary>Usuario de migraciones: distinto de <c>app_api</c> y no sujeto a RLS por ser propietario.</summary>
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
        var builder = new DbContextOptionsBuilder<AppDbContext>();
        builder.UseAppDatabase(AdminConnectionString);
        await using (var db = new AppDbContext(builder.Options, Options.Create(modelOptions), new TenantContext()))
        {
            await db.Database.MigrateAsync();
        }

        await ExecuteAsync(File.ReadAllText(RepoPath("database", "roles", "app_api.sql")));
        await ExecuteAsync($"alter role app_api password '{AppApiPassword}'");

        // La imagen trae un auth.users antiguo; Supabase Auth real tiene esta columna (HU-01.01). Su dueño no es postgres.
        await using (var admin = new NpgsqlConnection(_container.GetConnectionString()))
        {
            await admin.OpenAsync();
            await using var command = new NpgsqlCommand("alter table auth.users add column if not exists email_confirmed_at timestamptz", admin);
            await command.ExecuteNonQueryAsync();
        }

        await LoadSeedAsync();
    }

    // La imagen reinicia Postgres durante su arranque: se espera a que el esquema auth exista.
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

        throw new TimeoutException("La base de pruebas no quedó lista.", last);
    }

    private static string RepoPath(params string[] parts)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "database")))
        {
            dir = dir.Parent;
        }

        return Path.Combine([dir?.FullName ?? throw new DirectoryNotFoundException("No se encontró database/."), .. parts]);
    }
}

[CollectionDefinition(Name)]
public sealed class DatabaseTests : ICollectionFixture<DatabaseFixture>
{
    public const string Name = "database";
}
