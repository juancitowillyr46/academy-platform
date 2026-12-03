using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AcademyPlatform.Api.Configuration;

/// <summary>Conexión a PostgreSQL como <c>app_api</c> y <c>GET /health/db</c>. La cadena vive en User Secrets o en el entorno.</summary>
public static class DatabaseConfiguration
{
    public const string ConnectionStringName = "Default";

    /// <summary>Opciones compartidas por la API y por quien aplica las migraciones (las migraciones viven en el host).</summary>
    public static DbContextOptionsBuilder UseAppDatabase(this DbContextOptionsBuilder options, string connectionString)
    {
        ArgumentNullException.ThrowIfNull(options);
        EnsureConnectionResetsOnClose(connectionString);
        return options
            .UseNpgsql(connectionString, npgsql => npgsql.MigrationsAssembly(typeof(DatabaseConfiguration).Assembly.GetName().Name))
            .UseSnakeCaseNamingConvention();
    }

    /// <summary>
    /// B5: el borrado del usuario y la academia de la sesión al devolver la conexión al pool lo respalda el reset de Npgsql;
    /// <c>No Reset On Close=true</c> lo desactivaría, así que la API se niega a arrancar con esa opción.
    /// </summary>
    public static void EnsureConnectionResetsOnClose(string connectionString)
    {
        if (new NpgsqlConnectionStringBuilder(connectionString).NoResetOnClose)
        {
            throw new InvalidOperationException(
                $"ConnectionStrings:{ConnectionStringName} no puede usar 'No Reset On Close=true': la sesión de la base (usuario y academia) podría pasar de una petición a otra.");
        }
    }

    internal static string GetRequiredConnectionString(IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString(ConnectionStringName);
        return string.IsNullOrWhiteSpace(connectionString)
            ? throw new InvalidOperationException(
                $"Falta ConnectionStrings:{ConnectionStringName}. Configúrala con User Secrets (local) o variables de entorno (servidor).")
            : connectionString;
    }

    public static IServiceCollection AddDatabase(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        // Lazy: la cadena se lee al crear el contexto, así las pruebas pueden sustituirla.
        services.AddTenantContext();
        services.AddDbContext<AppDbContext>((sp, options) => options
            .UseAppDatabase(
                GetRequiredConnectionString(sp.GetRequiredService<IConfiguration>()))
            .AddInterceptors(
                sp.GetRequiredService<TenantSaveChangesInterceptor>(),
                sp.GetRequiredService<AuditSaveChangesInterceptor>(), // después del de tenant: audit_logs copia el TenantId ya validado de la fila
                sp.GetRequiredService<RlsSessionInterceptor>()));
        services.AddHostedService<ConnectionStringValidator>(); // falla al arrancar, no en la primera consulta
        services.AddHealthChecks().AddDbContextCheck<AppDbContext>("db", tags: ["db"]);
        return services;
    }

    public static IEndpointRouteBuilder MapDatabaseHealth(this IEndpointRouteBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);
        app.MapHealthChecks("/health/db", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("db"),
            ResponseWriter = (context, report) => context.Response.WriteAsJsonAsync(new { status = report.Status.ToString() }),
        });
        return app;
    }
}

internal sealed class ConnectionStringValidator(IConfiguration configuration) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        DatabaseConfiguration.EnsureConnectionResetsOnClose(DatabaseConfiguration.GetRequiredConnectionString(configuration));
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
