using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.TestHost;

namespace AcademyPlatform.Integration.Tests.Conventions;

public class ProblemDetailsTests
{
    private static readonly string[] Forbidden = ["SELECT", "secret_table", "StackTrace", "   at ", "Internal.Service"];

    [Fact]
    public async Task Invalid_data_gives_400_validation_error_with_errors_per_field()
    {
        await using var app = await ConventionsTestApp.StartAsync();
        using HttpClient client = app.GetTestClient();

        using HttpResponseMessage response = await client.PostAsJsonAsync(new Uri("/samples", UriKind.Relative), new { name = "", quantity = 0 });

        JsonElement problem = await AssertProblemAsync(response, HttpStatusCode.BadRequest, "VALIDATION_ERROR");
        JsonElement errors = problem.GetProperty("errors");
        Assert.True(errors.TryGetProperty("name", out _));
        Assert.True(errors.TryGetProperty("quantity", out _));
    }

    [Fact]
    public async Task Malformed_json_gives_400_validation_error()
    {
        await using var app = await ConventionsTestApp.StartAsync();
        using HttpClient client = app.GetTestClient();
        using var content = new StringContent("{ not json", System.Text.Encoding.UTF8, "application/json");

        using HttpResponseMessage response = await client.PostAsync(new Uri("/samples", UriKind.Relative), content);

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "VALIDATION_ERROR");
    }

    [Fact]
    public async Task Unknown_route_gives_404_problem()
    {
        await using var app = await ConventionsTestApp.StartAsync();
        using HttpClient client = app.GetTestClient();

        using HttpResponseMessage response = await client.GetAsync(new Uri("/nope", UriKind.Relative));

        await AssertProblemAsync(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
    }

    [Fact]
    public async Task Method_not_allowed_gives_405_problem()
    {
        await using var app = await ConventionsTestApp.StartAsync();
        using HttpClient client = app.GetTestClient();

        using HttpResponseMessage response = await client.PostAsync(new Uri("/json", UriKind.Relative), content: null);

        await AssertProblemAsync(response, HttpStatusCode.MethodNotAllowed, "METHOD_NOT_ALLOWED");
    }

    [Fact]
    public async Task Exception_gives_500_without_stack_trace_or_sql()
    {
        await using var app = await ConventionsTestApp.StartAsync();
        using HttpClient client = app.GetTestClient();

        using HttpResponseMessage response = await client.GetAsync(new Uri("/boom", UriKind.Relative));

        await AssertProblemAsync(response, HttpStatusCode.InternalServerError, "INTERNAL_ERROR");
    }

    [Fact]
    public async Task Business_error_is_translated_by_ToProblem()
    {
        await using var app = await ConventionsTestApp.StartAsync();
        using HttpClient client = app.GetTestClient();

        using HttpResponseMessage response = await client.GetAsync(new Uri("/business-error", UriKind.Relative));

        JsonElement problem = await AssertProblemAsync(response, HttpStatusCode.Conflict, "VENUE_NAME_TAKEN");
        Assert.Equal("Ya existe un lugar con ese nombre.", problem.GetProperty("detail").GetString());
    }

    private static async Task<JsonElement> AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        string body = await response.Content.ReadAsStringAsync();
        foreach (string marker in Forbidden)
        {
            Assert.DoesNotContain(marker, body, StringComparison.Ordinal);
        }

        JsonElement problem = JsonDocument.Parse(body).RootElement;
        Assert.Equal(code, problem.GetProperty("code").GetString());
        Assert.Equal((int)status, problem.GetProperty("status").GetInt32());
        Assert.False(string.IsNullOrWhiteSpace(problem.GetProperty("traceId").GetString()));
        return problem;
    }
}
