using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AcademyPlatform.Shared.Contracts;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace AcademyPlatform.Integration.Tests.Tenancy;

/// <summary>HU-01.12: previewing an invitation and joining with it, with a fake accounts port.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class JoinWithInvitationTests : IAsyncLifetime, IDisposable
{
    private const string Signature = "public.preview_invitation(text)";
    private const string Password = "Clave2026";

    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _baseFactory;
    private readonly FakeUserAccounts _accounts = new();
    private readonly string _token = NewToken();
    private readonly string _email = $"{Guid.NewGuid():N}@invited.test";
    private Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory<Program> _factory = null!;
    private Guid _tenant;
    private Guid _invitation;

    public JoinWithInvitationTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _db = db;
        _baseFactory = new TenantApiFactory(db.AppApiConnectionString);
    }

    public async Task InitializeAsync()
    {
        _factory = _baseFactory.WithWebHostBuilder(b => b.ConfigureTestServices(s => s.AddSingleton<IUserAccounts>(_accounts)));
        _tenant = await CreateTenantAsync("Club A", "#1E6B45");
        _invitation = await InsertInvitationAsync(_tenant, _email, _token);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose()
    {
        _factory.Dispose();
        _baseFactory.Dispose();
    }

    // Criterion 1. The account match ignores capital letters.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Valid_invitation_is_previewed(bool hasAccount)
    {
        if (hasAccount)
        {
            await _db.ExecuteAsync($"insert into auth.users (id, email, email_confirmed_at) values ('{Guid.CreateVersion7()}', '{_email.ToUpperInvariant()}', now())");
        }

        string before = await StateAsync();

        using HttpResponseMessage response = await _factory.CreateClient().GetAsync(Url(_token));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(["academyName", "email", "hasAccount", "primaryColor", "role"], body.EnumerateObject().Select(p => p.Name).Order());
        Assert.Equal("Club A", body.GetProperty("academyName").GetString());
        Assert.Equal("#1E6B45", body.GetProperty("primaryColor").GetString());
        Assert.Equal("STAFF", body.GetProperty("role").GetString());
        Assert.Equal(_email, body.GetProperty("email").GetString());
        Assert.Equal(hasAccount, body.GetProperty("hasAccount").GetBoolean());
        Assert.Equal(before, await StateAsync());
    }

    // Criterion 2.
    [Theory]
    [InlineData("tenant_invitations set expires_at = now() - interval '1 second'", HttpStatusCode.Gone, "INVITATION_EXPIRED")]
    [InlineData("tenant_invitations set revoked_at = now()", HttpStatusCode.Gone, "INVITATION_EXPIRED")]
    [InlineData("tenant_invitations set accepted_at = now()", HttpStatusCode.Gone, "INVITATION_EXPIRED")]
    [InlineData("tenant_invitations set token_hash = 'renewed-' || id::text", HttpStatusCode.Gone, "INVITATION_EXPIRED")]
    [InlineData("tenants set status = 'SUSPENDED'", HttpStatusCode.Forbidden, "TENANT_SUSPENDED")]
    public async Task Unusable_invitations_are_rejected(string change, HttpStatusCode status, string code)
    {
        string table = change.Split(' ')[0];
        string key = table == "tenants" ? "id" : "tenant_id";
        await _db.ExecuteAsync($"update public.{change} where {key} = '{_tenant}'");
        string before = await StateAsync();

        await AssertProblemAsync(await _factory.CreateClient().GetAsync(Url(_token)), status, code);
        await AssertProblemAsync(await JoinAsync(_token, new { fullName = "Ana Ruiz", password = Password }), status, code);

        Assert.Empty(_accounts.Created);
        Assert.Equal(before, await StateAsync());
    }

    // Criterion 3. The email always comes from the invitation.
    [Fact]
    public async Task Invited_user_without_an_account_joins()
    {
        using HttpResponseMessage response = await JoinAsync(_token, new { fullName = "Ana Ruiz", phone = "+573001112233", password = Password, email = "other@evil.test" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(["email"], body.EnumerateObject().Select(p => p.Name));
        Assert.Equal(_email, body.GetProperty("email").GetString());
        Assert.Equal(new NewUserAccount(_email, Password, "Ana Ruiz", "+573001112233"), Assert.Single(_accounts.Created));
        Assert.Equal(1, await CountAsync($"tenant_invitations where id = '{_invitation}' and accepted_at is null"));
    }

    // Criterion 4.
    [Fact]
    public async Task Existing_account_is_rejected()
    {
        _accounts.AlreadyExists = true;
        string before = await StateAsync();

        await AssertProblemAsync(await JoinAsync(_token, new { fullName = "Ana Ruiz", password = Password }), HttpStatusCode.Conflict, "ACCOUNT_EXISTS");

        Assert.Equal(before, await StateAsync());
    }

    // Criterion 5.
    [Theory]
    [InlineData("Ana Ruiz", null, "1234567", "password")]
    [InlineData("", null, Password, "fullName")]
    [InlineData("Ana Ruiz", "3001112233", Password, "phone")]
    public async Task Invalid_input_is_rejected(string fullName, string? phone, string password, string field)
    {
        using HttpResponseMessage response = await JoinAsync(_token, new { fullName, phone, password });

        JsonElement body = await AssertProblemAsync(response, HttpStatusCode.BadRequest, "VALIDATION_ERROR");
        Assert.Contains(field, body.GetProperty("errors").EnumerateObject().Select(p => p.Name));
        Assert.Empty(_accounts.Created);
    }

    // Criterion 6. A phone without the international format stays null; an existing profile does not change.
    [Theory]
    [InlineData("+573001112233", "+573001112233", false)]
    [InlineData("123", null, false)]
    [InlineData("+573001112233", "+570000000000", true)]
    public async Task Accepting_creates_the_profile(string metadataPhone, string? expectedPhone, bool hasProfile)
    {
        var user = Guid.CreateVersion7();
        string metadata = JsonSerializer.Serialize(new { full_name = "Ana Ruiz", phone = metadataPhone });
        await _db.ExecuteAsync($"insert into auth.users (id, email, email_confirmed_at, raw_user_meta_data) values ('{user}', '{_email}', now(), '{metadata}'::jsonb)");
        if (hasProfile)
        {
            await _db.ExecuteAsync($"insert into public.profiles (id, full_name, phone) values ('{user}', 'Ana Antes', '+570000000000')");
        }

        using var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        using HttpResponseMessage response = await client.PostAsync($"{Url(_token)}/accept", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        string expectedName = hasProfile ? "Ana Antes" : "Ana Ruiz";
        Assert.Equal(1, await CountAsync($"profiles where id = '{user}' and full_name = '{expectedName}' and phone is not distinct from {(expectedPhone is null ? "null" : $"'{expectedPhone}'")}"));
    }

    // Criterion 10.
    [Fact]
    public async Task Preview_and_join_do_not_cross_academies()
    {
        Guid tenantB = await CreateTenantAsync("Club B", "#6D28D9");
        await InsertInvitationAsync(tenantB, _email, NewToken());
        string others = $"tenant_id = '{tenantB}'";
        string beforeB = await RowsAsync("tenant_invitations", others) + await RowsAsync("tenant_members", others);

        JsonElement preview = await _factory.CreateClient().GetFromJsonAsync<JsonElement>(Url(_token));
        using HttpResponseMessage joined = await JoinAsync(_token, new { fullName = "Ana Ruiz", password = Password });

        Assert.Equal("Club A", preview.GetProperty("academyName").GetString());
        Assert.Equal("#1E6B45", preview.GetProperty("primaryColor").GetString());
        Assert.Equal(HttpStatusCode.OK, joined.StatusCode);
        Assert.Equal(beforeB, await RowsAsync("tenant_invitations", others) + await RowsAsync("tenant_members", others));
        string result = (await _db.ScalarAsync<string>($"select pg_get_function_result('{Signature}'::regprocedure)"))!;
        Assert.DoesNotContain("token", result, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("hash", result, StringComparison.OrdinalIgnoreCase);
    }

    // Criterion 10.
    [Theory]
    [InlineData("app_api", true)]
    [InlineData("anon", false)]
    [InlineData("authenticated", false)]
    [InlineData("service_role", false)]
    public async Task Only_app_api_can_execute_the_function(string role, bool allowed) =>
        Assert.Equal(allowed, await _db.ScalarAsync<bool>($"select has_function_privilege('{role}', '{Signature}', 'execute')"));

    private static string NewToken() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    private static string Hash(string token) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private static string Url(string token) => $"/api/v1/invitations/{token}";

    private static async Task<JsonElement> AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        using (response)
        {
            Assert.Equal(status, response.StatusCode);
            JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal(code, body.GetProperty("code").GetString());
            return body;
        }
    }

    private Task<HttpResponseMessage> JoinAsync(string token, object body) => _factory.CreateClient().PostAsJsonAsync($"{Url(token)}/join", body);

    private async Task<string> StateAsync() =>
        await RowsAsync("tenant_invitations", $"tenant_id = '{_tenant}'") + await RowsAsync("tenant_members", $"tenant_id = '{_tenant}'")
        + await RowsAsync("audit_logs", $"tenant_id = '{_tenant}'") + await _db.ScalarAsync<long>("select count(*) from public.profiles");

    private async Task<string> RowsAsync(string table, string where) =>
        (await _db.ScalarAsync<string>($"select coalesce(jsonb_agg(to_jsonb(x) order by x.id), '[]')::text from public.{table} x where {where}"))!;

    private async Task<long> CountAsync(string from) => await _db.ScalarAsync<long>($"select count(*) from public.{from}");

    private async Task<Guid> CreateTenantAsync(string name, string color)
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"insert into public.tenants (id, name, slug, business_type, status) values ('{id}', '{name}', 't-{id:N}', 'ACADEMY', 'ACTIVE');"
            + $" insert into public.tenant_branding (tenant_id, display_name, primary_color) values ('{id}', '{name}', '{color}')");
        return id;
    }

    private async Task<Guid> InsertInvitationAsync(Guid tenant, string email, string token)
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"insert into public.tenant_invitations (id, tenant_id, email, role, token_hash, expires_at) values ('{id}', '{tenant}', '{email}', 'STAFF', '{Hash(token)}', now() + interval '3 days')");
        return id;
    }
}

/// <summary>Records the accounts instead of creating them in Supabase Auth.</summary>
internal sealed class FakeUserAccounts : IUserAccounts
{
    private readonly List<NewUserAccount> _created = [];

    public bool AlreadyExists { get; set; }

    public IReadOnlyList<NewUserAccount> Created => _created;

    public Task<bool> TryCreateConfirmedAsync(NewUserAccount account, CancellationToken ct)
    {
        if (AlreadyExists)
        {
            return Task.FromResult(false);
        }

        lock (_created)
        {
            _created.Add(account);
        }

        return Task.FromResult(true);
    }
}
