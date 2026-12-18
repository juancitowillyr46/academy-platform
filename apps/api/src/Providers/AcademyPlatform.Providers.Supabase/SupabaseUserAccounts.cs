using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using AcademyPlatform.Shared.Contracts;
using Microsoft.Extensions.Options;

namespace AcademyPlatform.Providers.Supabase;

/// <summary>
/// Accounts adapter (ADR 0033): creates confirmed accounts with the Supabase Auth admin API (<c>POST {Issuer}/admin/users</c>).
/// The only code that uses the secret key. It touches no table: the database is still used as <c>app_api</c>.
/// </summary>
internal sealed class SupabaseUserAccounts(HttpClient http, IOptions<SupabaseAuthOptions> options) : IUserAccounts
{
    public async Task<bool> TryCreateConfirmedAsync(NewUserAccount account, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(account);
        SupabaseAuthOptions auth = options.Value;
        if (string.IsNullOrWhiteSpace(auth.SecretKey))
        {
            throw new InvalidOperationException("SupabaseAuth:SecretKey is not configured: set it in User Secrets or an environment variable.");
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri($"{auth.Issuer.TrimEnd('/')}/admin/users"))
        {
            Content = JsonContent.Create(new AdminUser(
                account.Email,
                account.Password,
                EmailConfirm: true,
                new Metadata(account.FullName, account.Phone))),
        };
        request.Headers.Add("apikey", auth.SecretKey);

        using HttpResponseMessage response = await http.SendAsync(request, ct);
        if (response.IsSuccessStatusCode)
        {
            return true;
        }

        string? code = null;
        if (response.StatusCode == HttpStatusCode.UnprocessableEntity)
        {
            using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
            code = body.RootElement.TryGetProperty("error_code", out JsonElement value) ? value.GetString() : null;
            if (code == "email_exists")
            {
                return false;
            }
        }

        throw ErrorWithoutPersonalData(response.StatusCode, code);
    }

    private static HttpRequestException ErrorWithoutPersonalData(HttpStatusCode status, string? code) =>
        new($"Supabase Auth did not create the account: {(int)status} {code}.", null, status);

    private sealed record AdminUser(
        [property: JsonPropertyName("email")] string Email,
        [property: JsonPropertyName("password")] string Password,
        [property: JsonPropertyName("email_confirm")] bool EmailConfirm,
        [property: JsonPropertyName("user_metadata")] Metadata UserMetadata);

    private sealed record Metadata(
        [property: JsonPropertyName("full_name")] string FullName,
        [property: JsonPropertyName("phone")] string? Phone);
}
