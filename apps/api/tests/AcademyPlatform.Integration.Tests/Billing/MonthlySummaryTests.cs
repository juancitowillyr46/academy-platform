using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using AcademyPlatform.Integration.Tests.Tenancy;

namespace AcademyPlatform.Integration.Tests.Billing;

/// <summary>HU-05.07: what the academy received in the month and how much of what is due in it is paid.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class MonthlySummaryTests : IAsyncLifetime, IDisposable
{
    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private int _receipts;
    private Academy _academy = null!;

    // The first day of the month in course: the tests give the same result on any day.
    private DateOnly _month;

    public MonthlySummaryTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _db = db;
        _factory = new TenantApiFactory(db.AppApiConnectionString);
    }

    public async Task InitializeAsync()
    {
        _academy = await CreateAcademyAsync("Pacific/Kiritimati");
        _month = DateOnly.Parse(await MonthInAsync("Pacific/Kiritimati") + "-01", CultureInfo.InvariantCulture);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose() => _factory.Dispose();

    // [Int] Criterion 1: every payment of the month counts, also those of older debts; a reversed one does not.
    [Fact]
    public async Task Received_counts_old_debts_and_not_reversed_payments()
    {
        Guid current = await InsertChargeAsync(_academy, 120000, _month, "PAID");
        Guid old = await InsertChargeAsync(_academy, 200000, _month.AddDays(-1), "PAID");
        Guid reversed = await InsertChargeAsync(_academy, 50000, _month);
        await InsertPaymentAsync(_academy, _month, 120000, current);
        await InsertPaymentAsync(_academy, _month.AddMonths(1).AddDays(-1), 200000, old);
        await InsertPaymentAsync(_academy, _month, 50000, reversed, "REVERSED");

        JsonElement summary = await ReadAsync(_academy);

        Assert.Equal(320000m, summary.GetProperty("received").GetDecimal());
    }

    // [Int] Criterion 2: due and paid are only of the charges due in the month, whenever they were paid; void ones do not count.
    [Fact]
    public async Task Progress_is_only_of_the_charges_due_in_the_month()
    {
        Guid paidBefore = await InsertChargeAsync(_academy, 100000, _month, "PAID");
        Guid partial = await InsertChargeAsync(_academy, 80000, _month.AddMonths(1).AddDays(-1), "PARTIAL");
        await InsertChargeAsync(_academy, 70000, _month, "VOID");
        await InsertChargeAsync(_academy, 90000, _month.AddMonths(1));
        Guid old = await InsertChargeAsync(_academy, 60000, _month.AddDays(-1), "PAID");
        await InsertPaymentAsync(_academy, _month.AddDays(-1), 100000, paidBefore);
        await InsertPaymentAsync(_academy, _month, 30000, partial);
        await InsertPaymentAsync(_academy, _month, 60000, old);

        JsonElement summary = await ReadAsync(_academy);

        Assert.Equal((180000m, 130000m), (summary.GetProperty("due").GetDecimal(), summary.GetProperty("paid").GetDecimal()));
    }

    // [Int] Criterion 3: the balance overdue from before the month goes apart.
    [Fact]
    public async Task Older_debt_is_shown_apart()
    {
        Guid old = await InsertChargeAsync(_academy, 90000, _month.AddDays(-1), "PARTIAL");
        await InsertPaymentAsync(_academy, _month, 40000, old);
        await InsertChargeAsync(_academy, 70000, _month);

        JsonElement summary = await ReadAsync(_academy);

        Assert.Equal((50000m, 70000m), (summary.GetProperty("overdueBefore").GetDecimal(), summary.GetProperty("due").GetDecimal()));
    }

    // [Int] Criterion 4: six months from the oldest to the one in course, 0 without payments.
    [Fact]
    public async Task The_last_six_months_are_always_complete()
    {
        Guid charge = await InsertChargeAsync(_academy, 500000, _month, "PARTIAL");
        await InsertPaymentAsync(_academy, _month, 10000, charge);
        await InsertPaymentAsync(_academy, _month.AddMonths(-1), 20000, charge, "REVERSED");
        await InsertPaymentAsync(_academy, _month.AddMonths(-2), 30000, charge);
        await InsertPaymentAsync(_academy, _month.AddMonths(-5).AddDays(-1), 40000, charge);

        JsonElement summary = await ReadAsync(_academy);

        Assert.Equal(
            [$"{Month(-5)}|0", $"{Month(-4)}|0", $"{Month(-3)}|0", $"{Month(-2)}|30000", $"{Month(-1)}|0", $"{Month(0)}|10000"],
            summary.GetProperty("months").EnumerateArray().Select(m => $"{m.GetProperty("month").GetString()}|{m.GetProperty("received").GetDecimal():0}"));

        string Month(int offset) => _month.AddMonths(offset).ToString("yyyy-MM", CultureInfo.InvariantCulture);
    }

    // [Int] Criterion 5: the month of each academy is the one of its own date; these two zones are always on different days.
    [Fact]
    public async Task The_month_is_the_one_of_the_academy()
    {
        Academy other = await CreateAcademyAsync("Pacific/Pago_Pago");

        Assert.Equal(await MonthInAsync("Pacific/Kiritimati"), (await ReadAsync(_academy)).GetProperty("month").GetString());
        Assert.Equal(await MonthInAsync("Pacific/Pago_Pago"), (await ReadAsync(other)).GetProperty("month").GetString());
    }

    // [Int] Criterion 7: only OWNER and ADMIN; another academy is 404 and none of its money shows.
    [Fact]
    public async Task Only_owners_and_admins_of_the_academy_see_it()
    {
        Academy other = await CreateAcademyAsync("Pacific/Kiritimati");
        Guid charge = await InsertChargeAsync(other, 80000, _month, "PARTIAL");
        await InsertPaymentAsync(other, _month, 30000, charge);
        await InsertChargeAsync(other, 60000, _month.AddDays(-1));

        await AssertProblemAsync(await CreateMemberAsync(_academy.Tenant, "STAFF"), _academy.Tenant, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        await AssertProblemAsync(await CreateMemberAsync(_academy.Tenant, "VIEWER"), _academy.Tenant, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        await AssertProblemAsync(_academy.Admin, other.Tenant, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        JsonElement own = await ReadAsync(_academy with { Admin = await CreateMemberAsync(_academy.Tenant, "OWNER") });
        Assert.Equal((0m, 0m, 0m, 0m), (own.GetProperty("received").GetDecimal(), own.GetProperty("due").GetDecimal(),
            own.GetProperty("paid").GetDecimal(), own.GetProperty("overdueBefore").GetDecimal()));
    }

    private async Task<string> MonthInAsync(string zone) => await _db.ScalarAsync<string>($"select to_char(now() at time zone '{zone}', 'YYYY-MM')") ?? "";

    private HttpClient ClientOf(Guid user)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        return client;
    }

    private static Uri SummaryOf(Guid tenant) => new($"/api/v1/tenants/{tenant}/payments/monthly-summary", UriKind.Relative);

    private async Task<JsonElement> ReadAsync(Academy academy)
    {
        using HttpResponseMessage response = await ClientOf(academy.Admin).GetAsync(SummaryOf(academy.Tenant));
        string text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.OK, text + string.Join('\n', _factory.ServerErrors));
        return JsonSerializer.Deserialize<JsonElement>(text);
    }

    private async Task AssertProblemAsync(Guid user, Guid tenant, HttpStatusCode status, string code)
    {
        using HttpResponseMessage response = await ClientOf(user).GetAsync(SummaryOf(tenant));
        string text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == status, text);
        Assert.Equal(code, JsonSerializer.Deserialize<JsonElement>(text).GetProperty("code").GetString());
    }

    private async Task<Guid> InsertChargeAsync(Academy academy, int amount, DateOnly dueDate, string status = "PENDING")
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"""
            insert into public.charges (id, tenant_id, player_id, concept_id, responsible_guardian_id, description, amount, due_date, status, void_reason)
            values ('{id}', '{academy.Tenant}', '{academy.Player}', '{academy.Concept}', '{academy.Guardian}', 'Mensualidad', {amount}, '{dueDate:yyyy-MM-dd}', '{status}',
              {(status == "VOID" ? "'Error'" : "null")})
            """);
        return id;
    }

    // Written in the database: the API does not register payments of other months freely.
    private async Task InsertPaymentAsync(Academy academy, DateOnly paidOn, int amount, Guid charge, string status = "CONFIRMED")
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"""
            insert into public.payments (id, tenant_id, payer_guardian_id, amount, method, paid_on, status, receipt_number, registered_by_member_id, pending_after, idempotency_key, request_hash)
            select '{id}', '{academy.Tenant}', '{academy.Guardian}', {amount}, 'CASH', '{paidOn:yyyy-MM-dd}', '{status}', {++_receipts}, m.id, 0, '{id}', 'x'
            from public.tenant_members m where m.tenant_id = '{academy.Tenant}' and m.user_id = '{academy.Admin}';
            insert into public.payment_allocations (id, tenant_id, payment_id, charge_id, amount, balance_after)
            values ('{Guid.CreateVersion7()}', '{academy.Tenant}', '{id}', '{charge}', {amount}, 0);
            """);
    }

    private async Task<Academy> CreateAcademyAsync(string zone)
    {
        var tenant = Guid.CreateVersion7();
        var concept = Guid.CreateVersion7();
        await _db.ExecuteAsync($"""
            insert into public.tenants (id, name, slug, business_type, status, timezone) values ('{tenant}', 'Club', 't-{tenant:N}', 'ACADEMY', 'ACTIVE', '{zone}');
            insert into public.billing_concepts (id, tenant_id, code, name, category, billing_period, default_price)
            values ('{concept}', '{tenant}', 'MONTHLY_FEE', 'Mensualidad', 'MONTHLY_FEE', 'ONCE', 0);
            """);
        Guid admin = await CreateMemberAsync(tenant, "ADMIN");
        using HttpResponseMessage response = await ClientOf(admin).PostAsJsonAsync(new Uri($"/api/v1/tenants/{tenant}/players", UriKind.Relative), new JsonObject
        {
            ["player"] = new JsonObject { ["firstName"] = "Juan", ["lastName"] = "Pérez", ["documentType"] = "TI", ["documentNumber"] = "1000001", ["birthDate"] = "2016-05-14" },
            ["guardian"] = new JsonObject { ["firstName"] = "María", ["lastName"] = "Gómez", ["documentType"] = "CC", ["documentNumber"] = "2000001", ["phone"] = "+573101234561" },
            ["relationship"] = "MOTHER",
        });
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return new Academy(tenant, admin, concept, body.GetProperty("playerId").GetGuid(), body.GetProperty("guardianId").GetGuid());
    }

    private async Task<Guid> CreateMemberAsync(Guid tenant, string role)
    {
        var user = Guid.CreateVersion7();
        await _db.ExecuteAsync($"""
            insert into auth.users (id, email) values ('{user}', '{user:N}@monthly.test');
            insert into public.tenant_members (id, tenant_id, user_id, role, status) values ('{Guid.CreateVersion7()}', '{tenant}', '{user}', '{role}', 'ACTIVE');
            """);
        return user;
    }

    private sealed record Academy(Guid Tenant, Guid Admin, Guid Concept, Guid Player, Guid Guardian);
}
