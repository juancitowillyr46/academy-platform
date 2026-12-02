using System.Net;
using System.Text.Json;

namespace AcademyPlatform.E2E.Tests;

/// <summary>Requiere Supabase local encendido con el seed aplicado y <c>SUPABASE_ANON_KEY</c> (ver <c>SupabaseAuthE2ETests</c>).</summary>
[Trait("Category", "E2E")]
public sealed class AnonKeyE2ETests
{
    // [E2E] HU-00.05 criterio 2 (B1): con la anon key pública, GET /rest/v1/tenants no devuelve filas.
    [Fact]
    public async Task Anon_key_cannot_read_tenants_through_the_rest_api()
    {
        string baseUrl = Environment.GetEnvironmentVariable("SUPABASE_URL") ?? "http://127.0.0.1:54321";
        string anonKey = Environment.GetEnvironmentVariable("SUPABASE_ANON_KEY")
            ?? throw new InvalidOperationException("Define SUPABASE_ANON_KEY con la anon key del Supabase local.");

        using var supabase = new HttpClient { BaseAddress = new Uri(baseUrl) };
        using var request = new HttpRequestMessage(HttpMethod.Get, "/rest/v1/tenants");
        request.Headers.Add("apikey", anonKey);
        request.Headers.Add("Authorization", $"Bearer {anonKey}");
        using HttpResponseMessage response = await supabase.SendAsync(request);

        if (response.StatusCode == HttpStatusCode.OK)
        {
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            Assert.Equal(0, json.RootElement.GetArrayLength());
        }
        else
        {
            // Sin privilegios sobre public (HU-00.10) PostgREST niega de forma explícita (401/403/404): vale cualquier respuesta que no sea un error del servidor ni devuelva datos.
            Assert.True((int)response.StatusCode < 500, $"La API REST respondió {(int)response.StatusCode}.");
        }
    }
}
