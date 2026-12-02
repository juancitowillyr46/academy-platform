using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Api.Configuration;

/// <summary>Conexión a PostgreSQL como <c>app_api</c> y <c>GET /health/db</c>. La cadena vive en User Secrets o en el entorno.</summary>
public static class DatabaseConfiguration
{
    public const string ConnectionStringName = "Default";

    /// <summary>Opciones compartidas por la API y por quien aplica las migraciones (las migraciones viven en el host).</summary>
    public static DbContextOptionsBuilder UseAppDatabase(this DbContextOptionsBuilder options, string connectionString)
    {
        ArgumentNullException.ThrowIfNull(options);
        return options
            .UseNpgsql(connectionString, npgsql => npgsql.MigrationsAssembly(typeof(DatabaseConfiguration).Assembly.GetName().Name))
            .UseSnakeCaseNamingConvention();
    }

    public static IServiceCollection AddDatabase(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        // Lazy: la cadena se lee al crear el contexto, así las pruebas pueden sustituirla.
        services.AddTenantContext();
        services.AddDbContext<AppDbContext>((sp, options) => options
            .UseAppDatabase(
                sp.GetRequiredService<IConfiguration>().GetConnectionString(ConnectionStringName)
                    ?? throw new InvalidOperationException(
                        $"Falta ConnectionStrings:{ConnectionStringName}. Configúrala con User Secrets (local) o variables de entorno (servidor)."))
            .AddInterceptors(sp.GetRequiredService<TenantSaveChangesInterceptor>(), sp.GetRequiredService<RlsSessionInterceptor>()));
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
