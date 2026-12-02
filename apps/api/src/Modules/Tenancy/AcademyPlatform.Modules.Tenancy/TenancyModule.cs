using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AcademyPlatform.Modules.Tenancy;

public static class TenancyModule
{
    public static IServiceCollection AddTenancy(this IServiceCollection services, IConfiguration configuration) =>
        services.AddModelConfigurations(typeof(TenancyModule).Assembly);

    public static IEndpointRouteBuilder MapTenancyEndpoints(this IEndpointRouteBuilder app) => app;
}
