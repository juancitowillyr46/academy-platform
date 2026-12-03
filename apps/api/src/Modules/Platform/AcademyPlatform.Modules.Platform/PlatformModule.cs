using AcademyPlatform.Modules.Platform.Authorization;
using AcademyPlatform.Modules.Platform.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AcademyPlatform.Modules.Platform;

public static class PlatformModule
{
    public static IServiceCollection AddPlatform(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddModelConfigurations(typeof(PlatformModule).Assembly);
        services.AddScoped<IAuthorizationHandler, PlatformAdminHandler>();
        services.AddAuthorizationBuilder().AddPolicy(PlatformPolicies.PlatformAdmin, policy =>
            policy.RequireAuthenticatedUser().AddRequirements(new PlatformAdminRequirement()));
        return services;
    }

    public static IEndpointRouteBuilder MapPlatformEndpoints(this IEndpointRouteBuilder app) => app;
}
