using AcademyPlatform.Modules.Billing.Contracts;
using AcademyPlatform.Modules.Billing.Features.AssignCharges;
using AcademyPlatform.Modules.Billing.Features.ChangeConcept;
using AcademyPlatform.Modules.Billing.Features.ChangePackage;
using AcademyPlatform.Modules.Billing.Features.CreateConcept;
using AcademyPlatform.Modules.Billing.Features.CreatePackage;
using AcademyPlatform.Modules.Billing.Features.DeleteConcept;
using AcademyPlatform.Modules.Billing.Features.DeletePackage;
using AcademyPlatform.Modules.Billing.Features.EnrollPlayer;
using AcademyPlatform.Modules.Billing.Features.GetAccountStatement;
using AcademyPlatform.Modules.Billing.Features.GetChargesSummary;
using AcademyPlatform.Modules.Billing.Features.GetEnrollment;
using AcademyPlatform.Modules.Billing.Features.GetMonthlySummary;
using AcademyPlatform.Modules.Billing.Features.GetPayment;
using AcademyPlatform.Modules.Billing.Features.GetPaymentsSummary;
using AcademyPlatform.Modules.Billing.Features.GetReceipt;
using AcademyPlatform.Modules.Billing.Features.ListCharges;
using AcademyPlatform.Modules.Billing.Features.ListConcepts;
using AcademyPlatform.Modules.Billing.Features.ListOverdueGuardians;
using AcademyPlatform.Modules.Billing.Features.ListPackages;
using AcademyPlatform.Modules.Billing.Features.ListPayments;
using AcademyPlatform.Modules.Billing.Features.RegisterPayment;
using AcademyPlatform.Modules.Billing.Features.RemoveCharges;
using AcademyPlatform.Modules.Billing.Features.ReversePayment;
using AcademyPlatform.Modules.Billing.Infrastructure;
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
            .AddScoped<DeletePackageHandler>()
            .AddScoped<EnrollPlayerHandler>()
            .AddScoped<AssignChargesHandler>()
            .AddScoped<GetEnrollmentHandler>()
            .AddScoped<RemoveChargesHandler>()
            .AddScoped<RegisterPaymentHandler>()
            .AddScoped<GetPaymentHandler>()
            .AddScoped<GetReceiptHandler>()
            .AddScoped<ReversePaymentHandler>()
            .AddScoped<ListChargesHandler>()
            .AddScoped<GetChargesSummaryHandler>()
            .AddScoped<ListOverdueGuardiansHandler>()
            .AddScoped<ListPaymentsHandler>()
            .AddScoped<GetPaymentsSummaryHandler>()
            .AddScoped<GetMonthlySummaryHandler>()
            .AddScoped<GetAccountStatementHandler>()
            .AddScoped<IPlayerCharges, PlayerCharges>()
            .AddScoped<IEnrollPlayer, RegistrationEnrollment>();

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
        EnrollPlayerEndpoint.Map(tenant);
        AssignChargesEndpoint.Map(tenant);
        GetEnrollmentEndpoint.Map(tenant);
        RemoveChargesEndpoint.Map(tenant);
        RegisterPaymentEndpoint.Map(tenant);
        GetPaymentEndpoint.Map(tenant);
        GetReceiptEndpoint.Map(tenant);
        ReversePaymentEndpoint.Map(tenant);
        ListChargesEndpoint.Map(tenant);
        GetChargesSummaryEndpoint.Map(tenant);
        ListOverdueGuardiansEndpoint.Map(tenant);
        ListPaymentsEndpoint.Map(tenant);
        GetPaymentsSummaryEndpoint.Map(tenant);
        GetMonthlySummaryEndpoint.Map(tenant);
        GetAccountStatementEndpoint.Map(tenant);
        return app;
    }
}
