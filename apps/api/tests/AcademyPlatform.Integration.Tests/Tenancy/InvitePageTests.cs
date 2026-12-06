using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace AcademyPlatform.Integration.Tests.Tenancy;

/// <summary>HU-01.13: the web page the invitation link opens, its assets and its public configuration.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class InvitePageTests : IDisposable
{
    private const string FakeSecret = "sb_secret_never-in-the-page";

    private readonly TenantApiFactory _baseFactory;
    private readonly WebApplicationFactory<Program> _factory;

    public InvitePageTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _baseFactory = new TenantApiFactory(db.AppApiConnectionString);
        _factory = _baseFactory.WithWebHostBuilder(b => b
            .UseSetting("SupabaseAuth:SecretKey", FakeSecret)
            .UseSetting("InvitePage:SupabaseUrl", "http://192.168.0.10:54321")
            .UseSetting("InvitePage:PublicKey", "public-key")
            .UseSetting("InvitePage:IosInstallUrl", "https://apps.apple.com/app/id1")
            .UseSetting("InvitePage:AndroidInstallUrl", ""));
    }

    public void Dispose()
    {
        _factory.Dispose();
        _baseFactory.Dispose();
    }

    // Criterion 1: the same page for any token, without the token, with the security headers.
    [Fact]
    public async Task Page_is_the_same_for_any_token_and_has_the_security_headers()
    {
        using HttpClient client = _factory.CreateClient();
        const string token = "AbCdEfGhIjKlMnOpQrStUvWxYz0123456789_-abcde";

        using HttpResponseMessage first = await client.GetAsync(new Uri($"/invite/{token}", UriKind.Relative));
        using HttpResponseMessage second = await client.GetAsync(new Uri("/invite/unknown", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("text/html", first.Content.Headers.ContentType?.MediaType);
        string body = await first.Content.ReadAsStringAsync();
        Assert.Equal(body, await second.Content.ReadAsStringAsync());
        Assert.DoesNotContain(token, body, StringComparison.Ordinal);

        string csp = string.Join(';', first.Headers.GetValues("Content-Security-Policy"));
        foreach (string directive in new[]
        {
            "default-src 'none'", "script-src 'self'", "style-src 'self'", "font-src 'self'",
            "connect-src 'self' http://192.168.0.10:54321", "base-uri 'none'", "form-action 'none'", "frame-ancestors 'none'",
        })
        {
            Assert.Contains(directive, csp, StringComparison.Ordinal);
        }

        Assert.DoesNotContain("unsafe", csp, StringComparison.Ordinal);
        Assert.Equal("no-referrer", Assert.Single(first.Headers.GetValues("Referrer-Policy")));
        Assert.Equal("no-store", first.Headers.CacheControl?.ToString());
        Assert.Equal("nosniff", Assert.Single(first.Headers.GetValues("X-Content-Type-Options")));
    }

    // Criterion 1: the page assets come from a fixed list.
    [Theory]
    [InlineData("app.js", "text/javascript")]
    [InlineData("app.css", "text/css")]
    [InlineData("public-sans-400.ttf", "font/ttf")]
    [InlineData("public-sans-600.ttf", "font/ttf")]
    [InlineData("public-sans-700.ttf", "font/ttf")]
    public async Task Known_asset_is_served_with_its_type(string file, string mediaType)
    {
        using HttpClient client = _factory.CreateClient();

        using HttpResponseMessage response = await client.GetAsync(new Uri($"/invite/assets/{file}", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(mediaType, response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("nosniff", Assert.Single(response.Headers.GetValues("X-Content-Type-Options")));
        Assert.NotEmpty(await response.Content.ReadAsByteArrayAsync());
    }

    [Theory]
    [InlineData("other.js")]
    [InlineData("..%2Fappsettings.json")]
    [InlineData("index.html")]
    public async Task Unknown_asset_is_not_found(string file)
    {
        using HttpClient client = _factory.CreateClient();

        using HttpResponseMessage response = await client.GetAsync(new Uri($"/invite/assets/{file}", UriKind.Relative));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // Criterion 2: only public values; never the secret key.
    [Fact]
    public async Task Config_has_only_public_values()
    {
        using HttpClient client = _factory.CreateClient();

        using HttpResponseMessage response = await client.GetAsync(new Uri("/invite/assets/config.json", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        string text = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain(FakeSecret, text, StringComparison.Ordinal);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(["supabaseUrl", "publicKey", "iosInstallUrl", "androidInstallUrl"], body.EnumerateObject().Select(p => p.Name));
        Assert.Equal("http://192.168.0.10:54321", body.GetProperty("supabaseUrl").GetString());
        Assert.Equal("public-key", body.GetProperty("publicKey").GetString());
        Assert.Equal("https://apps.apple.com/app/id1", body.GetProperty("iosInstallUrl").GetString());
        Assert.Equal(JsonValueKind.Null, body.GetProperty("androidInstallUrl").ValueKind);
        Assert.Equal("no-store", response.Headers.CacheControl?.ToString());
    }
}
