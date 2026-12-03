using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace AcademyPlatform.E2E.Tests;

/// <summary>
/// Requiere Supabase local encendido (<c>corepack pnpm db:start</c>) con el seed aplicado. Variables de entorno:
/// <c>SUPABASE_URL</c> (por defecto <c>http://127.0.0.1:54321</c>) y <c>SUPABASE_ANON_KEY</c> (la <i>anon key</i> que muestra <c>corepack pnpm db:status</c>).
/// </summary>
[Trait("Category", "E2E")]
public sealed class SupabaseAuthE2ETests
{
    // [E2E] Criterio 2: con un token real de Supabase Auth local, GET /dev/me devuelve sub, role, aud, iss, exp.
    [Fact]
    public async Task Dev_me_returns_claims_of_a_real_supabase_token()
    {
        string baseUrl = Environment.GetEnvironmentVariable("SUPABASE_URL") ?? "http://127.0.0.1:54321";
        string anonKey = Environment.GetEnvironmentVariable("SUPABASE_ANON_KEY")
            ?? throw new InvalidOperationException("Define SUPABASE_ANON_KEY con la anon key del Supabase local.");

        using var supabase = new HttpClient { BaseAddress = new Uri(baseUrl) };
        using var login = new HttpRequestMessage(HttpMethod.Post, "/auth/v1/token?grant_type=password")
        {
            Content = JsonContent.Create(new { email = "ana.owner@test.com", password = "Test1234!" }),
        };
        login.Headers.Add("apikey", anonKey);
        using var loginResponse = await supabase.SendAsync(login);
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
        string accessToken = (await loginResponse.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("access_token").GetString()!;

        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("ConnectionStrings:Default", "Host=127.0.0.1;Port=1;Database=unused;Username=unused;Password=unused"));
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var response = await client.GetAsync(new Uri("/dev/me", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("10000000-0000-0000-0000-000000000001", body.GetProperty("sub").GetString());
        Assert.Equal("authenticated", body.GetProperty("role").GetString());
        Assert.Equal("authenticated", body.GetProperty("aud").GetString());
        Assert.False(string.IsNullOrEmpty(body.GetProperty("iss").GetString()));
        Assert.True(body.GetProperty("exp").GetInt64() > DateTimeOffset.UtcNow.ToUnixTimeSeconds());
    }
}
