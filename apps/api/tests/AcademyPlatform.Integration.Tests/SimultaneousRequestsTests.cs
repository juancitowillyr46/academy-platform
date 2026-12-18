using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using AcademyPlatform.Integration.Tests.Tenancy;

namespace AcademyPlatform.Integration.Tests;

/// <summary>HU-00.13: ten requests of the same operation at once end in their success, never in a 500, and leave the right rows.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class SimultaneousRequestsTests : IAsyncLifetime, IDisposable
{
    private const int Requests = 10;
    private static readonly string[] Positions = ["GOALKEEPER", "DEFENDER", "MIDFIELDER", "FORWARD"];

    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private Guid _tenant;
    private Guid _owner;

    public SimultaneousRequestsTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _db = db;
        _factory = new TenantApiFactory(db.AppApiConnectionString);
    }

    public async Task InitializeAsync()
    {
        _tenant = Guid.CreateVersion7();
        _owner = Guid.CreateVersion7();
        await _db.ExecuteAsync($"""
            insert into public.tenants (id, name, slug, business_type, status) values ('{_tenant}', 'Club', 't-{_tenant:N}', 'ACADEMY', 'ACTIVE');
            insert into auth.users (id, email) values ('{_owner}', '{_owner:N}@simultaneous.test');
            insert into public.tenant_members (id, tenant_id, user_id, role, status) values ('{Guid.CreateVersion7()}', '{_tenant}', '{_owner}', 'OWNER', 'ACTIVE');
            """);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose() => _factory.Dispose();

    // [Int] Criterion 1.
    [Fact]
    public async Task Registering_siblings()
    {
        await AssertAllAsync(HttpStatusCode.Created, i => SendAsync(HttpMethod.Post, "players", Sibling(i)));

        Assert.Equal((Requests, Requests), (await CountAsync("players"), await CountAsync("guardian_links")));
        Assert.Equal((Requests + 1, 1), (await CountAsync("people"), await CountAsync("guardians")));
    }

    // [Int] Criterion 1.
    [Fact]
    public async Task Linking_guardians_to_a_player()
    {
        (Guid player, _) = await RegisterSiblingAsync(0);

        await AssertAllAsync(HttpStatusCode.Created, i => SendAsync(HttpMethod.Post, $"players/{player}/guardians", new JsonObject
        {
            ["firstName"] = "Carlos",
            ["lastName"] = "Pérez",
            ["documentType"] = "CC",
            ["documentNumber"] = $"300000{i}",
            ["phone"] = $"+57310300000{i}",
            ["relationship"] = "FATHER",
        }));

        Assert.Equal((Requests + 1, Requests + 1), (await CountAsync("guardians"), await CountAsync("guardian_links")));
    }

    // [Int] Criterion 1.
    [Fact]
    public async Task Correcting_a_person()
    {
        (_, Guid guardian) = await RegisterSiblingAsync(0);

        await AssertAllAsync(HttpStatusCode.OK, i => SendAsync(HttpMethod.Patch, $"people/{guardian}", new JsonObject { ["phone"] = $"+57310400000{i}" }));

        Assert.Equal(1, await CountAsync("people", $"and id = '{guardian}' and phone like '+57310400000%'"));
    }

    // [Int] Criterion 1: the shared guardian is deleted with the last sibling.
    [Fact]
    public async Task Deleting_siblings()
    {
        List<Guid> players = [];
        for (int i = 0; i < Requests; i++)
        {
            players.Add((await RegisterSiblingAsync(i)).Player);
        }

        await AssertAllAsync(HttpStatusCode.NoContent, i => SendAsync(HttpMethod.Delete, $"players/{players[i]}"));

        Assert.Equal((0, 0), (await CountAsync("guardian_links"), await CountAsync("people", "and deleted_at is null")));
    }

    // [Int] Criterion 1.
    [Fact]
    public async Task Creating_concepts_with_the_same_name()
    {
        await AssertAllAsync(HttpStatusCode.Created, _ => SendAsync(HttpMethod.Post, "billing-concepts",
            new JsonObject { ["name"] = "Uniforme", ["category"] = "OTHER", ["billingPeriod"] = "ONCE", ["defaultPrice"] = 120000 }));

        Assert.Equal(Requests, await _db.ScalarAsync<long>($"select count(distinct code) from public.billing_concepts where tenant_id = '{_tenant}'"));
    }

    // [Int] Criterion 1.
    [Fact]
    public async Task Saving_the_legal_profile()
    {
        await AssertAllAsync(HttpStatusCode.OK, i => SendAsync(HttpMethod.Put, "legal-profile", new JsonObject
        {
            ["legalName"] = $"Club {i}",
            ["taxIdType"] = "NIT",
            ["taxId"] = "900000001",
            ["taxIdDv"] = "2",
            ["taxRegime"] = "NOT_VAT_RESPONSIBLE",
            ["address"] = $"Cra {i}",
            ["cityCode"] = "66001",
            ["phone"] = "+573101234567",
            ["email"] = "facturacion@club.test",
        }));

        Assert.Equal(1, await CountAsync("tenant_legal_profiles", "and right(legal_name, 1) = right(address, 1)"));
    }

    // [Int] Criterion 2: the positions left are the complete set of one request.
    [Fact]
    public async Task Changing_the_positions_of_a_player()
    {
        (Guid player, _) = await RegisterSiblingAsync(0);

        await AssertAllAsync(HttpStatusCode.OK, i => SendAsync(HttpMethod.Patch, $"players/{player}",
            new JsonObject { ["primaryPosition"] = Primary(i), ["otherPositions"] = new JsonArray(Secondary(i)) }));

        string? saved = await _db.ScalarAsync<string>($"select string_agg(position, ',' order by is_primary desc) from public.player_positions where player_id = '{player}'");
        Assert.Contains(saved, Enumerable.Range(0, Requests).Select(i => $"{Primary(i)},{Secondary(i)}"));
        Assert.Equal(1, await CountAsync("player_positions", "and is_primary"));
    }

    private static string Primary(int request) => Positions[request % Positions.Length];

    private static string Secondary(int request) => Positions[(request + 1) % Positions.Length];

    private static JsonObject Sibling(int number) => new()
    {
        ["player"] = new JsonObject { ["firstName"] = "Juan", ["lastName"] = "Pérez", ["documentType"] = "TI", ["documentNumber"] = $"100000{number}", ["birthDate"] = "2016-05-14" },
        ["guardian"] = new JsonObject { ["firstName"] = "María", ["lastName"] = "Gómez", ["documentType"] = "CC", ["documentNumber"] = "2000001", ["phone"] = "+573101234567" },
        ["relationship"] = "MOTHER",
    };

    private async Task<(Guid Player, Guid Guardian)> RegisterSiblingAsync(int number)
    {
        using HttpResponseMessage response = await SendAsync(HttpMethod.Post, "players", Sibling(number));
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return (body.GetProperty("playerId").GetGuid(), body.GetProperty("guardianId").GetGuid());
    }

    private async Task AssertAllAsync(HttpStatusCode expected, Func<int, Task<HttpResponseMessage>> request)
    {
        HttpResponseMessage[] responses = await Task.WhenAll(Enumerable.Range(0, Requests).Select(request));
        HttpStatusCode[] statuses = [.. responses.Select(r => r.StatusCode)];
        foreach (HttpResponseMessage response in responses)
        {
            response.Dispose();
        }

        Assert.True(statuses.All(s => s == expected), $"[{string.Join(", ", statuses)}]. Server errors: {string.Join(" | ", _factory.ServerErrors)}");
    }

    private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string path, JsonObject? body = null)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(_owner));
        using var request = new HttpRequestMessage(method, $"/api/v1/tenants/{_tenant}/{path}") { Content = body is null ? null : JsonContent.Create(body) };
        return await client.SendAsync(request);
    }

    private Task<long> CountAsync(string table, string and = "") =>
        _db.ScalarAsync<long>($"select count(*) from public.{table} where tenant_id = '{_tenant}' {and}");
}
