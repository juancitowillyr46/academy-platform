using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AcademyPlatform.Modules.People;

public static class PeopleModule
{
    public static IServiceCollection AddPeople(this IServiceCollection services, IConfiguration configuration) => services;

    public static IEndpointRouteBuilder MapPeopleEndpoints(this IEndpointRouteBuilder app) => app;
}
