using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AcademyPlatform.Modules.Invoicing;

public static class InvoicingModule
{
    public static IServiceCollection AddInvoicing(this IServiceCollection services, IConfiguration configuration) => services;

    public static IEndpointRouteBuilder MapInvoicingEndpoints(this IEndpointRouteBuilder app) => app;
}
