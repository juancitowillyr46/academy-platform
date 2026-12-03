using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace AcademyPlatform.Integration.Tests;

[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class DatabaseHealthTests(DatabaseFixture db)
{
    // [Int] Criterion 3: with the database available, GET /health/db answers 200.
    [Fact]
    public async Task Health_db_returns_200_healthy_when_database_is_available()
    {
        await using var factory = new ApiFactory(db.AppApiConnectionString);
        using var client = factory.CreateClient();

        var response = await client.GetAsync(new Uri("/health/db", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Healthy", body.GetProperty("status").GetString());
    }

    // [Int] Contract: 503 if the database does not respond.
    [Fact]
    public async Task Health_db_returns_503_when_database_does_not_respond()
    {
        await using var factory = new ApiFactory("Host=127.0.0.1;Port=1;Database=postgres;Username=app_api;Password=x;Timeout=2");
        using var client = factory.CreateClient();

        var response = await client.GetAsync(new Uri("/health/db", UriKind.Relative));

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }
}
