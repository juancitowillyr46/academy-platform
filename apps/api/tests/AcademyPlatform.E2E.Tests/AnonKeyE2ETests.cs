using System.Net;
using System.Text.Json;

namespace AcademyPlatform.E2E.Tests;

/// <summary>Requires local Supabase running with the seed applied and <c>SUPABASE_ANON_KEY</c> (see <c>SupabaseAuthE2ETests</c>).</summary>
[Trait("Category", "E2E")]
public sealed class AnonKeyE2ETests
{
    // [E2E] HU-00.05 criterion 2 (B1): with the public anon key, GET /rest/v1/tenants returns no rows.
    [Fact]
    public async Task Anon_key_cannot_read_tenants_through_the_rest_api()
    {
        string baseUrl = Environment.GetEnvironmentVariable("SUPABASE_URL") ?? "http://127.0.0.1:54321";
        string anonKey = Environment.GetEnvironmentVariable("SUPABASE_ANON_KEY")
            ?? throw new InvalidOperationException("Set SUPABASE_ANON_KEY to the anon key of local Supabase.");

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
            // Without privileges on public (HU-00.10), PostgREST denies explicitly.
            Assert.True(response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden, $"The REST API answered {(int)response.StatusCode}.");
        }
    }
}
