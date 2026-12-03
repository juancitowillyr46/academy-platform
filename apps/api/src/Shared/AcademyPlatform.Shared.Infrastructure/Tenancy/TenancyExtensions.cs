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

    /// <summary>Registers the tenant context (one per request).</summary>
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

    /// <summary>Group <c>/api/v1/tenants/{tenantId}</c> of barrier B3: authenticated, ACTIVE member of an ACTIVE academy; otherwise 404/403.</summary>
    public static RouteGroupBuilder MapTenantGroup(this IEndpointRouteBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);
        return app.MapGroup(TenantRoutePrefix)
            .RequireAuthorization()
            .AddEndpointFilter<TenantRouteFilter>();
    }
}
