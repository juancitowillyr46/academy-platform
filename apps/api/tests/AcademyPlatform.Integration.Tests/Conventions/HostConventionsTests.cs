using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace AcademyPlatform.Integration.Tests.Conventions;

public class HostConventionsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public HostConventionsTests(WebApplicationFactory<Program> factory) => _factory = factory;

    [Fact]
    public async Task The_real_host_answers_unknown_routes_with_problem_details()
    {
        using HttpClient client = _factory.CreateClient();

        using HttpResponseMessage response = await client.GetAsync(new Uri("/api/v1/nope", UriKind.Relative));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("RESOURCE_NOT_FOUND", await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }
}
