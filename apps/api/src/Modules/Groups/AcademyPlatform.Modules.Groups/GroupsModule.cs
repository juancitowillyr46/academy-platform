using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AcademyPlatform.Modules.Groups;

public static class GroupsModule
{
    public static IServiceCollection AddGroups(this IServiceCollection services, IConfiguration configuration) => services;

    public static IEndpointRouteBuilder MapGroupsEndpoints(this IEndpointRouteBuilder app) => app;
}
