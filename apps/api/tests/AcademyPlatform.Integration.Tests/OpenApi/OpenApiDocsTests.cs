using System.Net;
using System.Text.Json;

namespace AcademyPlatform.Integration.Tests.OpenApi;

[Trait("Category", "Integration")]
public sealed class OpenApiDocsTests
{
    // [Int] Criterio 1: en Production, /scalar y /openapi/v1.json responden 404.
    [Theory]
    [InlineData("/scalar")]
    [InlineData("/openapi/v1.json")]
    public async Task Documentation_is_not_exposed_in_production(string path)
    {
        await using var factory = new OpenApiFactory("Production");
        using var client = factory.CreateClient();

        var response = await client.GetAsync(new Uri(path, UriKind.Relative));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // [Int] Criterio 2: Bearer declarado, aplicado solo a lo protegido, tenantId en rutas de academia, errores como Problem Details.
    [Fact]
    public async Task Document_declares_bearer_applies_it_to_protected_endpoints_and_documents_problem_details()
    {
        await using var factory = new OpenApiFactory("Development", withProbeEndpoints: true);
        using var client = factory.CreateClient();

        using var doc = JsonDocument.Parse(await client.GetStringAsync(new Uri("/openapi/v1.json", UriKind.Relative)));
        JsonElement root = doc.RootElement;

        JsonElement scheme = root.GetProperty("components").GetProperty("securitySchemes").GetProperty("Bearer");
        Assert.Equal("http", scheme.GetProperty("type").GetString());
        Assert.Equal("bearer", scheme.GetProperty("scheme").GetString());

        JsonElement tenantGet = root.GetProperty("paths").GetProperty("/api/v1/tenants/{tenantId}/probe").GetProperty("get");
        Assert.Contains(tenantGet.GetProperty("parameters").EnumerateArray(), p => p.GetProperty("name").GetString() == "tenantId" && p.GetProperty("in").GetString() == "path");
        Assert.True(tenantGet.TryGetProperty("security", out JsonElement security));
        Assert.Contains(security.EnumerateArray(), r => r.TryGetProperty("Bearer", out _));
        Assert.True(tenantGet.GetProperty("responses").GetProperty("401").GetProperty("content").TryGetProperty("application/problem+json", out _));
        Assert.True(tenantGet.GetProperty("responses").GetProperty("404").GetProperty("content").TryGetProperty("application/problem+json", out _));

        JsonElement publicGet = root.GetProperty("paths").GetProperty("/api/v1/public/probe").GetProperty("get");
        Assert.False(publicGet.TryGetProperty("security", out _));
        Assert.True(publicGet.GetProperty("responses").GetProperty("500").GetProperty("content").TryGetProperty("application/problem+json", out _));
    }

    // [Int] Criterio 2 (HU-00.07) con HU-00.03: /dev/me aparece protegido con Bearer y su 401 es Problem Details.
    [Fact]
    public async Task Dev_me_is_documented_as_protected_with_bearer_and_401_problem_details()
    {
        await using var factory = new OpenApiFactory("Development");
        using var client = factory.CreateClient();

        using var doc = JsonDocument.Parse(await client.GetStringAsync(new Uri("/openapi/v1.json", UriKind.Relative)));
        JsonElement me = doc.RootElement.GetProperty("paths").GetProperty("/dev/me").GetProperty("get");

        Assert.Contains(me.GetProperty("security").EnumerateArray(), r => r.TryGetProperty("Bearer", out _));
        Assert.True(me.GetProperty("responses").GetProperty("401").GetProperty("content").TryGetProperty("application/problem+json", out _));
    }
}
