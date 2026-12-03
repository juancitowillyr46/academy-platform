using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace AcademyPlatform.Integration.Tests;

[Trait("Category", "Integration")]
public sealed class AuthenticationTests
{
    private static readonly Uri Me = new("/dev/me", UriKind.Relative);

    private static string Token(
        SecurityKey? key = null,
        string issuer = AuthApiFactory.Issuer,
        DateTime? expires = null)
    {
        DateTime now = DateTime.UtcNow;
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = issuer,
            Audience = AuthApiFactory.Audience,
            NotBefore = now.AddMinutes(-10),
            IssuedAt = now.AddMinutes(-10),
            Expires = expires ?? now.AddMinutes(10),
            Claims = new Dictionary<string, object> { ["sub"] = Guid.NewGuid().ToString(), ["role"] = "authenticated" },
            SigningCredentials = new SigningCredentials(key ?? AuthApiFactory.SigningKey, SecurityAlgorithms.RsaSha256),
        };
        return new JsonWebTokenHandler().CreateToken(descriptor);
    }

    private static string Tampered()
    {
        string[] parts = Token().Split('.');
        parts[1] = parts[1][..^2] + (parts[1][^2] == 'A' ? "B" : "A") + parts[1][^1];
        return string.Join('.', parts);
    }

    public static TheoryData<string, Func<string?>> InvalidTokens => new()
    {
        { "no token", () => null },
        { "tampered", Tampered },
        { "expired", () => Token(expires: DateTime.UtcNow.AddMinutes(-5)) },
        { "other issuer", () => Token(issuer: "https://otro-emisor.example/auth/v1") },
        { "signed with another key", () => Token(key: new RsaSecurityKey(System.Security.Cryptography.RSA.Create(2048)) { KeyId = "test" }) },
    };

    // [Int] Criterion 1: missing, tampered, expired or other-issuer token → 401 UNAUTHENTICATED.
    [Theory]
    [MemberData(nameof(InvalidTokens))]
    public async Task Protected_endpoint_returns_401_UNAUTHENTICATED_for_invalid_token(string caso, Func<string?> token)
    {
        ArgumentNullException.ThrowIfNull(token);
        await using var factory = new AuthApiFactory();
        using var client = factory.CreateClient();
        string? value = token();
        if (value is not null)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", value);
        }

        var response = await client.GetAsync(Me);

        Assert.True(response.StatusCode == HttpStatusCode.Unauthorized, caso);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("UNAUTHENTICATED", body.GetProperty("code").GetString());
        Assert.True(body.TryGetProperty("traceId", out _));
    }

    // Control: a valid token passes and /dev/me returns its claims.
    [Fact]
    public async Task Valid_token_returns_its_claims()
    {
        await using var factory = new AuthApiFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token());

        var response = await client.GetAsync(Me);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("authenticated", body.GetProperty("role").GetString());
        Assert.Equal(AuthApiFactory.Issuer, body.GetProperty("iss").GetString());
        Assert.Equal(AuthApiFactory.Audience, body.GetProperty("aud").GetString());
    }

    // [Int] Criterion 3: in Production /dev/me does not exist.
    [Fact]
    public async Task Dev_me_returns_404_in_Production()
    {
        await using var factory = new AuthApiFactory("Production");
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token());

        var response = await client.GetAsync(Me);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
