using AcademyPlatform.Modules.Billing.Features.ChangeConcept;
using AcademyPlatform.Modules.Billing.Features.ChangePackage;
using AcademyPlatform.Modules.Billing.Features.CreateConcept;
using AcademyPlatform.Modules.Billing.Features.CreatePackage;
using AcademyPlatform.Modules.Billing.Features.DeleteConcept;
using AcademyPlatform.Modules.Billing.Features.DeletePackage;
using AcademyPlatform.Modules.Billing.Features.ListConcepts;
using AcademyPlatform.Modules.Billing.Features.ListPackages;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using FluentValidation;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AcademyPlatform.Modules.Billing;

public static class BillingModule
{
    public static IServiceCollection AddBilling(this IServiceCollection services, IConfiguration configuration) =>
        services.AddModelConfigurations(typeof(BillingModule).Assembly)
            .AddValidatorsFromAssembly(typeof(BillingModule).Assembly)
            .AddScoped<ListConceptsHandler>()
            .AddScoped<CreateConceptHandler>()
            .AddScoped<ChangeConceptHandler>()
            .AddScoped<DeleteConceptHandler>()
            .AddScoped<ListPackagesHandler>()
            .AddScoped<CreatePackageHandler>()
            .AddScoped<ChangePackageHandler>()
            .AddScoped<DeletePackageHandler>();

    public static IEndpointRouteBuilder MapBillingEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder tenant = app.MapTenantGroup();
        ListConceptsEndpoint.Map(tenant);
        CreateConceptEndpoint.Map(tenant);
        ChangeConceptEndpoint.Map(tenant);
        DeleteConceptEndpoint.Map(tenant);
        ListPackagesEndpoint.Map(tenant);
        CreatePackageEndpoint.Map(tenant);
        ChangePackageEndpoint.Map(tenant);
        DeletePackageEndpoint.Map(tenant);
        return app;
    }
}
