using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace AcademyPlatform.Integration.Tests.OpenApi;

/// <summary>La API real en el entorno dado. La cadena es ficticia: estas pruebas no tocan la base. Opcionalmente añade endpoints de prueba.</summary>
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
