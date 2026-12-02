using AcademyPlatform.Api.Configuration;
using AcademyPlatform.Modules.Audit;
using AcademyPlatform.Modules.Billing;
using AcademyPlatform.Modules.Groups;
using AcademyPlatform.Modules.Invoicing;
using AcademyPlatform.Modules.Notifications;
using AcademyPlatform.Modules.People;
using AcademyPlatform.Modules.Platform;
using AcademyPlatform.Modules.Tenancy;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddDatabase();

builder.Services
    .AddTenancy(builder.Configuration)
    .AddPlatform(builder.Configuration)
    .AddPeople(builder.Configuration)
    .AddGroups(builder.Configuration)
    .AddBilling(builder.Configuration)
    .AddInvoicing(builder.Configuration)
    .AddNotifications(builder.Configuration)
    .AddAudit(builder.Configuration);

WebApplication app = builder.Build();

app.MapDatabaseHealth();

app.MapTenancyEndpoints()
    .MapPlatformEndpoints()
    .MapPeopleEndpoints()
    .MapGroupsEndpoints()
    .MapBillingEndpoints()
    .MapInvoicingEndpoints()
    .MapNotificationsEndpoints()
    .MapAuditEndpoints();

await app.RunAsync();

/// <summary>Punto de entrada visible para WebApplicationFactory en las pruebas de integración.</summary>
public partial class Program;
