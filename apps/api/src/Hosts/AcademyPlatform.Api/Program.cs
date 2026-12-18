using AcademyPlatform.Api.Configuration;
using AcademyPlatform.Modules.Audit;
using AcademyPlatform.Modules.Billing;
using AcademyPlatform.Modules.Groups;
using AcademyPlatform.Modules.Invoicing;
using AcademyPlatform.Modules.Notifications;
using AcademyPlatform.Modules.People;
using AcademyPlatform.Modules.Platform;
using AcademyPlatform.Modules.Tenancy;
using AcademyPlatform.Providers.Email;
using AcademyPlatform.Providers.Pdf;
using AcademyPlatform.Providers.Supabase;
using AcademyPlatform.Shared.Infrastructure.Http;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddDatabase();
builder.Services.AddSupabaseAuthentication();
builder.Services.AddEmail();
builder.Services.AddPdf();
builder.Services.AddApiDocumentation();

builder.Services
    .AddApiConventions()
    .AddTenancy(builder.Configuration)
    .AddPlatform(builder.Configuration)
    .AddPeople(builder.Configuration)
    .AddGroups(builder.Configuration)
    .AddBilling(builder.Configuration)
    .AddInvoicing(builder.Configuration)
    .AddNotifications(builder.Configuration)
    .AddAudit(builder.Configuration);

WebApplication app = builder.Build();

app.UseApiConventions();
app.UseApiAuthentication();
app.MapDatabaseHealth();
app.MapDevEndpoints();
app.MapApiDocumentation();

app.MapTenancyEndpoints()
    .MapPlatformEndpoints()
    .MapPeopleEndpoints()
    .MapGroupsEndpoints()
    .MapBillingEndpoints()
    .MapInvoicingEndpoints()
    .MapNotificationsEndpoints()
    .MapAuditEndpoints();

await app.RunAsync();
