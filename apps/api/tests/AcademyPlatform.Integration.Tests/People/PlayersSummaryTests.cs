using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using AcademyPlatform.Integration.Tests.Tenancy;

namespace AcademyPlatform.Integration.Tests.People;

/// <summary>HU-05.07: how many players are active, joined this month, are up to date and have something overdue.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class PlayersSummaryTests : IAsyncLifetime, IDisposable
{
    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private int _documents;
    private Guid _tenant;
    private Guid _admin;
    private DateOnly _today;

    public PlayersSummaryTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _db = db;
        _factory = new TenantApiFactory(db.AppApiConnectionString);
    }

    public async Task InitializeAsync()
    {
        (_tenant, _admin) = await CreateAcademyAsync();
        _today = DateOnly.Parse(await _db.ScalarAsync<string>("select to_char(now() at time zone 'Pacific/Kiritimati', 'YYYY-MM-DD')") ?? "", CultureInfo.InvariantCulture);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose() => _factory.Dispose();

    // [Int] Criterion 6: only active players count; up to date is without anything overdue, also without charges.
    [Fact]
    public async Task Active_players_are_up_to_date_or_overdue()
    {
        DateOnly before = _today.AddMonths(-2);
        Person overdue = await CreatePlayerAsync(_tenant, _admin, before);
        await InsertChargeAsync(_tenant, overdue, _today.AddDays(-1));
        await InsertChargeAsync(_tenant, overdue, _today.AddDays(-40));
        await InsertChargeAsync(_tenant, await CreatePlayerAsync(_tenant, _admin, before), _today);
        await InsertChargeAsync(_tenant, await CreatePlayerAsync(_tenant, _admin, before), _today.AddDays(-1), "VOID");
        await CreatePlayerAsync(_tenant, _admin, _today);
        Person inactive = await CreatePlayerAsync(_tenant, _admin, _today);
        await InsertChargeAsync(_tenant, inactive, _today.AddDays(-1));
        await _db.ExecuteAsync($"update public.players set status = 'INACTIVE' where person_id = '{inactive.Player}'");

        Assert.Equal("""{"active":4,"joinedThisMonth":1,"upToDate":3,"overdue":1}""", await ReadAsync(_admin, _tenant));
    }

    // [Int] Criterion 5: the new players are those who joined since the first day of the month of the academy.
    [Fact]
    public async Task New_players_joined_in_the_month()
    {
        var month = new DateOnly(_today.Year, _today.Month, 1);
        await CreatePlayerAsync(_tenant, _admin, month.AddDays(-1));
        await CreatePlayerAsync(_tenant, _admin, month);

        Assert.Equal("""{"active":2,"joinedThisMonth":1,"upToDate":2,"overdue":0}""", await ReadAsync(_admin, _tenant));
    }

    // [Int] Criterion 7: VIEWER does not learn who owes: null, never 0.
    [Fact]
    public async Task Viewers_do_not_learn_who_owes()
    {
        await InsertChargeAsync(_tenant, await CreatePlayerAsync(_tenant, _admin, _today), _today.AddDays(-1));

        Assert.Equal("""{"active":1,"joinedThisMonth":1,"upToDate":0,"overdue":1}""", await ReadAsync(await CreateMemberAsync(_tenant, "STAFF"), _tenant));
        Assert.Equal("""{"active":1,"joinedThisMonth":1,"upToDate":null,"overdue":null}""", await ReadAsync(await CreateMemberAsync(_tenant, "VIEWER"), _tenant));
    }

    // [Int] Criterion 7: another academy is 404 and none of its players count.
    [Fact]
    public async Task Players_of_another_academy_do_not_count()
    {
        (Guid other, Guid otherAdmin) = await CreateAcademyAsync();
        await InsertChargeAsync(other, await CreatePlayerAsync(other, otherAdmin, _today), _today.AddDays(-1));

        Assert.Equal("""{"active":0,"joinedThisMonth":0,"upToDate":0,"overdue":0}""", await ReadAsync(_admin, _tenant));
        using HttpResponseMessage response = await GetAsync(_admin, other);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("RESOURCE_NOT_FOUND", (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    private HttpClient ClientOf(Guid user)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        return client;
    }

    private Task<HttpResponseMessage> GetAsync(Guid user, Guid tenant) => ClientOf(user).GetAsync(new Uri($"/api/v1/tenants/{tenant}/players/summary", UriKind.Relative));

    private async Task<string> ReadAsync(Guid user, Guid tenant)
    {
        using HttpResponseMessage response = await GetAsync(user, tenant);
        string text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.OK, text + string.Join('\n', _factory.ServerErrors));
        return text;
    }

    private async Task<Person> CreatePlayerAsync(Guid tenant, Guid user, DateOnly joinedAt)
    {
        int document = ++_documents;
        using HttpResponseMessage response = await ClientOf(user).PostAsJsonAsync(new Uri($"/api/v1/tenants/{tenant}/players", UriKind.Relative), new JsonObject
        {
            ["player"] = new JsonObject { ["firstName"] = "Juan", ["lastName"] = "Pérez", ["documentType"] = "TI", ["documentNumber"] = $"100000{document}", ["birthDate"] = "2016-05-14" },
            ["guardian"] = new JsonObject { ["firstName"] = "María", ["lastName"] = "Gómez", ["documentType"] = "CC", ["documentNumber"] = $"200000{document}", ["phone"] = $"+57310123456{document}" },
            ["relationship"] = "MOTHER",
        });
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var person = new Person(body.GetProperty("playerId").GetGuid(), body.GetProperty("guardianId").GetGuid());
        await _db.ExecuteAsync($"update public.players set joined_at = '{joinedAt:yyyy-MM-dd}' where person_id = '{person.Player}'");
        return person;
    }

    private Task InsertChargeAsync(Guid tenant, Person person, DateOnly dueDate, string status = "PENDING") => _db.ExecuteAsync($"""
        insert into public.charges (id, tenant_id, player_id, concept_id, responsible_guardian_id, description, amount, due_date, status, void_reason)
        select '{Guid.CreateVersion7()}', '{tenant}', '{person.Player}', c.id, '{person.Guardian}', 'Mensualidad', 80000, '{dueDate:yyyy-MM-dd}', '{status}',
          {(status == "VOID" ? "'Error'" : "null")}
        from public.billing_concepts c where c.tenant_id = '{tenant}'
        """);

    private async Task<(Guid Tenant, Guid Admin)> CreateAcademyAsync()
    {
        var tenant = Guid.CreateVersion7();
        await _db.ExecuteAsync($"""
            insert into public.tenants (id, name, slug, business_type, status, timezone) values ('{tenant}', 'Club', 't-{tenant:N}', 'ACADEMY', 'ACTIVE', 'Pacific/Kiritimati');
            insert into public.billing_concepts (id, tenant_id, code, name, category, billing_period, default_price)
            values ('{Guid.CreateVersion7()}', '{tenant}', 'MONTHLY_FEE', 'Mensualidad', 'MONTHLY_FEE', 'ONCE', 0);
            """);
        return (tenant, await CreateMemberAsync(tenant, "ADMIN"));
    }

    private async Task<Guid> CreateMemberAsync(Guid tenant, string role)
    {
        var user = Guid.CreateVersion7();
        await _db.ExecuteAsync($"""
            insert into auth.users (id, email) values ('{user}', '{user:N}@summary.test');
            insert into public.tenant_members (id, tenant_id, user_id, role, status) values ('{Guid.CreateVersion7()}', '{tenant}', '{user}', '{role}', 'ACTIVE');
            """);
        return user;
    }

    private sealed record Person(Guid Player, Guid Guardian);
}
