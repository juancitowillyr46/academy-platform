using System.Collections.Concurrent;
using System.Data.Common;
using AcademyPlatform.Shared.Infrastructure.Http;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace AcademyPlatform.Integration.Tests.Tenancy;

public sealed record CreateWidgetRequest(string Name);

public sealed record ForgedWidgetRequest(Guid TenantId, string Name);

public sealed record WidgetResponse(Guid Id, Guid TenantId, string Name);

public sealed record ItemResponse(Guid Id, Guid TenantId, string Name, DateTimeOffset? DeletedAt, Guid? DeletedBy);

public sealed record AuditEntry(string Action, string Entity, Guid? EntityId, string ActorType, Guid? UserId, string? Changes);

public sealed record DbSession(string? UserId, string? TenantId, int Pid);

/// <summary>The real API connected as <c>app_api</c>, plus test-ONLY academy endpoints over <see cref="TestWidget"/>.</summary>
public sealed class TenantApiFactory(string connectionString) : WebApplicationFactory<Program>
{
    private readonly ServerErrorLog _serverErrors = new();

    /// <summary>Exceptions the API logged as errors (type, PostgreSQL SqlState and message), so a test that gets an unexpected 500 can say why (HU-02.18).</summary>
    public IReadOnlyCollection<string> ServerErrors => _serverErrors.Entries;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:Default", connectionString);
        builder.ConfigureLogging(logging => logging.AddProvider(_serverErrors));
        builder.ConfigureServices(services =>
        {
            services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
                options.TokenValidationParameters.IssuerSigningKeyResolver = (_, _, _, _) => [AuthApiFactory.SigningKey]);
            services.Configure<ModelConfigurationOptions>(o => o.Assemblies.Add(typeof(TestWidget).Assembly));
            services.AddTransient<IStartupFilter, WidgetEndpointsStartupFilter>();
        });
    }

    public static string Token(Guid userId)
    {
        DateTime now = DateTime.UtcNow;
        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = AuthApiFactory.Issuer,
            Audience = AuthApiFactory.Audience,
            NotBefore = now.AddMinutes(-10),
            IssuedAt = now.AddMinutes(-10),
            Expires = now.AddMinutes(10),
            Claims = new Dictionary<string, object> { ["sub"] = userId.ToString(), ["role"] = "authenticated" },
            SigningCredentials = new SigningCredentials(AuthApiFactory.SigningKey, SecurityAlgorithms.RsaSha256),
        });
    }

    // Keeps the errors the API logs with an exception; nothing else is recorded.
    private sealed class ServerErrorLog : ILoggerProvider, ILogger
    {
        private readonly ConcurrentQueue<string> _entries = new();

        public IReadOnlyCollection<string> Entries => _entries;

        public ILogger CreateLogger(string categoryName) => this;

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Error;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel) || exception is null)
            {
                return;
            }

            Exception inner = exception.GetBaseException();
            string sqlState = inner is DbException { SqlState: { } code } ? $" SqlState {code}" : string.Empty;
            _entries.Enqueue($"{exception.GetType().Name} -> {inner.GetType().Name}{sqlState}: {inner.Message}");
        }

        public void Dispose()
        {
        }
    }

    private sealed class WidgetEndpointsStartupFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            next(app);
            app.UseEndpoints(endpoints =>
            {
                RouteGroupBuilder tenant = endpoints.MapTenantGroup();
                // What the database sees of this request's session (HU-00.05 criterion 5).
                tenant.MapGet("/db-session", async (AppDbContext db, CancellationToken ct) =>
                    Results.Ok((await db.Database.SqlQuery<DbSession>(
                        $"select nullif(current_setting('request.jwt.claim.sub', true), '') as user_id, nullif(current_setting('app.tenant_id', true), '') as tenant_id, pg_backend_pid() as pid")
                        .ToListAsync(ct))[0]));
                tenant.MapGet("/test-items", async (AppDbContext db, CancellationToken ct) =>
                    Results.Ok(await db.Set<TestItem>().OrderBy(i => i.Name).Select(i => new ItemResponse(i.Id, i.TenantId, i.Name, i.DeletedAt, i.DeletedBy)).ToListAsync(ct)));
                tenant.MapGet("/test-items/with-deleted", async (AppDbContext db, CancellationToken ct) =>
                    Results.Ok(await db.Set<TestItem>().IgnoreQueryFilters(["SoftDelete"]).OrderBy(i => i.Name).Select(i => new ItemResponse(i.Id, i.TenantId, i.Name, i.DeletedAt, i.DeletedBy)).ToListAsync(ct)));
                tenant.MapGet("/test-items/{id:guid}", async (Guid id, AppDbContext db, CancellationToken ct) =>
                    await db.Set<TestItem>().Where(i => i.Id == id).Select(i => new ItemResponse(i.Id, i.TenantId, i.Name, i.DeletedAt, i.DeletedBy)).FirstOrDefaultAsync(ct)
                        is { } item ? Results.Ok(item) : NotFound().ToProblem());
                tenant.MapPost("/test-items", async (CreateWidgetRequest request, AppDbContext db, CancellationToken ct) =>
                {
                    var item = new TestItem { Name = request.Name, Secret = "s3cr3t-value" };
                    db.Add(item);
                    await db.SaveChangesAsync(ct);
                    return Results.Created($"test-items/{item.Id}", new ItemResponse(item.Id, item.TenantId, item.Name, item.DeletedAt, item.DeletedBy));
                });
                tenant.MapPut("/test-items/{id:guid}", async (Guid id, CreateWidgetRequest request, AppDbContext db, CancellationToken ct) =>
                {
                    TestItem? item = await db.Set<TestItem>().FirstOrDefaultAsync(i => i.Id == id, ct);
                    if (item is null)
                    {
                        return NotFound().ToProblem();
                    }

                    item.Name = request.Name;
                    await db.SaveChangesAsync(ct);
                    return Results.NoContent();
                });
                tenant.MapDelete("/test-items/{id:guid}", async (Guid id, AppDbContext db, CancellationToken ct) =>
                {
                    TestItem? item = await db.Set<TestItem>().FirstOrDefaultAsync(i => i.Id == id, ct);
                    if (item is null)
                    {
                        return NotFound().ToProblem();
                    }

                    db.Remove(item);
                    await db.SaveChangesAsync(ct);
                    return Results.NoContent();
                });
                tenant.MapGet("/audit-logs", async (AppDbContext db, CancellationToken ct) =>
                    Results.Ok((await db.Set<AuditLog>().OrderBy(a => a.Id).ToListAsync(ct))
                        .Select(a => new AuditEntry(a.Action.ToString(), a.Entity, a.EntityId, a.ActorType.ToString(), a.UserId, a.Changes))));
                tenant.MapGet("/test-widgets", async (AppDbContext db, CancellationToken ct) =>
                    Results.Ok(await db.Set<TestWidget>().OrderBy(w => w.Name).Select(w => new WidgetResponse(w.Id, w.TenantId, w.Name)).ToListAsync(ct)));
                tenant.MapGet("/test-widgets/{id:guid}", async (Guid id, AppDbContext db, CancellationToken ct) =>
                    await db.Set<TestWidget>().Where(w => w.Id == id).Select(w => new WidgetResponse(w.Id, w.TenantId, w.Name)).FirstOrDefaultAsync(ct)
                        is { } widget ? Results.Ok(widget) : NotFound().ToProblem());
                tenant.MapPost("/test-widgets", async (CreateWidgetRequest request, AppDbContext db, CancellationToken ct) =>
                {
                    var widget = new TestWidget { Name = request.Name };
                    db.Add(widget);
                    await db.SaveChangesAsync(ct);
                    return Results.Created($"test-widgets/{widget.Id}", new WidgetResponse(widget.Id, widget.TenantId, widget.Name));
                });
                // Simulates feature code that builds the entity by hand (Update/Remove without loading it): the interceptor must stop it.
                tenant.MapPut("/test-widgets/{id:guid}/forged", async (Guid id, ForgedWidgetRequest request, AppDbContext db, CancellationToken ct) =>
                {
                    db.Update(new TestWidget { Id = id, TenantId = request.TenantId, Name = request.Name });
                    await db.SaveChangesAsync(ct);
                    return Results.NoContent();
                });
                tenant.MapDelete("/test-widgets/{id:guid}/forged", async (Guid id, Guid forgedTenantId, AppDbContext db, CancellationToken ct) =>
                {
                    db.Remove(new TestWidget { Id = id, TenantId = forgedTenantId });
                    await db.SaveChangesAsync(ct);
                    return Results.NoContent();
                });
                tenant.MapPut("/test-widgets/{id:guid}", async (Guid id, CreateWidgetRequest request, AppDbContext db, CancellationToken ct) =>
                {
                    TestWidget? widget = await db.Set<TestWidget>().FirstOrDefaultAsync(w => w.Id == id, ct);
                    if (widget is null)
                    {
                        return NotFound().ToProblem();
                    }

                    widget.Name = request.Name;
                    await db.SaveChangesAsync(ct);
                    return Results.Ok(new WidgetResponse(widget.Id, widget.TenantId, widget.Name));
                });
            });
        };

        private static Error NotFound() => new("RESOURCE_NOT_FOUND", "No encontrado", "El recurso solicitado no existe.", StatusCodes.Status404NotFound);
    }
}
