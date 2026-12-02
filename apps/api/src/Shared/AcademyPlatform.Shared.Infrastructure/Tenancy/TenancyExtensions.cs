using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace AcademyPlatform.Shared.Infrastructure.Tenancy;

public static class TenancyExtensions
{
    public const string TenantRoutePrefix = "/api/v1/tenants/{tenantId}";

    /// <summary>Registra el contexto del tenant (uno por petición).</summary>
    public static IServiceCollection AddTenantContext(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.AddScoped<TenantContext>();
        services.AddScoped<ITenantContext>(sp => sp.GetRequiredService<TenantContext>());
        services.AddScoped<AuditSaveChangesInterceptor>();
        services.AddScoped<TenantSaveChangesInterceptor>();
        services.AddScoped<RlsSessionInterceptor>();
        return services;
    }

    /// <summary>Grupo <c>/api/v1/tenants/{tenantId}</c> de la barrera B3: autenticado, miembro ACTIVE de una academia ACTIVE; si no, 404/403.</summary>
    public static RouteGroupBuilder MapTenantGroup(this IEndpointRouteBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);
        return app.MapGroup(TenantRoutePrefix)
            .RequireAuthorization()
            .AddEndpointFilter<TenantRouteFilter>();
    }
}
