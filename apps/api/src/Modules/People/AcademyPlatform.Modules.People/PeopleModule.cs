using AcademyPlatform.Modules.People.Contracts;
using AcademyPlatform.Modules.People.Features.ChangeGuardianLink;
using AcademyPlatform.Modules.People.Features.CheckGuardianPhone;
using AcademyPlatform.Modules.People.Features.CheckPlayerDocument;
using AcademyPlatform.Modules.People.Features.CorrectPerson;
using AcademyPlatform.Modules.People.Features.DeleteGuardian;
using AcademyPlatform.Modules.People.Features.DeletePlayer;
using AcademyPlatform.Modules.People.Features.FindPersonByDocument;
using AcademyPlatform.Modules.People.Features.GetGuardian;
using AcademyPlatform.Modules.People.Features.GetPlayer;
using AcademyPlatform.Modules.People.Features.GetPlayersSummary;
using AcademyPlatform.Modules.People.Features.LinkGuardian;
using AcademyPlatform.Modules.People.Features.ListConsents;
using AcademyPlatform.Modules.People.Features.RegisterConsent;
using AcademyPlatform.Modules.People.Features.RegisterPlayer;
using AcademyPlatform.Modules.People.Features.RevokeConsent;
using AcademyPlatform.Modules.People.Features.SearchGuardians;
using AcademyPlatform.Modules.People.Features.SearchPlayers;
using AcademyPlatform.Modules.People.Features.UnlinkGuardian;
using AcademyPlatform.Modules.People.Features.UpdatePlayer;
using AcademyPlatform.Modules.People.Infrastructure;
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
            .AddScoped<GetPlayersSummaryHandler>()
            .AddScoped<GetPlayerHandler>()
            .AddScoped<SearchGuardiansHandler>()
            .AddScoped<FindPersonByDocumentHandler>()
            .AddScoped<CheckGuardianPhoneHandler>()
            .AddScoped<CheckPlayerDocumentHandler>()
            .AddScoped<GetGuardianHandler>()
            .AddScoped<LinkGuardianHandler>()
            .AddScoped<ChangeGuardianLinkHandler>()
            .AddScoped<UnlinkGuardianHandler>()
            .AddScoped<CorrectPersonHandler>()
            .AddScoped<UpdatePlayerHandler>()
            .AddScoped<DeletePlayerHandler>()
            .AddScoped<DeleteGuardianHandler>()
            .AddScoped<RegisterConsentHandler>()
            .AddScoped<ListConsentsHandler>()
            .AddScoped<RevokeConsentHandler>()
            .AddScoped<IPlayerDirectory, PlayerDirectory>();

    public static IEndpointRouteBuilder MapPeopleEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder tenant = app.MapTenantGroup();
        RegisterPlayerEndpoint.Map(tenant);
        SearchPlayersEndpoint.Map(tenant);
        GetPlayersSummaryEndpoint.Map(tenant);
        GetPlayerEndpoint.Map(tenant);
        SearchGuardiansEndpoint.Map(tenant);
        FindPersonByDocumentEndpoint.Map(tenant);
        CheckGuardianPhoneEndpoint.Map(tenant);
        CheckPlayerDocumentEndpoint.Map(tenant);
        GetGuardianEndpoint.Map(tenant);
        LinkGuardianEndpoint.Map(tenant);
        ChangeGuardianLinkEndpoint.Map(tenant);
        UnlinkGuardianEndpoint.Map(tenant);
        CorrectPersonEndpoint.Map(tenant);
        UpdatePlayerEndpoint.Map(tenant);
        DeletePlayerEndpoint.Map(tenant);
        DeleteGuardianEndpoint.Map(tenant);
        RegisterConsentEndpoint.Map(tenant);
        ListConsentsEndpoint.Map(tenant);
        RevokeConsentEndpoint.Map(tenant);
        return app;
    }
}
