using AcademyPlatform.Modules.People.Features.RegisterPlayer;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using FluentValidation;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AcademyPlatform.Modules.People;

public static class PeopleModule
{
    public static IServiceCollection AddPeople(this IServiceCollection services, IConfiguration configuration) =>
        services.AddModelConfigurations(typeof(PeopleModule).Assembly)
            .AddValidatorsFromAssembly(typeof(PeopleModule).Assembly)
            .AddScoped<RegisterPlayerHandler>();

    public static IEndpointRouteBuilder MapPeopleEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder tenant = app.MapTenantGroup();
        RegisterPlayerEndpoint.Map(tenant);
        return app;
    }
}
