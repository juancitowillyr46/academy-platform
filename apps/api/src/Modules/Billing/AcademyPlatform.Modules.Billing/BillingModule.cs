using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AcademyPlatform.Modules.Billing;

public static class BillingModule
{
    public static IServiceCollection AddBilling(this IServiceCollection services, IConfiguration configuration) => services;

    public static IEndpointRouteBuilder MapBillingEndpoints(this IEndpointRouteBuilder app) => app;
}
