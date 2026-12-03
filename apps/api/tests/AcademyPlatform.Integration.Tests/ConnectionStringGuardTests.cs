using AcademyPlatform.Api.Configuration;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AcademyPlatform.Integration.Tests;

[Trait("Category", "Integration")]
public sealed class ConnectionStringGuardTests
{
    // [Unit] HU-00.05: la API se niega a usar 'No Reset On Close=true' (cualquier variante que Npgsql acepte).
    [Theory]
    [InlineData("Host=h;Username=app_api;No Reset On Close=true")]
    [InlineData("Host=h;Username=app_api;NoResetOnClose=True")]
    [InlineData("Host=h;Username=app_api;no reset on close = TRUE")]
    public void Rejects_no_reset_on_close(string connectionString) =>
        Assert.Throws<InvalidOperationException>(() => DatabaseConfiguration.EnsureConnectionResetsOnClose(connectionString));

    [Theory]
    [InlineData("Host=h;Username=app_api")]
    [InlineData("Host=h;Username=app_api;No Reset On Close=false")]
    public void Accepts_default_or_explicit_false(string connectionString) =>
        DatabaseConfiguration.EnsureConnectionResetsOnClose(connectionString);

    // [Unit] HU-00.06, criterio 5: sin cadena de conexión la API no arranca e indica cuál falta.
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Startup_fails_naming_the_missing_connection_string(string? connectionString)
    {
        InvalidOperationException error = Assert.IsType<InvalidOperationException>(await StartValidatorAsync(connectionString));

        Assert.Contains("ConnectionStrings:Default", error.Message, StringComparison.Ordinal);
    }

    // El arranque real ejecuta los IHostedService registrados por AddDatabase: uno de ellos rechaza la opción.
    [Theory]
    [InlineData("Host=h;Username=app_api;No Reset On Close=true", true)]
    [InlineData("Host=h;Username=app_api", false)]
    public async Task Startup_services_validate_the_connection_string(string connectionString, bool rejected)
    {
        Exception? error = await StartValidatorAsync(connectionString);

        Assert.Equal(rejected, error is InvalidOperationException);
        Assert.Equal(rejected, error is not null);
    }

    // La API completa no arranca. El tipo de excepción no es estable: WebApplicationFactory puede desechar el host antes de propagarla.
    [Fact]
    public void Api_refuses_to_start_with_no_reset_on_close()
    {
        using var factory = new ApiFactory("Host=127.0.0.1;Username=app_api;Password=x;No Reset On Close=true");
        Assert.ThrowsAny<Exception>(() => factory.CreateClient());
    }

    [Fact]
    public void Api_refuses_to_start_without_connection_string()
    {
        using var factory = new ApiFactory("");
        Assert.ThrowsAny<Exception>(() => factory.CreateClient());
    }

    private static async Task<Exception?> StartValidatorAsync(string? connectionString)
    {
        var builder = WebApplication.CreateBuilder();
        builder.Configuration["ConnectionStrings:Default"] = connectionString;
        builder.Services.AddDatabase();
        await using ServiceProvider services = builder.Services.BuildServiceProvider();
        IHostedService validator = Assert.Single(
            services.GetServices<IHostedService>(), service => service.GetType().Name == "ConnectionStringValidator");

        return await Record.ExceptionAsync(() => validator.StartAsync(CancellationToken.None));
    }
}
