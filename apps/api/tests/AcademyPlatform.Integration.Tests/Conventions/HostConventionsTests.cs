using System.Net;

namespace AcademyPlatform.Integration.Tests.Conventions;

public class HostConventionsTests
{
    [Fact]
    public async Task The_real_host_answers_unknown_routes_with_problem_details()
    {
        await using var factory = new ApiFactory("Host=127.0.0.1;Port=1;Database=unused;Username=unused;Password=unused");
        using HttpClient client = factory.CreateClient();

        using HttpResponseMessage response = await client.GetAsync(new Uri("/api/v1/nope", UriKind.Relative));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("RESOURCE_NOT_FOUND", await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }
}
