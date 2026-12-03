using AcademyPlatform.Modules.Tenancy.Features.CreateTenant;
using AcademyPlatform.Shared.Infrastructure.Configuration;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using FluentValidation;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AcademyPlatform.Modules.Tenancy;

public static class TenancyModule
{
    public static IServiceCollection AddTenancy(this IServiceCollection services, IConfiguration configuration) =>
        services.AddModelConfigurations(typeof(TenancyModule).Assembly)
            .AddValidatedOptions<SlugOptions>(SlugOptions.SectionName)
            .AddValidatorsFromAssembly(typeof(TenancyModule).Assembly)
            .AddScoped<CreateTenantHandler>();

    public static IEndpointRouteBuilder MapTenancyEndpoints(this IEndpointRouteBuilder app)
    {
        CreateTenantEndpoint.Map(app);
        return app;
    }
}
