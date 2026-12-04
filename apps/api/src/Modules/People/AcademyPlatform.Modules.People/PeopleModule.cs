using AcademyPlatform.Modules.People.Features.ChangeGuardianLink;
using AcademyPlatform.Modules.People.Features.ChangePlayerStatus;
using AcademyPlatform.Modules.People.Features.CorrectPerson;
using AcademyPlatform.Modules.People.Features.DeleteGuardian;
using AcademyPlatform.Modules.People.Features.DeletePlayer;
using AcademyPlatform.Modules.People.Features.GetPlayer;
using AcademyPlatform.Modules.People.Features.LinkGuardian;
using AcademyPlatform.Modules.People.Features.ListConsents;
using AcademyPlatform.Modules.People.Features.RegisterConsent;
using AcademyPlatform.Modules.People.Features.RegisterPlayer;
using AcademyPlatform.Modules.People.Features.RevokeConsent;
using AcademyPlatform.Modules.People.Features.SearchPlayers;
using AcademyPlatform.Modules.People.Features.UnlinkGuardian;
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
            .AddScoped<RegisterPlayerHandler>()
            .AddScoped<SearchPlayersHandler>()
            .AddScoped<GetPlayerHandler>()
            .AddScoped<LinkGuardianHandler>()
            .AddScoped<ChangeGuardianLinkHandler>()
            .AddScoped<UnlinkGuardianHandler>()
            .AddScoped<CorrectPersonHandler>()
            .AddScoped<ChangePlayerStatusHandler>()
            .AddScoped<DeletePlayerHandler>()
            .AddScoped<DeleteGuardianHandler>()
            .AddScoped<RegisterConsentHandler>()
            .AddScoped<ListConsentsHandler>()
            .AddScoped<RevokeConsentHandler>();

    public static IEndpointRouteBuilder MapPeopleEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder tenant = app.MapTenantGroup();
        RegisterPlayerEndpoint.Map(tenant);
        SearchPlayersEndpoint.Map(tenant);
        GetPlayerEndpoint.Map(tenant);
        LinkGuardianEndpoint.Map(tenant);
        ChangeGuardianLinkEndpoint.Map(tenant);
        UnlinkGuardianEndpoint.Map(tenant);
        CorrectPersonEndpoint.Map(tenant);
        ChangePlayerStatusEndpoint.Map(tenant);
        DeletePlayerEndpoint.Map(tenant);
        DeleteGuardianEndpoint.Map(tenant);
        RegisterConsentEndpoint.Map(tenant);
        ListConsentsEndpoint.Map(tenant);
        RevokeConsentEndpoint.Map(tenant);
        return app;
    }
}
