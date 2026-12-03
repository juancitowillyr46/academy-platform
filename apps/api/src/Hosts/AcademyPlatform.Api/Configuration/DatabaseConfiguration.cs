using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace AcademyPlatform.Api.Configuration;

/// <summary>PostgreSQL connection as <c>app_api</c> and <c>GET /health/db</c>. The connection string lives in User Secrets or the environment.</summary>
public static class DatabaseConfiguration
{
    public const string ConnectionStringName = "Default";

    /// <summary>Options shared by the API and whoever applies the migrations (they live in the host).</summary>
    public static DbContextOptionsBuilder UseAppDatabase(this DbContextOptionsBuilder options, string connectionString)
    {
        ArgumentNullException.ThrowIfNull(options);
        EnsureConnectionResetsOnClose(connectionString);
        return options
            .UseNpgsql(connectionString, npgsql => npgsql.MigrationsAssembly(typeof(DatabaseConfiguration).Assembly.GetName().Name))
            .UseSnakeCaseNamingConvention();
    }

    /// <summary>
    /// B5: Npgsql's reset backs up the cleanup of the session user and academy when a connection returns to the pool;
    /// <c>No Reset On Close=true</c> would turn it off, so the API refuses to start with that option.
    /// </summary>
    public static void EnsureConnectionResetsOnClose(string connectionString)
    {
        if (new NpgsqlConnectionStringBuilder(connectionString).NoResetOnClose)
        {
            throw new InvalidOperationException(
                $"ConnectionStrings:{ConnectionStringName} cannot use 'No Reset On Close=true': the database session (user and academy) could leak from one request to another.");
        }
    }

    internal static string GetRequiredConnectionString(IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString(ConnectionStringName);
        return string.IsNullOrWhiteSpace(connectionString)
            ? throw new InvalidOperationException(
                $"Missing ConnectionStrings:{ConnectionStringName}. Set it with User Secrets (local) or environment variables (server).")
            : connectionString;
    }

    public static IServiceCollection AddDatabase(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        // Lazy: the connection string is read when the context is created, so tests can replace it.
        services.AddTenantContext();
        services.AddDbContext<AppDbContext>((sp, options) => options
            .UseAppDatabase(
                GetRequiredConnectionString(sp.GetRequiredService<IConfiguration>()))
            .AddInterceptors(
                sp.GetRequiredService<TenantSaveChangesInterceptor>(),
                sp.GetRequiredService<AuditSaveChangesInterceptor>(), // after the tenant one: audit_logs copies the row's already validated TenantId
                sp.GetRequiredService<RlsSessionInterceptor>()));
        services.AddHostedService<ConnectionStringValidator>(); // fails at startup, not on the first query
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
