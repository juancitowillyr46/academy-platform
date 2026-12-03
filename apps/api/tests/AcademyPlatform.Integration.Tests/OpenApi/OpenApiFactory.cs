using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace AcademyPlatform.Integration.Tests.OpenApi;

/// <summary>The real API in the given environment. The connection string is fake: these tests do not touch the database. Optionally adds test endpoints.</summary>
internal sealed class OpenApiFactory(string environment, bool withProbeEndpoints = false) : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.UseEnvironment(environment);
        builder.UseSetting("ConnectionStrings:Default", "Host=127.0.0.1;Port=1;Database=unused;Username=unused;Password=unused");
        if (withProbeEndpoints)
        {
            builder.ConfigureServices(services => services.AddSingleton<IStartupFilter, ProbeEndpointsFilter>());
        }
    }

    private sealed class ProbeEndpointsFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            next(app);
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapGet("/api/v1/tenants/{tenantId}/probe", (Guid tenantId) => Results.Ok(tenantId)).RequireAuthorization();
                endpoints.MapGet("/api/v1/public/probe", () => Results.Ok());
            });
        };
    }
}
