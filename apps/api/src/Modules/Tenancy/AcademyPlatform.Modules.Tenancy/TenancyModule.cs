using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Modules.Tenancy.Features.AcceptInvitation;
using AcademyPlatform.Modules.Tenancy.Features.ChangeMemberStatus;
using AcademyPlatform.Modules.Tenancy.Features.CreateTenant;
using AcademyPlatform.Modules.Tenancy.Features.GetLegalProfile;
using AcademyPlatform.Modules.Tenancy.Features.GetReceiptIssuer;
using AcademyPlatform.Modules.Tenancy.Features.GetTenant;
using AcademyPlatform.Modules.Tenancy.Features.InviteMember;
using AcademyPlatform.Modules.Tenancy.Features.InvitePage;
using AcademyPlatform.Modules.Tenancy.Features.JoinWithInvitation;
using AcademyPlatform.Modules.Tenancy.Features.ListInvitations;
using AcademyPlatform.Modules.Tenancy.Features.ListMembers;
using AcademyPlatform.Modules.Tenancy.Features.ListMyTenants;
using AcademyPlatform.Modules.Tenancy.Features.PreviewInvitation;
using AcademyPlatform.Modules.Tenancy.Features.RenameTenant;
using AcademyPlatform.Modules.Tenancy.Features.RevokeInvitation;
using AcademyPlatform.Modules.Tenancy.Features.SaveLegalProfile;
using AcademyPlatform.Modules.Tenancy.Features.SendOwnerInvitation;
using AcademyPlatform.Modules.Tenancy.Infrastructure;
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
            .AddValidatedOptions<InvitePageOptions>(InvitePageOptions.SectionName)
            .AddValidatorsFromAssembly(typeof(TenancyModule).Assembly)
            .AddScoped<IAcademyClock, AcademyClock>()
            .AddScoped<IOwnProfile, OwnProfile>()
            .AddScoped<IReceiptIssuers, ReceiptIssuers>()
            .AddScoped<CreateTenantHandler>()
            .AddScoped<ListMyTenantsHandler>()
            .AddScoped<InviteMemberHandler>()
            .AddScoped<ListInvitationsHandler>()
            .AddScoped<SendOwnerInvitationHandler>()
            .AddScoped<AcceptInvitationHandler>()
            .AddScoped<PreviewInvitationHandler>()
            .AddScoped<JoinWithInvitationHandler>()
            .AddScoped<ListMembersHandler>()
            .AddScoped<ChangeMemberStatusHandler>()
            .AddScoped<GetLegalProfileHandler>()
            .AddScoped<SaveLegalProfileHandler>()
            .AddScoped<GetReceiptIssuerHandler>()
            .AddScoped<GetTenantHandler>()
            .AddScoped<RenameTenantHandler>()
            .AddScoped<RevokeInvitationHandler>();

    public static IEndpointRouteBuilder MapTenancyEndpoints(this IEndpointRouteBuilder app)
    {
        CreateTenantEndpoint.Map(app);
        SendOwnerInvitationEndpoint.Map(app);
        ListMyTenantsEndpoint.Map(app);
        AcceptInvitationEndpoint.Map(app);
        PreviewInvitationEndpoint.Map(app);
        JoinWithInvitationEndpoint.Map(app);
        InvitePageEndpoint.Map(app);

        RouteGroupBuilder tenant = app.MapTenantGroup();
        InviteMemberEndpoint.Map(tenant);
        ListInvitationsEndpoint.Map(tenant);
        ListMembersEndpoint.Map(tenant);
        ChangeMemberStatusEndpoint.Map(tenant);
        GetLegalProfileEndpoint.Map(tenant);
        SaveLegalProfileEndpoint.Map(tenant);
        GetReceiptIssuerEndpoint.Map(tenant);
        GetTenantEndpoint.Map(tenant);
        RenameTenantEndpoint.Map(tenant);
        RevokeInvitationEndpoint.Map(tenant);
        return app;
    }
}
