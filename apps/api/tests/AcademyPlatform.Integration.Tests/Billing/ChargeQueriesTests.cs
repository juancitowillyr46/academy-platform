using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using AcademyPlatform.Integration.Tests.Tenancy;

namespace AcademyPlatform.Integration.Tests.Billing;

/// <summary>HU-05.02, HU-05.03 and HU-05.09: what is owed and what was paid, by player, by guardian and for the whole academy.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class ChargeQueriesTests : IAsyncLifetime, IDisposable
{
    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private int _receipts;
    private Guid _tenant;
    private Guid _admin;
    private Guid _monthlyFee;
    private Guid _uniform;
    private Guid _player;
    private Guid _sibling;
    private Guid _guardian;
    private DateOnly _today;

    public ChargeQueriesTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _db = db;
        _factory = new TenantApiFactory(db.AppApiConnectionString);
    }

    public async Task InitializeAsync()
    {
        _tenant = await CreateTenantAsync();
        _admin = await CreateMemberAsync(_tenant, "ADMIN");
        _monthlyFee = await InsertConceptAsync(_tenant, "MONTHLY_FEE");
        _uniform = await InsertConceptAsync(_tenant, "UNIFORM");
        (_player, _guardian) = await CreatePlayerAsync(_admin, _tenant, "Juan", "María", 1);
        (_sibling, _) = await CreatePlayerAsync(_admin, _tenant, "Tomás", "María", 1);
        _today = DateOnly.Parse(
            await _db.ScalarAsync<string>($"select to_char(now() at time zone timezone, 'YYYY-MM-DD') from public.tenants where id = '{_tenant}'") ?? "",
            CultureInfo.InvariantCulture);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose() => _factory.Dispose();

    // [Int] Criterion 1: charges of a player or of a responsible guardian with paid, balance and the date they were paid off;
    // PAID and VOID only when asked. A reversed payment does not count.
    [Fact]
    public async Task Charges_are_listed_with_their_balance()
    {
        await InsertChargeAsync(_player, 80000, "Mensualidad", 5);
        Guid uniform = await InsertChargeAsync(_player, 120000, "Uniforme", 8, "PARTIAL", _uniform);
        Guid paid = await InsertChargeAsync(_player, 50000, "Matrícula", -20, "PAID");
        await InsertChargeAsync(_player, 30000, "Torneo", -10, "VOID");
        await InsertChargeAsync(_sibling, 70000, "Mensualidad Tomás", 6);
        await InsertPaymentAsync(_today, "CONFIRMED", (uniform, 40000));
        await InsertPaymentAsync(_today, "REVERSED", (uniform, 10000));
        await InsertPaymentAsync(_today.AddDays(-9), "CONFIRMED", (paid, 20000));
        await InsertPaymentAsync(_today.AddDays(-3), "CONFIRMED", (paid, 30000));

        JsonElement owed = await ReadAsync($"charges?playerId={_player}");
        JsonElement closed = await ReadAsync($"charges?playerId={_player}&status=PAID,VOID");
        JsonElement guardian = await ReadAsync($"charges?guardianId={_guardian}&pageSize=2");

        Assert.Equal(["Mensualidad|80000|0|80000||PENDING", "Uniforme|120000|40000|80000||PARTIAL"], Charges(owed));
        Assert.Equal([$"Matrícula|50000|50000|0|{Date(_today.AddDays(-3))}|PAID", "Torneo|30000|0|30000||VOID"], Charges(closed));
        Assert.Equal(["Mensualidad|80000|0|80000||PENDING", "Mensualidad Tomás|70000|0|70000||PENDING"], Charges(guardian));
        Assert.Equal((3, 2), (guardian.GetProperty("totalCount").GetInt32(), guardian.GetProperty("totalPages").GetInt32()));
        JsonElement first = owed.GetProperty("items")[0];
        Assert.Equal((_player, "Juan Pérez", "MONTHLY_FEE", Date(_today.AddDays(5))), (first.GetProperty("playerId").GetGuid(),
            first.GetProperty("playerName").GetString(), first.GetProperty("category").GetString(), first.GetProperty("dueDate").GetString()));
    }

    // [Int] Criterion 2: overdue is past due with a balance, on the date of the academy (here far from the one of the server).
    [Fact]
    public async Task Overdue_uses_the_date_of_the_academy()
    {
        await InsertChargeAsync(_player, 80000, "Ayer", -1);
        await InsertChargeAsync(_player, 80000, "Hoy", 0);
        Guid paid = await InsertChargeAsync(_player, 80000, "Pagado", -5, "PAID");
        await InsertPaymentAsync(_today, "CONFIRMED", (paid, 80000));

        JsonElement all = await ReadAsync($"charges?playerId={_player}&status=PENDING,PAID");
        JsonElement overdue = await ReadAsync("charges?overdue=true");

        Assert.Equal(["Pagado|False", "Ayer|True", "Hoy|False"], Items(all, c => $"{c.GetProperty("description").GetString()}|{c.GetProperty("isOverdue").GetBoolean()}"));
        Assert.Equal(["Ayer"], Items(overdue, c => c.GetProperty("description").GetString()!));
    }

    // [Int] Criterion 3: the player file gives the real balance and counts, null for VIEWER; the summary, what the academy has overdue.
    [Fact]
    public async Task The_player_file_and_the_academy_show_what_is_owed()
    {
        Assert.Equal($$"""{"overdue":0,"overdueGuardians":0,"today":"{{Date(_today)}}"}""", (await ReadAsync("charges/summary")).GetRawText());
        Guid uniform = await InsertChargeAsync(_player, 120000, "Uniforme", -3, "PARTIAL");
        await InsertPaymentAsync(_today, "CONFIRMED", (uniform, 40000));
        await InsertChargeAsync(_player, 70000, "Vencida", -1);
        await InsertChargeAsync(_player, 60000, "Por vencer", 4);
        await InsertChargeAsync(_sibling, 10000, "Vencida Tomás", -2);
        (Guid other, Guid otherGuardian) = await CreatePlayerAsync(_admin, _tenant, "Ana", "Luisa", 2);
        await InsertChargeAsync(other, 5000, "Vencida Ana", -2, guardian: otherGuardian);
        Guid viewer = await CreateMemberAsync(_tenant, "VIEWER");

        JsonElement balance = (await ReadAsync($"players/{_player}")).GetProperty("balance");
        JsonElement hidden = (await ReadAsync($"players/{_player}", viewer)).GetProperty("balance");
        JsonElement summary = await ReadAsync("charges/summary");

        Assert.Equal((210000m, 3, 150000m, 2), (balance.GetProperty("pending").GetDecimal(), balance.GetProperty("pendingCount").GetInt32(),
            balance.GetProperty("overdue").GetDecimal(), balance.GetProperty("overdueCount").GetInt32()));
        Assert.Equal(JsonValueKind.Null, hidden.ValueKind);
        Assert.Equal((165000m, 2), (summary.GetProperty("overdue").GetDecimal(), summary.GetProperty("overdueGuardians").GetInt32()));
    }

    // [Int] Criterion 4: guardians with something overdue, from the one who owes most, with a category per overdue charge and the oldest due date.
    [Fact]
    public async Task Overdue_guardians_go_from_the_one_who_owes_most()
    {
        await InsertChargeAsync(_player, 50000, "Octubre", -40);
        await InsertChargeAsync(_player, 50000, "Noviembre", -10);
        await InsertChargeAsync(_sibling, 80000, "Uniforme", -5, concept: _uniform);
        (Guid ana, Guid luisa) = await CreatePlayerAsync(_admin, _tenant, "Ana", "Luisa", 2);
        await InsertChargeAsync(ana, 90000, "Mensualidad", -3, guardian: luisa);
        (Guid leo, Guid pedro) = await CreatePlayerAsync(_admin, _tenant, "Leo", "Pedro", 3);
        await InsertChargeAsync(leo, 120000, "Mensualidad", -2, guardian: pedro);
        (Guid eva, Guid rosa) = await CreatePlayerAsync(_admin, _tenant, "Eva", "Rosa", 4);
        await InsertChargeAsync(eva, 500000, "Mensualidad", 3, guardian: rosa);

        JsonElement list = await ReadAsync("charges/overdue-by-guardian");
        JsonElement second = await ReadAsync("charges/overdue-by-guardian?page=2&pageSize=1");

        Assert.Equal(
            [$"María Gómez|180000|{Date(_today.AddDays(-40))}|Juan:MONTHLY_FEE,MONTHLY_FEE;Tomás:UNIFORM",
             $"Pedro Gómez|120000|{Date(_today.AddDays(-2))}|Leo:MONTHLY_FEE", $"Luisa Gómez|90000|{Date(_today.AddDays(-3))}|Ana:MONTHLY_FEE"],
            Items(list, Guardian));
        Assert.Equal((3, "Pedro Gómez"), (second.GetProperty("totalCount").GetInt32(), Assert.Single(Items(second, g => g.GetProperty("fullName").GetString()!))));
    }

    // [Int] Criterion 5: the payments of a day, latest first, with the reversed ones marked and out of the total.
    [Fact]
    public async Task Payments_are_listed_by_day()
    {
        Guid charge = await InsertChargeAsync(_player, 500000, "Mensualidad", 5, "PARTIAL");
        await InsertPaymentAsync(_today.AddDays(-1), "CONFIRMED", (charge, 1000));
        await InsertPaymentAsync(_today, "CONFIRMED", (charge, 10000));
        await InsertPaymentAsync(_today, "REVERSED", (charge, 20000));
        await InsertPaymentAsync(_today, "CONFIRMED", (charge, 30000));
        await InsertPaymentAsync(_today, "CONFIRMED", (charge, 40000));

        JsonElement list = await ReadAsync($"payments?paidOn={Date(_today)}");
        JsonElement summary = await ReadAsync($"payments/summary?paidOn={Date(_today)}");
        JsonElement empty = await ReadAsync($"payments/summary?paidOn={Date(_today.AddDays(1))}");

        Assert.Equal(
            ["RC-000005|María Gómez|40000|CASH|CONFIRMED|Mensualidad", "RC-000004|María Gómez|30000|CASH|CONFIRMED|Mensualidad",
             "RC-000003|María Gómez|20000|CASH|REVERSED|Mensualidad", "RC-000002|María Gómez|10000|CASH|CONFIRMED|Mensualidad"],
            Items(list, Payment));
        Assert.Equal("""{"total":80000.00,"count":3}""", summary.GetRawText());
        Assert.Equal("""{"total":0,"count":0}""", empty.GetRawText());
    }

    // [Int] Criterion 6: the payments of a player show what was applied to that player; those of a guardian, what they paid.
    [Fact]
    public async Task Payments_of_a_player_show_what_was_applied_to_them()
    {
        Guid juan = await InsertChargeAsync(_player, 80000, "Mensualidad Juan", 5, "PAID");
        Guid uniform = await InsertChargeAsync(_player, 20000, "Uniforme Juan", 6, "PAID");
        Guid tomas = await InsertChargeAsync(_sibling, 60000, "Mensualidad Tomás", 5, "PAID");
        await InsertPaymentAsync(_today, "CONFIRMED", (juan, 80000), (uniform, 20000), (tomas, 60000));
        (Guid ana, _) = await CreatePlayerAsync(_admin, _tenant, "Ana", "Luisa", 2);

        Assert.Equal(["RC-000001|María Gómez|100000|CASH|CONFIRMED|Mensualidad Juan,Uniforme Juan"], Items(await ReadAsync($"payments?playerId={_player}"), Payment));
        Assert.Equal(["RC-000001|María Gómez|60000|CASH|CONFIRMED|Mensualidad Tomás"], Items(await ReadAsync($"payments?playerId={_sibling}"), Payment));
        Assert.Equal(["RC-000001|María Gómez|160000|CASH|CONFIRMED|Mensualidad Juan,Mensualidad Tomás,Uniforme Juan"],
            Items(await ReadAsync($"payments?guardianId={_guardian}"), Payment));
        Assert.Equal(0, (await ReadAsync($"payments?playerId={ana}")).GetProperty("totalCount").GetInt32());
    }

    // [Int] Criterion 7: VIEWER gets 403, also in the view; people of another academy are 404 and none of its data shows.
    [Fact]
    public async Task Viewers_and_other_academies_see_nothing()
    {
        Guid viewer = await CreateMemberAsync(_tenant, "VIEWER");
        Guid charge = await InsertChargeAsync(_player, 80000, "Mensualidad", -1, "PARTIAL");
        await InsertPaymentAsync(_today, "CONFIRMED", (charge, 1000));
        Guid tenantB = await CreateTenantAsync();
        Guid adminB = await CreateMemberAsync(tenantB, "ADMIN");
        (Guid playerB, Guid guardianB) = await CreatePlayerAsync(adminB, tenantB, "Ana", "Luisa", 1);

        foreach (string path in (string[])["charges", "charges/summary", "charges/overdue-by-guardian", "payments", $"payments/summary?paidOn={Date(_today)}"])
        {
            await AssertProblemAsync(viewer, _tenant, path, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
            await AssertProblemAsync(_admin, tenantB, path, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        }

        foreach (string list in (string[])["charges", "payments"])
        {
            await AssertProblemAsync(_admin, _tenant, $"{list}?playerId={playerB}", HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
            await AssertProblemAsync(_admin, _tenant, $"{list}?guardianId={guardianB}", HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
            Assert.Equal(0, (await ReadAsync(list, adminB, tenantB)).GetProperty("totalCount").GetInt32());
        }

        Assert.Equal(0, (await ReadAsync("charges/overdue-by-guardian", adminB, tenantB)).GetProperty("totalCount").GetInt32());
        Assert.Equal((1L, 0L, 0L), (await CountBalancesAsync(_admin, _tenant), await CountBalancesAsync(viewer, _tenant), await CountBalancesAsync(adminB, tenantB)));
    }

    // [Int] HU-05.03, criterion 1: what the guardian answers for, by player; not the paid, the void or the charges of another guardian.
    [Fact]
    public async Task The_statement_groups_what_is_owed_by_player()
    {
        Guid uniform = await InsertChargeAsync(_player, 120000, "Uniforme", -3, "PARTIAL", _uniform);
        await InsertPaymentAsync(_today, "CONFIRMED", (uniform, 80000));
        await InsertChargeAsync(_player, 80000, "Mensualidad", 5);
        await InsertChargeAsync(_player, 50000, "Matrícula", -20, "PAID");
        await InsertChargeAsync(_player, 30000, "Torneo", -10, "VOID");
        await InsertChargeAsync(_sibling, 70000, "Mensualidad Tomás", 0);
        (_, Guid otherGuardian) = await CreatePlayerAsync(_admin, _tenant, "Ana", "Luisa", 2);
        await InsertChargeAsync(_player, 10000, "De otra acudiente", 1, guardian: otherGuardian);

        JsonElement statement = await ReadAsync($"guardians/{_guardian}/account-statement");

        Assert.Equal((_guardian, "María Gómez"), (statement.GetProperty("guardian").GetProperty("id").GetGuid(), statement.GetProperty("guardian").GetProperty("fullName").GetString()));
        Assert.Equal(
            [$"{_player}|Juan Pérez|Uniforme:120000:80000:40000:{Date(_today.AddDays(-3))}:True,Mensualidad:80000:0:80000:{Date(_today.AddDays(5))}:False",
             $"{_sibling}|Tomás Pérez|Mensualidad Tomás:70000:0:70000:{Date(_today)}:False"],
            StatementPlayers(statement));
    }

    // [Int] HU-05.03, criterion 2: the totals and the last five payments the guardian made, the reversed ones marked.
    [Fact]
    public async Task The_statement_has_totals_and_the_last_five_payments()
    {
        Guid overdue = await InsertChargeAsync(_player, 200000, "Octubre", -10, "PARTIAL");
        Guid pending = await InsertChargeAsync(_sibling, 170000, "Noviembre", 5, "PARTIAL");
        await InsertPaymentAsync(_today.AddDays(-6), "CONFIRMED", (overdue, 50000));
        await InsertPaymentAsync(_today.AddDays(-5), "REVERSED", (overdue, 99000));
        await InsertPaymentAsync(_today.AddDays(-4), "CONFIRMED", (overdue, 20000), (pending, 5000));
        await InsertPaymentAsync(_today.AddDays(-3), "CONFIRMED", (overdue, 10000));
        await InsertPaymentAsync(_today.AddDays(-2), "CONFIRMED", (pending, 3000));
        await InsertPaymentAsync(_today.AddDays(-1), "CONFIRMED", (pending, 2000));

        JsonElement statement = await ReadAsync($"guardians/{_guardian}/account-statement");

        JsonElement totals = statement.GetProperty("totals");
        Assert.Equal((280000m, 120000m), (totals.GetProperty("pending").GetDecimal(), totals.GetProperty("overdue").GetDecimal()));
        Assert.Equal(
            [$"{Date(_today.AddDays(-1))}|CASH|Noviembre|2000|CONFIRMED", $"{Date(_today.AddDays(-2))}|CASH|Noviembre|3000|CONFIRMED",
             $"{Date(_today.AddDays(-3))}|CASH|Octubre|10000|CONFIRMED", $"{Date(_today.AddDays(-4))}|CASH|Octubre,Noviembre|25000|CONFIRMED",
             $"{Date(_today.AddDays(-5))}|CASH|Octubre|99000|REVERSED"],
            statement.GetProperty("recentPayments").EnumerateArray().Select(StatementPayment));
    }

    // [Int] HU-05.03, criterion 3: nothing owed is an empty statement, not an error.
    [Fact]
    public async Task A_guardian_without_debt_gets_an_empty_statement()
    {
        JsonElement statement = await ReadAsync($"guardians/{_guardian}/account-statement");

        Assert.Equal("""{"pending":0,"overdue":0}""", statement.GetProperty("totals").GetRawText());
        Assert.Equal((0, 0), (statement.GetProperty("players").GetArrayLength(), statement.GetProperty("recentPayments").GetArrayLength()));
    }

    // [Int] HU-05.03, criterion 4: VIEWER gets 403; a guardian of another academy or a deleted one is 404.
    [Fact]
    public async Task The_statement_is_protected()
    {
        Guid viewer = await CreateMemberAsync(_tenant, "VIEWER");
        Guid tenantB = await CreateTenantAsync();
        Guid adminB = await CreateMemberAsync(tenantB, "ADMIN");
        (_, Guid guardianB) = await CreatePlayerAsync(adminB, tenantB, "Ana", "Luisa", 1);
        (_, Guid deleted) = await CreatePlayerAsync(_admin, _tenant, "Leo", "Pedro", 2);
        await _db.ExecuteAsync($"update public.guardians set deleted_at = now() where person_id = '{deleted}'");

        await AssertProblemAsync(viewer, _tenant, $"guardians/{_guardian}/account-statement", HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        await AssertProblemAsync(_admin, _tenant, $"guardians/{guardianB}/account-statement", HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        await AssertProblemAsync(_admin, tenantB, $"guardians/{guardianB}/account-statement", HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        await AssertProblemAsync(_admin, _tenant, $"guardians/{deleted}/account-statement", HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
    }

    // [Int] HU-05.09, criterion 9: the summary gives the day of the academy; at any hour, one of the two zones is on another day than UTC.
    [Fact]
    public async Task The_summary_gives_the_date_of_the_academy()
    {
        foreach (string zone in (string[])["Pacific/Kiritimati", "Pacific/Pago_Pago"])
        {
            await _db.ExecuteAsync($"update public.tenants set timezone = '{zone}' where id = '{_tenant}'");

            string? today = (await ReadAsync("charges/summary")).GetProperty("today").GetString();

            Assert.Equal(await _db.ScalarAsync<string>($"select to_char(now() at time zone '{zone}', 'YYYY-MM-DD')"), today);
        }
    }

    // [Int] HU-05.09, criterion 10: newest due date first when asked, also between pages; otherwise oldest first.
    [Fact]
    public async Task Charges_can_be_listed_newest_first()
    {
        await InsertChargeAsync(_player, 80000, "Noviembre", -10);
        await InsertChargeAsync(_player, 80000, "Enero", 30);
        await InsertChargeAsync(_player, 80000, "Diciembre", 5);

        Assert.Equal(["Enero", "Diciembre", "Noviembre"], await DescriptionsAsync("&newestFirst=true"));
        Assert.Equal(["Noviembre", "Diciembre", "Enero"], await DescriptionsAsync(""));

        async Task<string[]> DescriptionsAsync(string order) =>
            [.. Items(await ReadAsync($"charges?playerId={_player}&pageSize=2{order}"), Description),
             .. Items(await ReadAsync($"charges?playerId={_player}&pageSize=2&page=2{order}"), Description)];

        static string Description(JsonElement charge) => charge.GetProperty("description").GetString()!;
    }

    // [Int] HU-05.09, criterion 11: a charge keeps its responsible guardian when the player gets another primary one.
    [Fact]
    public async Task A_charge_says_who_is_responsible_for_it()
    {
        await InsertChargeAsync(_player, 80000, "Mensualidad", 5);
        (_, Guid luisa) = await CreatePlayerAsync(_admin, _tenant, "Ana", "Luisa", 2);
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(_admin));
        string guardians = $"/api/v1/tenants/{_tenant}/players/{_player}/guardians";
        using HttpResponseMessage linked = await client.PostAsJsonAsync(new Uri(guardians, UriKind.Relative), new JsonObject { ["existingGuardianId"] = luisa, ["relationship"] = "OTHER" });
        Assert.True(linked.IsSuccessStatusCode, await linked.Content.ReadAsStringAsync());
        using HttpResponseMessage primary = await client.PatchAsJsonAsync(new Uri($"{guardians}/{luisa}", UriKind.Relative), new JsonObject { ["isPrimary"] = true });
        Assert.True(primary.IsSuccessStatusCode, await primary.Content.ReadAsStringAsync());

        JsonElement charges = await ReadAsync($"charges?playerId={_player}");

        Assert.Equal([_guardian.ToString()], Items(charges, c => c.GetProperty("responsibleGuardianId").GetString()!));
    }

    // [Int] Contract: one person per list, known statuses and a day for the summary.
    [Theory]
    [InlineData("charges?playerId={0}&guardianId={0}")]
    [InlineData("payments?playerId={0}&guardianId={0}")]
    [InlineData("charges?status=OTHER")]
    [InlineData("payments/summary")]
    public Task Invalid_filters_are_rejected(string path) =>
        AssertProblemAsync(_admin, _tenant, string.Format(CultureInfo.InvariantCulture, path, _player), HttpStatusCode.BadRequest, "VALIDATION_ERROR");

    private static string Date(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string[] Items(JsonElement list, Func<JsonElement, string> text) => [.. list.GetProperty("items").EnumerateArray().Select(text)];

    private static string[] Charges(JsonElement list) => Items(list, c =>
        $"{c.GetProperty("description").GetString()}|{c.GetProperty("amount").GetDecimal():0}|{c.GetProperty("paid").GetDecimal():0}|{c.GetProperty("balance").GetDecimal():0}|{c.GetProperty("paidOn").GetString()}|{c.GetProperty("status").GetString()}");

    private static string Payment(JsonElement p) =>
        $"{p.GetProperty("receiptCode").GetString()}|{p.GetProperty("payerName").GetString()}|{p.GetProperty("amount").GetDecimal():0}|{p.GetProperty("method").GetString()}|{p.GetProperty("status").GetString()}|{Joined(p.GetProperty("concepts"))}";

    private static string Guardian(JsonElement g) =>
        $"{g.GetProperty("fullName").GetString()}|{g.GetProperty("overdue").GetDecimal():0}|{g.GetProperty("oldestDueDate").GetString()}|"
        + string.Join(';', g.GetProperty("players").EnumerateArray().Select(p => $"{p.GetProperty("firstName").GetString()}:{Joined(p.GetProperty("categories"))}"));

    private static string[] StatementPlayers(JsonElement statement) => [.. statement.GetProperty("players").EnumerateArray().Select(p =>
        $"{p.GetProperty("playerId").GetGuid()}|{p.GetProperty("fullName").GetString()}|{string.Join(',', p.GetProperty("charges").EnumerateArray().Select(StatementCharge))}")];

    private static string StatementCharge(JsonElement c) =>
        $"{c.GetProperty("description").GetString()}:{c.GetProperty("amount").GetDecimal():0}:{c.GetProperty("paid").GetDecimal():0}:{c.GetProperty("balance").GetDecimal():0}:{c.GetProperty("dueDate").GetString()}:{c.GetProperty("isOverdue").GetBoolean()}";

    private static string StatementPayment(JsonElement p) =>
        $"{p.GetProperty("paidOn").GetString()}|{p.GetProperty("method").GetString()}|{Joined(p.GetProperty("concepts"))}|{p.GetProperty("amount").GetDecimal():0}|{p.GetProperty("status").GetString()}";

    private static string Joined(JsonElement texts) => string.Join(',', texts.EnumerateArray().Select(t => t.GetString()));

    private async Task<HttpResponseMessage> GetAsync(Guid user, Guid tenant, string path)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        return await client.GetAsync(new Uri($"/api/v1/tenants/{tenant}/{path}", UriKind.Relative));
    }

    private async Task<JsonElement> ReadAsync(string path, Guid? user = null, Guid? tenant = null)
    {
        using HttpResponseMessage response = await GetAsync(user ?? _admin, tenant ?? _tenant, path);
        string text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.OK, text + string.Join('\n', _factory.ServerErrors));
        return JsonSerializer.Deserialize<JsonElement>(text);
    }

    private async Task AssertProblemAsync(Guid user, Guid tenant, string path, HttpStatusCode status, string code)
    {
        using HttpResponseMessage response = await GetAsync(user, tenant, path);
        string text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == status, $"{path}: {text}");
        Assert.Equal(code, JsonSerializer.Deserialize<JsonElement>(text).GetProperty("code").GetString());
    }

    private async Task<Guid> InsertChargeAsync(Guid player, decimal amount, string description, int dueInDays, string status = "PENDING", Guid? concept = null, Guid? guardian = null)
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"""
            insert into public.charges (id, tenant_id, player_id, concept_id, responsible_guardian_id, description, amount, due_date, status, void_reason)
            values ('{id}', '{_tenant}', '{player}', '{concept ?? _monthlyFee}', '{guardian ?? _guardian}', '{description}', {amount.ToString(CultureInfo.InvariantCulture)},
              '{Date(_today.AddDays(dueInDays))}', '{status}', {(status == "VOID" ? "'Error'" : "null")})
            """);
        return id;
    }

    // Written in the database: reversing through the API arrives with HU-05.04. Each payment is a minute after the one before.
    private async Task InsertPaymentAsync(DateOnly paidOn, string status, params (Guid Charge, decimal Amount)[] allocations)
    {
        var id = Guid.CreateVersion7();
        int receipt = ++_receipts;
        string amount = allocations.Sum(a => a.Amount).ToString(CultureInfo.InvariantCulture);
        await _db.ExecuteAsync($"""
            insert into public.payments (id, tenant_id, payer_guardian_id, amount, method, paid_on, status, receipt_number, registered_by_member_id, pending_after, idempotency_key, request_hash, created_at)
            select '{id}', '{_tenant}', '{_guardian}', {amount}, 'CASH', '{Date(paidOn)}', '{status}', {receipt}, m.id, 0, '{id}', 'x', now() + interval '{receipt} minutes'
            from public.tenant_members m where m.tenant_id = '{_tenant}' and m.user_id = '{_admin}'
            """);
        foreach ((Guid charge, decimal applied) in allocations)
        {
            await _db.ExecuteAsync($"""
                insert into public.payment_allocations (id, tenant_id, payment_id, charge_id, amount, balance_after)
                values ('{Guid.CreateVersion7()}', '{_tenant}', '{id}', '{charge}', {applied.ToString(CultureInfo.InvariantCulture)}, 0)
                """);
        }
    }

    private async Task<Guid> InsertConceptAsync(Guid tenant, string category)
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"""
            insert into public.billing_concepts (id, tenant_id, code, name, category, billing_period, default_price)
            values ('{id}', '{tenant}', '{category}', '{category}', '{category}', 'ONCE', 0)
            """);
        return id;
    }

    private async Task<(Guid Player, Guid Guardian)> CreatePlayerAsync(Guid user, Guid tenant, string firstName, string guardianName, int family)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        using HttpResponseMessage response = await client.PostAsJsonAsync(new Uri($"/api/v1/tenants/{tenant}/players", UriKind.Relative), new JsonObject
        {
            ["player"] = new JsonObject { ["firstName"] = firstName, ["lastName"] = "Pérez", ["documentType"] = "TI", ["documentNumber"] = $"{Random.Shared.Next(1000000, 9999999)}", ["birthDate"] = "2016-05-14" },
            ["guardian"] = new JsonObject { ["firstName"] = guardianName, ["lastName"] = "Gómez", ["documentType"] = "CC", ["documentNumber"] = $"200000{family}", ["phone"] = $"+57310123456{family}" },
            ["relationship"] = "MOTHER",
        });
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return (body.GetProperty("playerId").GetGuid(), body.GetProperty("guardianId").GetGuid());
    }

    private async Task<Guid> CreateTenantAsync()
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"insert into public.tenants (id, name, slug, business_type, status, timezone) values ('{id}', 'Club', 't-{id:N}', 'ACADEMY', 'ACTIVE', 'Pacific/Kiritimati')");
        return id;
    }

    private async Task<Guid> CreateMemberAsync(Guid tenant, string role)
    {
        var user = Guid.CreateVersion7();
        await _db.ExecuteAsync($"""
            insert into auth.users (id, email) values ('{user}', '{user:N}@charges.test');
            insert into public.tenant_members (id, tenant_id, user_id, role, status) values ('{Guid.CreateVersion7()}', '{tenant}', '{user}', '{role}', 'ACTIVE');
            """);
        return user;
    }

    // As app_api, straight to the view: the RLS of its tables must apply (security_invoker).
    private Task<long> CountBalancesAsync(Guid user, Guid tenant) => _db.ScalarAsync<long>(
        $"set request.jwt.claims = '{{\"sub\":\"{user}\"}}'; set request.jwt.claim.sub = '{user}'; set app.tenant_id = '{tenant}'; select count(*) from public.v_charge_balances",
        _db.AppApiConnectionString);
}
