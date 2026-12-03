using AcademyPlatform.Modules.Tenancy.Features.AcceptInvitation;
using AcademyPlatform.Modules.Tenancy.Features.CreateTenant;
using AcademyPlatform.Modules.Tenancy.Features.InviteMember;
using AcademyPlatform.Modules.Tenancy.Features.ListInvitations;
using AcademyPlatform.Modules.Tenancy.Features.ListMyTenants;
using AcademyPlatform.Modules.Tenancy.Features.SendOwnerInvitation;
using AcademyPlatform.Shared.Infrastructure.Configuration;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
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
            .AddValidatedOptions<InvitationOptions>(InvitationOptions.SectionName)
            .AddValidatorsFromAssembly(typeof(TenancyModule).Assembly)
            .AddScoped<CreateTenantHandler>()
            .AddScoped<ListMyTenantsHandler>()
            .AddScoped<InviteMemberHandler>()
            .AddScoped<ListInvitationsHandler>()
            .AddScoped<SendOwnerInvitationHandler>()
            .AddScoped<AcceptInvitationHandler>();

    public static IEndpointRouteBuilder MapTenancyEndpoints(this IEndpointRouteBuilder app)
    {
        CreateTenantEndpoint.Map(app);
        SendOwnerInvitationEndpoint.Map(app);
        ListMyTenantsEndpoint.Map(app);
        AcceptInvitationEndpoint.Map(app);

        RouteGroupBuilder tenant = app.MapTenantGroup();
        InviteMemberEndpoint.Map(tenant);
        ListInvitationsEndpoint.Map(tenant);
        return app;
    }
}
