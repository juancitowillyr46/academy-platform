using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace AcademyPlatform.E2E.Tests;

/// <summary>
/// HU-01.12 with real Supabase Auth. Requires local Supabase running with the seed, <c>SUPABASE_ANON_KEY</c>,
/// and the API's User Secrets (Development): the <c>app_api</c> connection string and <c>SupabaseAuth:SecretKey</c>.
/// </summary>
[Trait("Category", "E2E")]
public sealed partial class JoinWithInvitationE2ETests
{
    private const string LosPumas = "20000000-0000-0000-0000-000000000001";
    private const string Password = "Clave2026";

    private static readonly string BaseUrl = Environment.GetEnvironmentVariable("SUPABASE_URL") ?? "http://127.0.0.1:54321";

    private static string AnonKey => Environment.GetEnvironmentVariable("SUPABASE_ANON_KEY")
        ?? throw new InvalidOperationException("Set SUPABASE_ANON_KEY to the anon key of local Supabase.");

    [GeneratedRegex(@"/invite/([^\s""<]+)")]
    private static partial Regex InviteLink();

    // [E2E] HU-01.12 criterion 7: public sign-up with the anon key is closed.
    [Fact]
    public async Task Public_sign_up_is_closed()
    {
        using var supabase = Supabase();
        using HttpResponseMessage response = await supabase.PostAsJsonAsync("/auth/v1/signup", new { email = $"{Guid.NewGuid():N}@e2e.test", password = Password });

        Assert.False(response.IsSuccessStatusCode);
        Assert.Equal("signup_disabled", (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("error_code").GetString());
    }

    // [E2E] HU-01.12 criterion 9: join, sign in with that account, accept; joining again is 409.
    [Fact]
    public async Task Joined_account_signs_in_and_accepts()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var api = factory.CreateClient();
        string email = $"{Guid.NewGuid():N}@e2e.test";

        api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", await SignInAsync("ana.owner@test.com", "Test1234!"));
        using (HttpResponseMessage invited = await api.PostAsJsonAsync($"/api/v1/tenants/{LosPumas}/invitations", new { email, role = "STAFF" }))
        {
            Assert.Equal(HttpStatusCode.Created, invited.StatusCode);
        }

        api.DefaultRequestHeaders.Authorization = null;
        string token = await TokenFromMailpitAsync(email);

        JsonElement preview = await api.GetFromJsonAsync<JsonElement>($"/api/v1/invitations/{token}");
        Assert.False(preview.GetProperty("hasAccount").GetBoolean());

        using (HttpResponseMessage joined = await api.PostAsJsonAsync($"/api/v1/invitations/{token}/join", new { fullName = "Prueba E2E", phone = "+573001112233", password = Password }))
        {
            Assert.Equal(HttpStatusCode.OK, joined.StatusCode);
        }

        api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", await SignInAsync(email, Password));
        using (HttpResponseMessage accepted = await api.PostAsync(new Uri($"/api/v1/invitations/{token}/accept", UriKind.Relative), null))
        {
            Assert.Equal(HttpStatusCode.OK, accepted.StatusCode);
        }

        api.DefaultRequestHeaders.Authorization = null;
        using HttpResponseMessage again = await api.PostAsJsonAsync($"/api/v1/invitations/{await InviteAgainAsync(api, email)}/join", new { fullName = "Prueba E2E", password = Password });
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal("ACCOUNT_EXISTS", (await again.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    // A second invitation for the same email, to Tigres (gloria.two is its owner), whose link is still unused.
    private static async Task<string> InviteAgainAsync(HttpClient api, string email)
    {
        const string Tigres = "20000000-0000-0000-0000-000000000002";
        api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", await SignInAsync("gloria.two@test.com", "Test1234!"));
        using (HttpResponseMessage invited = await api.PostAsJsonAsync($"/api/v1/tenants/{Tigres}/invitations", new { email, role = "STAFF" }))
        {
            Assert.Equal(HttpStatusCode.Created, invited.StatusCode);
        }

        api.DefaultRequestHeaders.Authorization = null;
        return await TokenFromMailpitAsync(email, expected: 2);
    }

    private static HttpClient Supabase()
    {
        var client = new HttpClient { BaseAddress = new Uri(BaseUrl) };
        client.DefaultRequestHeaders.Add("apikey", AnonKey);
        return client;
    }

    private static async Task<string> SignInAsync(string email, string password)
    {
        using var supabase = Supabase();
        using HttpResponseMessage response = await supabase.PostAsJsonAsync("/auth/v1/token?grant_type=password", new { email, password });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("access_token").GetString()!;
    }

    // The newest email to that address; Mailpit lists the newest first.
    private static async Task<string> TokenFromMailpitAsync(string to, int expected = 1)
    {
        using var mailpit = new HttpClient { BaseAddress = new Uri("http://127.0.0.1:54324") };
        JsonElement found = await mailpit.GetFromJsonAsync<JsonElement>($"/api/v1/search?query=to:{to}");
        JsonElement[] messages = [.. found.GetProperty("messages").EnumerateArray()];
        Assert.Equal(expected, messages.Length);
        JsonElement full = await mailpit.GetFromJsonAsync<JsonElement>($"/api/v1/message/{messages[0].GetProperty("ID").GetString()}");
        return InviteLink().Match(full.GetProperty("Text").GetString()!).Groups[1].Value;
    }
}
