using AcademyPlatform.Api.Configuration;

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

    // La API no arranca con la opción prohibida (no llega a conectarse: falla al iniciar el host).
    [Fact]
    public void Api_refuses_to_start_with_no_reset_on_close()
    {
        using var factory = new ApiFactory("Host=127.0.0.1;Username=app_api;Password=x;No Reset On Close=true");
        Assert.Throws<InvalidOperationException>(() => factory.CreateClient());
    }
}
