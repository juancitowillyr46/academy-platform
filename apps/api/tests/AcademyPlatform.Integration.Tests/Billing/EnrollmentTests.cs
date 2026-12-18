using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using AcademyPlatform.Api.Migrations;
using AcademyPlatform.Integration.Tests.Tenancy;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Npgsql;

namespace AcademyPlatform.Integration.Tests.Billing;

/// <summary>HU-04.03 and HU-04.09 to HU-04.11: enrollments and their charges, through the API and directly in the database as <c>app_api</c>.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class EnrollmentTests : IAsyncLifetime, IDisposable
{
    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private Guid _tenant;
    private Guid _admin;
    private Guid _staff;
    private Guid _monthly;
    private Guid _fee;
    private Guid _uniform;
    private Guid _player;
    private Guid _guardian;
    private DateOnly _today;

    public EnrollmentTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _db = db;
        _factory = new TenantApiFactory(db.AppApiConnectionString);
    }

    public async Task InitializeAsync()
    {
        _tenant = await CreateTenantAsync();
        _admin = await CreateMemberAsync(_tenant, "ADMIN");
        _staff = await CreateMemberAsync(_tenant, "STAFF");
        _monthly = await CreateConceptAsync(_admin, _tenant, "Mensualidad", "MONTHLY", 80000);
        _fee = await CreateConceptAsync(_admin, _tenant, "Matrícula", "ONCE", 50000);
        _uniform = await CreateConceptAsync(_admin, _tenant, "Uniforme", "ONCE", 120000);
        (_player, _guardian) = await CreatePlayerAsync(_admin, _tenant, "1000001", "2000001");
        _today = DateOnly.Parse(
            await _db.ScalarAsync<string>($"select to_char(now() at time zone timezone, 'YYYY-MM-DD') from public.tenants where id = '{_tenant}'") ?? "",
            CultureInfo.InvariantCulture);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose() => _factory.Dispose();

    // [Int] Criteria 1 and 13: monthly concepts become items with their first charge, the rest one charge each, all of the primary guardian.
    [Fact]
    public async Task Enrolls_with_a_package()
    {
        Guid package = await CreatePackageAsync("Promo enero", Item(_monthly, 60000, promoMonths: 3), Item(_fee), Item(_uniform, 100000, quantity: 2));

        JsonElement body = await CreatedAsync(_staff, Enrollment(_player, package));

        Assert.Equal((_player, "ACTIVE", "Promo enero", 5), (body.GetProperty("playerId").GetGuid(), body.GetProperty("status").GetString(),
            body.GetProperty("packageName").GetString(), body.GetProperty("billingDay").GetInt32()));
        JsonElement item = Assert.Single(body.GetProperty("recurringItems").EnumerateArray());
        Assert.Equal((60000m, 80000m, Period(_today.AddMonths(2))), (item.GetProperty("price").GetDecimal(), item.GetProperty("regularPrice").GetDecimal(),
            item.GetProperty("promoUntilPeriod").GetString()));
        Assert.Equal([50000m, 60000m, 200000m], Amounts(body).Order());
        Assert.All(body.GetProperty("charges").EnumerateArray(), c => Assert.Equal(("PENDING", Date(_today)), (c.GetProperty("status").GetString(), c.GetProperty("dueDate").GetString())));
        Assert.Equal(3, await CountAsync($"charges where tenant_id = '{_tenant}' and player_id = '{_player}' and responsible_guardian_id = '{_guardian}' and created_by = '{_staff}'"));
        Assert.Equal(1, await CountAsync($"charges where tenant_id = '{_tenant}' and enrollment_item_id is not null and period = '{Period(_today)}'"));
        Assert.Equal(1, await CountAsync($"enrollment_items where tenant_id = '{_tenant}' and discount_reason = 'Promo enero'"));
        Assert.Equal(5, await CountAsync($"audit_logs where tenant_id = '{_tenant}' and user_id = '{_staff}' and action = 'CREATE'"));
        Assert.Equal(body.GetRawText(), (await ReadAsync(_staff, _player)).GetRawText());
    }

    // [Int] HU-04.12 criterion 1: the names of every concept, once each and without what was voided.
    [Fact]
    public async Task The_enrollment_names_its_concepts()
    {
        Guid package = await CreatePackageAsync("Promo", Item(_monthly), Item(_fee), Item(_uniform, quantity: 2));
        JsonElement body = await CreatedAsync(_admin, Enrollment(_player, package));
        Assert.Equal(["Matrícula", "Mensualidad", "Uniforme"], Concepts(body));

        using HttpResponseMessage removed = await SendAsync(_admin, HttpMethod.Post, RemoveUrl(_tenant, body.GetProperty("id").GetGuid()), Reason("Error"));
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Empty(Concepts(await ReadAsync(_admin, _player)));
    }

    private static string[] Concepts(JsonElement enrollment) => [.. enrollment.GetProperty("concepts").EnumerateArray().Select(c => c.GetString()!)];

    // [Int] Criteria 2, 3 and 5: loose concepts at the list price; a free one is born paid; a later start is the first period and the due date.
    [Fact]
    public async Task Enrolls_with_loose_concepts()
    {
        Guid free = await CreateConceptAsync(_admin, _tenant, "Carné", "ONCE", 0);
        DateOnly start = _today.AddDays(40);

        JsonElement body = await CreatedAsync(_admin, Enrollment(_player, null, start, 28, _monthly, free));

        Assert.Equal(["0|PAID", "80000|PENDING"], body.GetProperty("charges").EnumerateArray()
            .Select(c => $"{c.GetProperty("amount").GetDecimal():0}|{c.GetProperty("status").GetString()}").Order());
        Assert.All(body.GetProperty("charges").EnumerateArray(), c => Assert.Equal(Date(start), c.GetProperty("dueDate").GetString()));
        Assert.Equal(1, await CountAsync($"enrollment_items where tenant_id = '{_tenant}' and start_period = '{Period(start)}' and regular_price is null and discount_reason is null"));
        Assert.Equal(JsonValueKind.Null, body.GetProperty("packageId").ValueKind);
    }

    // [Int] Criterion 6: enrolled without charges, then assigned once, with the date and day sent.
    [Fact]
    public async Task Charges_can_be_assigned_later()
    {
        JsonElement body = await CreatedAsync(_staff, Enrollment(_player, null));
        Assert.Empty(body.GetProperty("charges").EnumerateArray());
        Guid id = body.GetProperty("id").GetGuid();

        using HttpResponseMessage empty = await SendAsync(_staff, HttpMethod.Post, AssignUrl(_tenant, id), Choice(null, _today, 5));
        await AssertFieldAsync(empty, "items");
        using HttpResponseMessage assigned = await SendAsync(_staff, HttpMethod.Post, AssignUrl(_tenant, id), Choice(null, _today.AddDays(3), 12, _monthly));
        string text = await assigned.Content.ReadAsStringAsync();
        Assert.True(assigned.StatusCode == HttpStatusCode.OK, text);
        JsonElement after = JsonSerializer.Deserialize<JsonElement>(text);
        Assert.Equal((12, Date(_today.AddDays(3)), 1), (after.GetProperty("billingDay").GetInt32(), after.GetProperty("startDate").GetString(), after.GetProperty("charges").GetArrayLength()));

        using HttpResponseMessage again = await SendAsync(_staff, HttpMethod.Post, AssignUrl(_tenant, id), Choice(null, _today, 5, _fee));
        await AssertProblemAsync(again, HttpStatusCode.Conflict, "ENROLLMENT_HAS_CHARGES");
        Assert.Equal(1, await CountAsync($"charges where tenant_id = '{_tenant}'"));
    }

    // [Int] Criteria 3 and 9: nothing is saved with a wrong date, day, choice or concept. FIRST is day 1 of the month.
    [Theory]
    [InlineData(-1, 5, "startDate")]
    [InlineData(90, 5, "startDate")]
    [InlineData(0, 0, "billingDay")]
    [InlineData(0, 29, "billingDay")]
    public async Task A_wrong_date_or_day_is_rejected(int days, int billingDay, string field)
    {
        DateOnly start = days < 0 ? new DateOnly(_today.Year, _today.Month, 1).AddDays(days) : _today.AddDays(days);

        using HttpResponseMessage response = await SendAsync(_admin, HttpMethod.Post, Url(_tenant), Enrollment(_player, null, start, billingDay, _monthly));

        await AssertFieldAsync(response, field);
        Assert.Equal(0, await CountAsync($"enrollments where tenant_id = '{_tenant}'"));
    }

    // [Int] Criteria 9: an unavailable package, an inactive concept or both choices at once; nothing is saved.
    [Fact]
    public async Task An_unavailable_choice_is_rejected()
    {
        Guid inactive = await CreatePackageAsync("Inactivo", Item(_monthly));
        Guid expired = await CreatePackageAsync("Vencido", Item(_monthly));
        Guid withInactive = await CreatePackageAsync("Con uniforme", Item(_uniform));
        await _db.ExecuteAsync($"update public.enrollment_packages set is_active = false where id = '{inactive}'");
        await _db.ExecuteAsync($"update public.enrollment_packages set valid_to = '2000-01-01' where id = '{expired}'");
        await _db.ExecuteAsync($"update public.billing_concepts set is_active = false where id = '{_uniform}'");

        foreach (Guid package in (Guid[])[inactive, expired, withInactive])
        {
            using HttpResponseMessage response = await SendAsync(_admin, HttpMethod.Post, Url(_tenant), Enrollment(_player, package));
            await AssertProblemAsync(response, HttpStatusCode.Conflict, "PACKAGE_NOT_AVAILABLE");
        }

        using HttpResponseMessage concept = await SendAsync(_admin, HttpMethod.Post, Url(_tenant), Enrollment(_player, null, _today, 5, _monthly, _uniform));
        await AssertFieldAsync(concept, "items[1].conceptId");
        using HttpResponseMessage both = await SendAsync(_admin, HttpMethod.Post, Url(_tenant), Enrollment(_player, inactive, _today, 5, _monthly));
        await AssertFieldAsync(both, "items");
        Assert.Equal(0, await CountAsync($"enrollments where tenant_id = '{_tenant}'"));
        Assert.Equal(0, await CountAsync($"charges where tenant_id = '{_tenant}'"));
    }

    // [Int] Criterion 7: only an active player is enrolled or charged.
    [Theory]
    [InlineData("INACTIVE")]
    [InlineData("GRADUATED")]
    public async Task A_player_who_is_not_active_is_rejected(string status)
    {
        (Guid other, _) = await CreatePlayerAsync(_admin, _tenant, "1000002", "2000001");
        Guid id = (await CreatedAsync(_admin, Enrollment(other, null))).GetProperty("id").GetGuid();
        foreach (Guid player in (Guid[])[_player, other])
        {
            using HttpResponseMessage changed = await SendAsync(_admin, HttpMethod.Patch, PlayerUrl(_tenant, player), new JsonObject { ["status"] = status });
            Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        }

        using HttpResponseMessage enroll = await SendAsync(_admin, HttpMethod.Post, Url(_tenant), Enrollment(_player, null));
        await AssertProblemAsync(enroll, HttpStatusCode.Conflict, "PLAYER_NOT_ACTIVE");
        using HttpResponseMessage assign = await SendAsync(_admin, HttpMethod.Post, AssignUrl(_tenant, id), Choice(null, _today, 5, _monthly));
        await AssertProblemAsync(assign, HttpStatusCode.Conflict, "PLAYER_NOT_ACTIVE");
        Assert.Equal(0, await CountAsync($"charges where tenant_id = '{_tenant}'"));
    }

    // [Int] Criterion 8: one enrollment, also when the requests arrive at once.
    [Fact]
    public async Task A_player_has_one_enrollment()
    {
        HttpResponseMessage[] responses = await Task.WhenAll(Enumerable.Range(0, 4)
            .Select(_ => SendAsync(_admin, HttpMethod.Post, Url(_tenant), Enrollment(_player, null, _today, 5, _monthly))));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Created);
        foreach (HttpResponseMessage response in responses.Where(r => r.StatusCode != HttpStatusCode.Created))
        {
            await AssertProblemAsync(response, HttpStatusCode.Conflict, "PLAYER_ALREADY_ENROLLED");
        }

        using HttpResponseMessage later = await SendAsync(_admin, HttpMethod.Post, Url(_tenant), Enrollment(_player, null));
        await AssertProblemAsync(later, HttpStatusCode.Conflict, "PLAYER_ALREADY_ENROLLED");
        Assert.Equal(1, await CountAsync($"enrollments where tenant_id = '{_tenant}'"));
        Assert.Equal(1, await CountAsync($"charges where tenant_id = '{_tenant}'"));
        foreach (HttpResponseMessage response in responses)
        {
            response.Dispose();
        }
    }

    // [Int] Criteria 4 and 10: what was agreed stays when the package, the list price or the primary guardian change.
    [Fact]
    public async Task Charges_keep_their_prices_and_responsible()
    {
        Guid package = await CreatePackageAsync("Promo", Item(_monthly, 60000), Item(_fee));
        string before = (await CreatedAsync(_admin, Enrollment(_player, package))).GetRawText();
        Guid father = await LinkAsync(_player, "2000002");

        using HttpResponseMessage primary = await SendAsync(_admin, HttpMethod.Patch, $"{PlayerUrl(_tenant, _player)}/guardians/{father}", new JsonObject { ["isPrimary"] = true });
        Assert.Equal(HttpStatusCode.OK, primary.StatusCode);
        using HttpResponseMessage price = await SendAsync(_admin, HttpMethod.Patch, ConceptUrl(_tenant, _fee), new JsonObject { ["defaultPrice"] = 1 });
        Assert.Equal(HttpStatusCode.OK, price.StatusCode);
        using HttpResponseMessage replaced = await SendAsync(_admin, HttpMethod.Patch, PackageUrl(_tenant, package),
            new JsonObject { ["name"] = "Promo", ["items"] = new JsonArray(Item(_monthly, 1)) });
        Assert.Equal(HttpStatusCode.OK, replaced.StatusCode);

        Assert.Equal(before, (await ReadAsync(_admin, _player)).GetRawText());
        Assert.Equal(2, await CountAsync($"charges where tenant_id = '{_tenant}' and responsible_guardian_id = '{_guardian}'"));
    }

    // [Int] Criterion 11: with charges nobody is deleted; without them the player goes and the enrollment ends.
    [Fact]
    public async Task Players_and_guardians_with_charges_are_not_deleted()
    {
        await CreatedAsync(_admin, Enrollment(_player, null, _today, 5, _fee));
        Guid father = await LinkAsync(_player, "2000002");
        using HttpResponseMessage primary = await SendAsync(_admin, HttpMethod.Patch, $"{PlayerUrl(_tenant, _player)}/guardians/{father}", new JsonObject { ["isPrimary"] = true });
        Assert.Equal(HttpStatusCode.OK, primary.StatusCode);

        using HttpResponseMessage player = await SendAsync(_admin, HttpMethod.Delete, PlayerUrl(_tenant, _player));
        await AssertProblemAsync(player, HttpStatusCode.Conflict, "PLAYER_IN_USE");
        using HttpResponseMessage unlinked = await SendAsync(_admin, HttpMethod.Delete, $"{PlayerUrl(_tenant, _player)}/guardians/{_guardian}");
        Assert.Equal(HttpStatusCode.NoContent, unlinked.StatusCode);
        using HttpResponseMessage guardian = await SendAsync(_admin, HttpMethod.Delete, $"/api/v1/tenants/{_tenant}/guardians/{_guardian}");
        await AssertProblemAsync(guardian, HttpStatusCode.Conflict, "GUARDIAN_IN_USE");
        Assert.Equal(0, await CountAsync($"people where tenant_id = '{_tenant}' and deleted_at is not null"));

        (Guid other, _) = await CreatePlayerAsync(_admin, _tenant, "1000002", "2000003");
        await CreatedAsync(_admin, Enrollment(other, null));
        using HttpResponseMessage free = await SendAsync(_admin, HttpMethod.Delete, PlayerUrl(_tenant, other));

        Assert.Equal(HttpStatusCode.NoContent, free.StatusCode);
        Assert.Equal(1, await CountAsync($"enrollments where player_id = '{other}' and status = 'ENDED' and end_date = '{Date(_today)}'"));
        using HttpResponseMessage gone = await SendAsync(_admin, HttpMethod.Get, EnrollmentUrl(_tenant, other));
        await AssertProblemAsync(gone, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
    }

    // [Int] Criterion 11: a guardian left without players who still answers for a charge is not deleted with the player.
    [Fact]
    public async Task A_responsible_guardian_is_kept_when_their_last_player_is_deleted()
    {
        await CreatedAsync(_admin, Enrollment(_player, null, _today, 5, _fee));
        (Guid sibling, _) = await CreatePlayerAsync(_admin, _tenant, "1000002", "2000001");
        Guid father = await LinkAsync(_player, "2000002");
        using HttpResponseMessage primary = await SendAsync(_admin, HttpMethod.Patch, $"{PlayerUrl(_tenant, _player)}/guardians/{father}", new JsonObject { ["isPrimary"] = true });
        Assert.Equal(HttpStatusCode.OK, primary.StatusCode);
        using HttpResponseMessage unlinked = await SendAsync(_admin, HttpMethod.Delete, $"{PlayerUrl(_tenant, _player)}/guardians/{_guardian}");
        Assert.Equal(HttpStatusCode.NoContent, unlinked.StatusCode);

        using HttpResponseMessage deleted = await SendAsync(_admin, HttpMethod.Delete, PlayerUrl(_tenant, sibling));

        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(1, await CountAsync($"people where id = '{_guardian}' and deleted_at is null"));
    }

    // [Int] Criterion 12: a charged concept is not deleted nor changes its period.
    [Fact]
    public async Task A_charged_concept_is_protected()
    {
        await CreatedAsync(_admin, Enrollment(_player, null, _today, 5, _monthly, _fee));

        foreach ((Guid concept, string period) in ((Guid, string)[])[(_monthly, "ONCE"), (_fee, "MONTHLY")])
        {
            using HttpResponseMessage delete = await SendAsync(_admin, HttpMethod.Delete, ConceptUrl(_tenant, concept));
            await AssertProblemAsync(delete, HttpStatusCode.Conflict, "CONCEPT_IN_USE");
            using HttpResponseMessage change = await SendAsync(_admin, HttpMethod.Patch, ConceptUrl(_tenant, concept), new JsonObject { ["billingPeriod"] = period });
            await AssertProblemAsync(change, HttpStatusCode.Conflict, "CONCEPT_IN_USE");
        }

        using HttpResponseMessage unused = await SendAsync(_admin, HttpMethod.Delete, ConceptUrl(_tenant, _uniform));
        Assert.Equal(HttpStatusCode.NoContent, unused.StatusCode);
    }

    // [Int] Criterion 13: VIEWER neither reads nor writes, through the API or the database; a player without enrollment is 404.
    [Fact]
    public async Task Viewers_see_no_enrollment()
    {
        Guid viewer = await CreateMemberAsync(_tenant, "VIEWER");
        using HttpResponseMessage none = await SendAsync(_staff, HttpMethod.Get, EnrollmentUrl(_tenant, _player));
        await AssertProblemAsync(none, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        Guid id = (await CreatedAsync(_admin, Enrollment(_player, null, _today, 5, _monthly))).GetProperty("id").GetGuid();

        foreach ((HttpMethod method, string url, JsonObject? body) in ((HttpMethod, string, JsonObject?)[])
            [(HttpMethod.Get, EnrollmentUrl(_tenant, _player), null), (HttpMethod.Post, Url(_tenant), Enrollment(_player, null)),
             (HttpMethod.Post, AssignUrl(_tenant, id), Choice(null, _today, 5, _fee))])
        {
            using HttpResponseMessage response = await SendAsync(viewer, method, url, body);
            await AssertProblemAsync(response, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        }

        foreach (string table in (string[])["enrollments", "enrollment_items", "charges"])
        {
            Assert.Equal(0, await SqlAsync(viewer, _tenant, $"select count(*) from public.{table}"));
            Assert.Equal(1, await SqlAsync(_staff, _tenant, $"select count(*) from public.{table}"));
            Assert.Equal(0, await SqlAsync(viewer, _tenant, Touch(table, _tenant)));
        }

        // STAFF assigns charges but does not change the items; it updates charges when paying (HU-05.01), never voids them.
        Assert.Equal(1, await SqlAsync(_staff, _tenant, Touch("enrollments", _tenant)));
        Assert.Equal(0, await SqlAsync(_staff, _tenant, Touch("enrollment_items", _tenant)));
        Assert.Equal(1, await SqlAsync(_staff, _tenant, Touch("charges", _tenant)));
    }

    // [Int] Criterion 14: A cannot read or write B's enrollments nor use its players, packages or concepts, through the API or the database.
    [Fact]
    public async Task Another_academy_is_isolated()
    {
        Guid tenantB = await CreateTenantAsync();
        Guid adminB = await CreateMemberAsync(tenantB, "ADMIN");
        Guid conceptB = await CreateConceptAsync(adminB, tenantB, "Torneo", "ONCE", 1000);
        (Guid playerB, Guid guardianB) = await CreatePlayerAsync(adminB, tenantB, "3000001", "4000001");
        using HttpResponseMessage packaged = await SendAsync(adminB, HttpMethod.Post, $"/api/v1/tenants/{tenantB}/enrollment-packages",
            new JsonObject { ["name"] = "De B", ["items"] = new JsonArray(Item(conceptB)) });
        Guid packageB = (await packaged.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        using HttpResponseMessage enrolled = await SendAsync(adminB, HttpMethod.Post, Url(tenantB), Enrollment(playerB, null, _today, 5, conceptB));
        Guid enrollmentB = (await enrolled.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();

        foreach ((HttpMethod method, string url, JsonObject? body) in ((HttpMethod, string, JsonObject?)[])
        [
            (HttpMethod.Get, EnrollmentUrl(tenantB, playerB), null),
            (HttpMethod.Get, EnrollmentUrl(_tenant, playerB), null),
            (HttpMethod.Post, Url(tenantB), Enrollment(playerB, null)),
            (HttpMethod.Post, Url(_tenant), Enrollment(playerB, null)),
            (HttpMethod.Post, Url(_tenant), Enrollment(_player, packageB)),
            (HttpMethod.Post, AssignUrl(tenantB, enrollmentB), Choice(null, _today, 5, _fee)),
            (HttpMethod.Post, AssignUrl(_tenant, enrollmentB), Choice(null, _today, 5, _fee)),
        ])
        {
            using HttpResponseMessage response = await SendAsync(_admin, method, url, body);
            await AssertProblemAsync(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        }

        using HttpResponseMessage concept = await SendAsync(_admin, HttpMethod.Post, Url(_tenant), Enrollment(_player, null, _today, 5, conceptB));
        await AssertFieldAsync(concept, "items[0].conceptId");

        Guid idA = (await CreatedAsync(_admin, Enrollment(_player, null))).GetProperty("id").GetGuid();
        foreach (Guid tenant in (Guid[])[_tenant, tenantB])
        {
            foreach (string table in (string[])["enrollments", "enrollment_items", "charges"])
            {
                Assert.Equal(0, await SqlAsync(_admin, tenant, $"select count(*) from public.{table} where tenant_id = '{tenantB}'"));
                Assert.Equal(0, await SqlAsync(_admin, tenant, Touch(table, tenantB)));
            }

            await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(_admin, tenant, InsertCharge(tenantB, playerB, conceptB, guardianB)));
        }

        // The composite keys keep a charge of A away from B's player, guardian, concept and enrollment.
        Assert.Equal("23503", await SqlStateAsync(InsertCharge(_tenant, playerB, _fee, _guardian)));
        Assert.Equal("23503", await SqlStateAsync(InsertCharge(_tenant, _player, conceptB, _guardian)));
        Assert.Equal("23503", await SqlStateAsync(InsertCharge(_tenant, _player, _fee, guardianB)));
        Assert.Equal("23503", await SqlStateAsync(InsertCharge(_tenant, _player, _fee, _guardian, enrollmentB)));
        Assert.Equal(1, await SqlAsync(_admin, _tenant, InsertCharge(_tenant, _player, _fee, _guardian, idA)));
        Assert.Equal(1, await CountAsync($"charges where tenant_id = '{tenantB}'"));
    }

    // [Int] The database keeps a charge as it was born and never deletes a financial record.
    [Fact]
    public async Task A_charge_is_not_rewritten_nor_deleted()
    {
        await CreatedAsync(_admin, Enrollment(_player, null, _today, 5, _monthly));

        foreach (string set in (string[])["amount = 1", "due_date = due_date + 1", "description = 'x'", "period = '2000-01'", $"concept_id = '{_fee}'", "enrollment_id = null"])
        {
            Assert.Equal("AP005", await SqlStateAsync($"with u as (update public.charges set {set} where tenant_id = '{_tenant}' returning 1) select count(*) from u"));
        }

        foreach (string table in (string[])["charges", "enrollment_items", "enrollments"])
        {
            Assert.Equal("42501", await SqlStateAsync($"with d as (delete from public.{table} where tenant_id = '{_tenant}' returning 1) select count(*) from d"));
        }

        Assert.Equal(1, await SqlAsync(_admin, _tenant, $"with u as (update public.charges set status = 'VOID', void_reason = 'x' where tenant_id = '{_tenant}' returning 1) select count(*) from u"));
    }

    // [Int] HU-04.09, criteria 1, 4 and 8: everything is voided with the reason, nothing is deleted, other charges stay and others are assigned.
    [Fact]
    public async Task Removes_the_charges_and_assigns_others()
    {
        Guid package = await CreatePackageAsync("Equivocado", Item(_monthly), Item(_fee));
        Guid id = (await CreatedAsync(_staff, Enrollment(_player, package))).GetProperty("id").GetGuid();
        await SqlAsync(_admin, _tenant, InsertCharge(_tenant, _player, _uniform, _guardian));

        using HttpResponseMessage removed = await SendAsync(_admin, HttpMethod.Post, RemoveUrl(_tenant, id), Reason("  Paquete equivocado  "));

        string text = await removed.Content.ReadAsStringAsync();
        Assert.True(removed.StatusCode == HttpStatusCode.OK, text);
        JsonElement body = JsonSerializer.Deserialize<JsonElement>(text);
        Assert.Equal(("ACTIVE", Date(_today), 5, JsonValueKind.Null, 0, 0), (body.GetProperty("status").GetString(), body.GetProperty("startDate").GetString(),
            body.GetProperty("billingDay").GetInt32(), body.GetProperty("packageId").ValueKind,
            body.GetProperty("recurringItems").GetArrayLength(), body.GetProperty("charges").GetArrayLength()));
        Assert.Equal(2, await CountAsync($"charges where enrollment_id = '{id}' and status = 'VOID' and void_reason = 'Paquete equivocado' and updated_by = '{_admin}'"));
        Assert.Equal(1, await CountAsync($"enrollment_items where enrollment_id = '{id}' and voided_at is not null"));
        Assert.Equal(1, await CountAsync($"charges where tenant_id = '{_tenant}' and enrollment_id is null and status = 'PENDING'"));
        string logs = $"audit_logs where tenant_id = '{_tenant}' and user_id = '{_admin}' and action = 'UPDATE' and created_at is not null";
        Assert.Equal(2, await CountAsync($"{logs} and entity = 'charges' and changes->'before'->>'status' = 'PENDING' and changes->'after'->>'status' = 'VOID' and changes->'after'->>'void_reason' = 'Paquete equivocado'"));
        Assert.Equal(1, await CountAsync($"{logs} and entity = 'enrollment_items' and changes->'after' ? 'voided_at'"));
        Assert.Equal(1, await CountAsync($"{logs} and entity = 'enrollments' and changes->'before'->>'package_id' = '{package}'"));

        using HttpResponseMessage assigned = await SendAsync(_admin, HttpMethod.Post, AssignUrl(_tenant, id), Choice(null, _today, 5, _monthly));
        Assert.Equal(HttpStatusCode.OK, assigned.StatusCode);
        Assert.Equal([80000m], Amounts(await ReadAsync(_admin, _player)));
    }

    // [Int] HU-04.09, criterion 3: an enrollment without charges, also when two removals arrive at once.
    [Fact]
    public async Task There_must_be_charges_to_remove()
    {
        Guid id = (await CreatedAsync(_admin, Enrollment(_player, null))).GetProperty("id").GetGuid();
        using HttpResponseMessage none = await SendAsync(_admin, HttpMethod.Post, RemoveUrl(_tenant, id), Reason("Error"));
        await AssertProblemAsync(none, HttpStatusCode.Conflict, "ENROLLMENT_WITHOUT_CHARGES");

        using HttpResponseMessage assigned = await SendAsync(_admin, HttpMethod.Post, AssignUrl(_tenant, id), Choice(null, _today, 5, _monthly));
        Assert.Equal(HttpStatusCode.OK, assigned.StatusCode);
        HttpResponseMessage[] responses = await Task.WhenAll(Enumerable.Range(0, 4)
            .Select(_ => SendAsync(_admin, HttpMethod.Post, RemoveUrl(_tenant, id), Reason("Error"))));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.OK);
        foreach (HttpResponseMessage response in responses)
        {
            if (response.StatusCode != HttpStatusCode.OK)
            {
                await AssertProblemAsync(response, HttpStatusCode.Conflict, "ENROLLMENT_WITHOUT_CHARGES");
            }

            response.Dispose();
        }
    }

    // [Int] HU-04.09, criterion 2: a paid or partly paid charge blocks everything; a free one, born paid, does not.
    [Theory]
    [InlineData("PARTIAL", false)]
    [InlineData("PAID", false)]
    [InlineData("PAID", true)]
    public async Task Paid_charges_are_not_removed(string status, bool free)
    {
        Guid concept = free ? await CreateConceptAsync(_admin, _tenant, "Carné", "ONCE", 0) : _fee;
        Guid id = (await CreatedAsync(_admin, Enrollment(_player, null, _today, 5, _monthly, concept))).GetProperty("id").GetGuid();
        await _db.ExecuteAsync($"update public.charges set status = '{status}' where enrollment_id = '{id}' and concept_id = '{concept}'");

        using HttpResponseMessage response = await SendAsync(_admin, HttpMethod.Post, RemoveUrl(_tenant, id), Reason("Error"));

        if (free)
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return;
        }

        await AssertProblemAsync(response, HttpStatusCode.Conflict, "CHARGE_HAS_PAYMENTS");
        Assert.Equal(0, await CountAsync($"charges where enrollment_id = '{id}' and status = 'VOID'"));
        Assert.Equal(0, await CountAsync($"enrollment_items where enrollment_id = '{id}' and voided_at is not null"));
    }

    // [Int] HU-04.09, criteria 5, 6 and 7, and HU-00.13 criterion 5: a wrong reason, another role or another academy change nothing, in the API and the database.
    [Fact]
    public async Task Only_owners_and_admins_of_the_academy_remove_charges()
    {
        Guid viewer = await CreateMemberAsync(_tenant, "VIEWER");
        Guid tenantB = await CreateTenantAsync();
        Guid adminB = await CreateMemberAsync(tenantB, "ADMIN");
        Guid id = (await CreatedAsync(_admin, Enrollment(_player, null, _today, 5, _monthly))).GetProperty("id").GetGuid();

        foreach (string invalid in (string[])[" ", "Error\0"])
        {
            using HttpResponseMessage response = await SendAsync(_admin, HttpMethod.Post, RemoveUrl(_tenant, id), Reason(invalid));
            await AssertFieldAsync(response, "reason");
        }

        foreach (Guid user in (Guid[])[_staff, viewer])
        {
            using HttpResponseMessage response = await SendAsync(user, HttpMethod.Post, RemoveUrl(_tenant, id), Reason("Error"));
            await AssertProblemAsync(response, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
            Assert.Equal(0, await SqlAsync(user, _tenant, Touch("enrollment_items", _tenant)));
        }

        Assert.Equal(0, await SqlAsync(viewer, _tenant, Touch("charges", _tenant)));

        foreach ((Guid user, Guid tenant) in ((Guid, Guid)[])[(_admin, tenantB), (adminB, _tenant), (adminB, tenantB)])
        {
            using HttpResponseMessage response = await SendAsync(user, HttpMethod.Post, RemoveUrl(tenant, id), Reason("Error"));
            await AssertProblemAsync(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        }

        Assert.Equal(1, await CountAsync($"charges where enrollment_id = '{id}' and status = 'PENDING'"));
        Assert.Equal(1, await CountAsync($"enrollment_items where enrollment_id = '{id}' and voided_at is null"));
    }

    // [Int] HU-04.10 criterion 6: active players with no monthly item and no charge that is not void, enrolled or not.
    [Fact]
    public async Task Players_without_charges_are_filtered()
    {
        (Guid charged, _) = await CreatePlayerAsync(_admin, _tenant, "1000002", "2000001");
        (Guid voided, _) = await CreatePlayerAsync(_admin, _tenant, "1000003", "2000001");
        (Guid enrolled, _) = await CreatePlayerAsync(_admin, _tenant, "1000004", "2000001");
        (Guid inactive, _) = await CreatePlayerAsync(_admin, _tenant, "1000005", "2000001");
        (Guid oneOff, Guid guardian) = await CreatePlayerAsync(_admin, _tenant, "1000006", "2000001");

        // Its monthly item is in force although every charge was voided.
        await CreatedAsync(_admin, Enrollment(charged, null, _today, 5, _monthly));
        await _db.ExecuteAsync($"update public.charges set status = 'VOID', void_reason = 'Sql' where player_id = '{charged}'");
        Guid id = (await CreatedAsync(_admin, Enrollment(voided, null, _today, 5, _monthly, _fee))).GetProperty("id").GetGuid();
        using HttpResponseMessage removed = await SendAsync(_admin, HttpMethod.Post, RemoveUrl(_tenant, id), Reason("Error"));
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        await CreatedAsync(_admin, Enrollment(enrolled, null));
        using HttpResponseMessage changed = await SendAsync(_admin, HttpMethod.Patch, PlayerUrl(_tenant, inactive), new JsonObject { ["status"] = "INACTIVE" });
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(1, await SqlAsync(_admin, _tenant, InsertCharge(_tenant, oneOff, _fee, guardian)));

        List<Guid> found = [];
        foreach (int page in (int[])[1, 2])
        {
            JsonElement body = await SearchAsync(_staff, $"withoutCharges=true&pageSize=2&page={page}");
            Assert.Equal(3, body.GetProperty("totalCount").GetInt32());
            Assert.Equal(2, body.GetProperty("totalPages").GetInt32());
            found.AddRange(Ids(body));
        }

        Assert.Equal(((Guid[])[_player, voided, enrolled]).Order(), found.Order());

        // It never lists who is not active, whatever the status asked.
        Assert.Empty(Ids(await SearchAsync(_staff, "withoutCharges=true&status=INACTIVE")));
    }

    // [Int] HU-04.10 criterion 6: VIEWER cannot filter by money; another academy's players and charges do not show nor count.
    [Fact]
    public async Task Only_who_charges_filters_players_without_charges()
    {
        Guid viewer = await CreateMemberAsync(_tenant, "VIEWER");
        using HttpResponseMessage forbidden = await SendAsync(viewer, HttpMethod.Get, SearchUrl(_tenant, "withoutCharges=true"));
        await AssertProblemAsync(forbidden, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");

        Guid tenantB = await CreateTenantAsync();
        Guid adminB = await CreateMemberAsync(tenantB, "ADMIN");
        await CreatePlayerAsync(adminB, tenantB, "3000001", "4000001");
        Assert.Equal([_player], Ids(await SearchAsync(_admin, "withoutCharges=true")));
        using HttpResponseMessage other = await SendAsync(_admin, HttpMethod.Get, SearchUrl(tenantB, "withoutCharges=true"));
        await AssertProblemAsync(other, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
    }

    // [Int] HU-04.11 criterion 1: player, guardian, enrollment and charges at once; A cannot write in B.
    [Fact]
    public async Task Registration_enrolls_the_player()
    {
        Guid package = await CreatePackageAsync("Promo enero", Item(_monthly, 60000, promoMonths: 3), Item(_fee));

        JsonElement registered = await RegisteredAsync(_staff, Registration("5000001", Choice(package, _today, 12)));

        Guid player = registered.GetProperty("playerId").GetGuid();
        JsonElement body = await ReadAsync(_staff, player);
        Assert.Equal((registered.GetProperty("enrollmentId").GetGuid(), 12, Date(_today)),
            (body.GetProperty("id").GetGuid(), body.GetProperty("billingDay").GetInt32(), body.GetProperty("startDate").GetString()));
        Assert.Equal([50000m, 60000m], Amounts(body).Order());
        Assert.Equal(2, await CountAsync($"charges where player_id = '{player}' and responsible_guardian_id = '{registered.GetProperty("guardianId").GetGuid()}' and created_by = '{_staff}'"));

        Guid tenantB = await CreateTenantAsync();
        using HttpResponseMessage inB = await SendAsync(_staff, HttpMethod.Post, PlayersUrl(tenantB), Registration("5000002", Choice(null, _today, 5)));
        await AssertProblemAsync(inB, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        Assert.Equal(0, await CountAsync($"people where tenant_id = '{tenantB}'"));
    }

    // [Int] HU-04.11 criterion 2: without enrollment data, enrolled without charges from the joined date, day 5.
    [Fact]
    public async Task Registration_without_enrollment_data_still_enrolls()
    {
        JsonObject request = Registration("5000001", null);
        request["player"]!["joinedAt"] = "2020-02-03";

        JsonElement registered = await RegisteredAsync(_staff, request);

        Guid player = registered.GetProperty("playerId").GetGuid();
        Assert.Equal(1, await CountAsync($"enrollments where id = '{registered.GetProperty("enrollmentId").GetGuid()}' and player_id = '{player}' and status = 'ACTIVE' and start_date = '2020-02-03' and billing_day = 5 and package_id is null"));
        Assert.Equal(0, await CountAsync($"charges where player_id = '{player}'"));
    }

    // [Int] HU-04.11 criterion 3: an error of the enrollment registers nobody.
    [Fact]
    public async Task A_failed_enrollment_registers_nobody()
    {
        Guid inactive = await CreatePackageAsync("Inactivo", Item(_monthly));
        await _db.ExecuteAsync($"update public.enrollment_packages set is_active = false where id = '{inactive}'");
        long people = await CountAsync($"people where tenant_id = '{_tenant}'");
        long logs = await CountAsync($"audit_logs where tenant_id = '{_tenant}'");
        JsonObject noDay = Choice(null, _today, 5);
        noDay.Remove("billingDay");

        using HttpResponseMessage package = await SendAsync(_staff, HttpMethod.Post, PlayersUrl(_tenant), Registration("5000001", Choice(inactive, _today, 5)));
        await AssertProblemAsync(package, HttpStatusCode.Conflict, "PACKAGE_NOT_AVAILABLE");
        foreach ((JsonObject choice, string field) in new[]
        {
            (Choice(null, _today, 5, Guid.CreateVersion7()), "enrollment.items[0].conceptId"),
            (Choice(null, _today.AddDays(90), 5), "enrollment.startDate"),
            (noDay, "enrollment.billingDay"),
        })
        {
            using HttpResponseMessage response = await SendAsync(_staff, HttpMethod.Post, PlayersUrl(_tenant), Registration("5000001", choice));
            await AssertFieldAsync(response, field);
        }

        Assert.Equal(people, await CountAsync($"people where tenant_id = '{_tenant}'"));
        Assert.Equal(logs, await CountAsync($"audit_logs where tenant_id = '{_tenant}'"));
        Assert.Equal(0, await CountAsync($"enrollments where tenant_id = '{_tenant}'"));
    }

    // [Int] HU-04.11 criterion 4: the active players without enrollment get one, each in their academy; twice adds nothing.
    [Fact]
    public async Task The_migration_enrolls_the_active_players()
    {
        (Guid ended, _) = await CreatePlayerAsync(_admin, _tenant, "1000002", "2000001");
        (Guid inactive, _) = await CreatePlayerAsync(_admin, _tenant, "1000003", "2000001");
        (Guid graduated, _) = await CreatePlayerAsync(_admin, _tenant, "1000004", "2000001");
        (Guid deleted, _) = await CreatePlayerAsync(_admin, _tenant, "1000005", "2000001");
        Guid tenantB = await CreateTenantAsync();
        Guid adminB = await CreateMemberAsync(tenantB, "ADMIN");
        (Guid playerB, _) = await CreatePlayerAsync(adminB, tenantB, "3000001", "4000001");
        JsonElement enrolled = await RegisteredAsync(_staff, Registration("5000001", null));
        await _db.ExecuteAsync($"insert into public.enrollments (id, tenant_id, player_id, billing_day, start_date, end_date, status) values (gen_random_uuid(), '{_tenant}', '{ended}', 10, '2026-01-01', '2026-02-01', 'ENDED')");
        await _db.ExecuteAsync($"update public.players set status = 'INACTIVE' where person_id = '{inactive}'");
        await _db.ExecuteAsync($"update public.players set status = 'GRADUATED' where person_id = '{graduated}'");
        await _db.ExecuteAsync($"update public.players set deleted_at = now() where person_id = '{deleted}'");
        string sql = Assert.Single(new EnrollExistingPlayers().UpOperations.OfType<SqlOperation>()).Sql;

        await _db.ExecuteAsync(sql);
        await _db.ExecuteAsync(sql);

        foreach ((Guid tenant, Guid player) in new[] { (_tenant, _player), (_tenant, ended), (tenantB, playerB) })
        {
            Assert.Equal(1, await CountAsync($"enrollments e join public.players p on p.person_id = e.player_id and p.tenant_id = e.tenant_id where e.tenant_id = '{tenant}' and e.player_id = '{player}' and e.status = 'ACTIVE' and e.billing_day = 5 and e.start_date = p.joined_at and e.package_id is null and e.created_by is null"));
        }

        Assert.Equal(0, await CountAsync($"enrollments where player_id in ('{inactive}', '{graduated}', '{deleted}')"));
        Assert.Equal(1, await CountAsync($"enrollments where player_id = '{enrolled.GetProperty("playerId").GetGuid()}'"));
    }

    private static string Url(Guid tenant) => $"/api/v1/tenants/{tenant}/enrollments";

    private static string PlayersUrl(Guid tenant) => $"/api/v1/tenants/{tenant}/players";

    private static JsonObject Registration(string document, JsonObject? enrollment) => new()
    {
        ["player"] = new JsonObject { ["firstName"] = "Tomás", ["lastName"] = "Ríos", ["documentType"] = "TI", ["documentNumber"] = document, ["birthDate"] = "2016-05-14" },
        ["guardian"] = new JsonObject { ["firstName"] = "Laura", ["lastName"] = "Ríos", ["documentType"] = "CC", ["documentNumber"] = $"9{document}", ["phone"] = $"+579{document.PadLeft(9, '0')}" },
        ["relationship"] = "MOTHER",
        ["enrollment"] = enrollment,
    };

    private async Task<JsonElement> RegisteredAsync(Guid user, JsonObject request)
    {
        using HttpResponseMessage response = await SendAsync(user, HttpMethod.Post, PlayersUrl(_tenant), request);
        Assert.True(response.StatusCode == HttpStatusCode.Created, await response.Content.ReadAsStringAsync());
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    private static string AssignUrl(Guid tenant, Guid enrollment) => $"{Url(tenant)}/{enrollment}/charges";

    private static string RemoveUrl(Guid tenant, Guid enrollment) => $"{AssignUrl(tenant, enrollment)}/void";

    private static JsonObject Reason(string reason) => new() { ["reason"] = reason };

    private static string PlayerUrl(Guid tenant, Guid player) => $"/api/v1/tenants/{tenant}/players/{player}";

    private static string EnrollmentUrl(Guid tenant, Guid player) => $"{PlayerUrl(tenant, player)}/enrollment";

    private static string ConceptUrl(Guid tenant, Guid concept) => $"/api/v1/tenants/{tenant}/billing-concepts/{concept}";

    private static string PackageUrl(Guid tenant, Guid package) => $"/api/v1/tenants/{tenant}/enrollment-packages/{package}";

    private static string Date(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string Period(DateOnly date) => date.ToString("yyyy-MM", CultureInfo.InvariantCulture);

    private static decimal[] Amounts(JsonElement body) => [.. body.GetProperty("charges").EnumerateArray().Select(c => c.GetProperty("amount").GetDecimal())];

    private static JsonObject Item(Guid concept, decimal? price = null, int? promoMonths = null, int? quantity = null) =>
        new() { ["conceptId"] = concept, ["price"] = price, ["promoMonths"] = promoMonths, ["quantity"] = quantity };

    private static JsonObject Choice(Guid? package, DateOnly start, int billingDay, params Guid[] concepts) => new()
    {
        ["packageId"] = package,
        ["items"] = concepts.Length == 0 ? null : new JsonArray([.. concepts.Select(c => (JsonNode)new JsonObject { ["conceptId"] = c })]),
        ["billingDay"] = billingDay,
        ["startDate"] = Date(start),
    };

    private JsonObject Enrollment(Guid player, Guid? package) => Enrollment(player, package, _today, 5);

    private static JsonObject Enrollment(Guid player, Guid? package, DateOnly start, int billingDay, params Guid[] concepts)
    {
        JsonObject request = Choice(package, start, billingDay, concepts);
        request["playerId"] = player;
        return request;
    }

    // Sets a column to itself: what RLS lets through, without touching the data.
    private static string Touch(string table, Guid tenant) =>
        $"with u as (update public.{table} set updated_at = updated_at where tenant_id = '{tenant}' returning 1) select count(*) from u";

    private string InsertCharge(Guid tenant, Guid player, Guid concept, Guid guardian, Guid? enrollment = null) => $"""
        with i as (insert into public.charges (id, tenant_id, enrollment_id, player_id, concept_id, responsible_guardian_id, description, amount, due_date, status)
        values ('{Guid.CreateVersion7()}', '{tenant}', {(enrollment is null ? "null" : $"'{enrollment}'")}, '{player}', '{concept}', '{guardian}', 'Sql', 1, '{Date(_today)}', 'PENDING') returning 1)
        select count(*) from i
        """;

    private async Task<string> SqlStateAsync(string sql) =>
        (await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(_admin, _tenant, sql))).SqlState;

    private async Task<HttpResponseMessage> SendAsync(Guid user, HttpMethod method, string url, JsonObject? body = null)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        using var request = new HttpRequestMessage(method, url) { Content = body is null ? null : JsonContent.Create(body) };
        return await client.SendAsync(request);
    }

    private async Task<JsonElement> CreatedAsync(Guid user, JsonObject request)
    {
        using HttpResponseMessage response = await SendAsync(user, HttpMethod.Post, Url(_tenant), request);
        string text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.Created, text);
        return JsonSerializer.Deserialize<JsonElement>(text);
    }

    private async Task<JsonElement> ReadAsync(Guid user, Guid player)
    {
        using HttpResponseMessage response = await SendAsync(user, HttpMethod.Get, EnrollmentUrl(_tenant, player));
        string text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.OK, text);
        return JsonSerializer.Deserialize<JsonElement>(text);
    }

    private static string SearchUrl(Guid tenant, string query) => $"/api/v1/tenants/{tenant}/players?{query}";

    private static List<Guid> Ids(JsonElement page) => [.. page.GetProperty("items").EnumerateArray().Select(p => p.GetProperty("id").GetGuid())];

    private async Task<JsonElement> SearchAsync(Guid user, string query)
    {
        using HttpResponseMessage response = await SendAsync(user, HttpMethod.Get, SearchUrl(_tenant, query));
        string text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.OK, text);
        return JsonSerializer.Deserialize<JsonElement>(text);
    }

    private async Task<Guid> CreateConceptAsync(Guid user, Guid tenant, string name, string period, int price)
    {
        using HttpResponseMessage response = await SendAsync(user, HttpMethod.Post, $"/api/v1/tenants/{tenant}/billing-concepts",
            new JsonObject { ["name"] = name, ["category"] = "OTHER", ["billingPeriod"] = period, ["defaultPrice"] = price });
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }

    private async Task<Guid> CreatePackageAsync(string name, params JsonObject[] items)
    {
        using HttpResponseMessage response = await SendAsync(_admin, HttpMethod.Post, $"/api/v1/tenants/{_tenant}/enrollment-packages",
            new JsonObject { ["name"] = name, ["items"] = new JsonArray([.. items]) });
        Assert.True(response.StatusCode == HttpStatusCode.Created, await response.Content.ReadAsStringAsync());
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }

    private async Task<(Guid Player, Guid Guardian)> CreatePlayerAsync(Guid user, Guid tenant, string document, string guardianDocument)
    {
        using HttpResponseMessage response = await SendAsync(user, HttpMethod.Post, $"/api/v1/tenants/{tenant}/players", new JsonObject
        {
            ["player"] = new JsonObject { ["firstName"] = "Juan", ["lastName"] = "Pérez", ["documentType"] = "TI", ["documentNumber"] = document, ["birthDate"] = "2016-05-14" },
            ["guardian"] = new JsonObject { ["firstName"] = "María", ["lastName"] = "Gómez", ["documentType"] = "CC", ["documentNumber"] = guardianDocument, ["phone"] = guardianDocument == "42123456" ? "+573101234567" : $"+57{guardianDocument.PadLeft(10, '0')}" },
            ["relationship"] = "MOTHER",
        });
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Guid player = body.GetProperty("playerId").GetGuid();
        // Registering enrolls (HU-04.11): these tests start from a player without enrollment.
        await _db.ExecuteAsync($"delete from public.enrollments where player_id = '{player}'");
        return (player, body.GetProperty("guardianId").GetGuid());
    }

    private async Task<Guid> LinkAsync(Guid player, string document)
    {
        using HttpResponseMessage response = await SendAsync(_admin, HttpMethod.Post, $"{PlayerUrl(_tenant, player)}/guardians", new JsonObject
        {
            ["firstName"] = "Carlos",
            ["lastName"] = "Pérez",
            ["documentType"] = "CC",
            ["documentNumber"] = document,
            ["phone"] = "+573109999999",
            ["relationship"] = "FATHER",
        });
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("guardianId").GetGuid();
    }

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        string text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == status, text);
        Assert.Equal(code, JsonSerializer.Deserialize<JsonElement>(text).GetProperty("code").GetString());
    }

    private static async Task AssertFieldAsync(HttpResponseMessage response, string field)
    {
        string text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.BadRequest, text);
        JsonElement body = JsonSerializer.Deserialize<JsonElement>(text);
        Assert.Contains(field, body.GetProperty("errors").EnumerateObject().Select(p => p.Name));
    }

    private async Task<Guid> CreateTenantAsync()
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"insert into public.tenants (id, name, slug, business_type, status) values ('{id}', 'Club', 't-{id:N}', 'ACADEMY', 'ACTIVE')");
        return id;
    }

    private async Task<Guid> CreateMemberAsync(Guid tenant, string role)
    {
        var user = Guid.CreateVersion7();
        await _db.ExecuteAsync($"""
            insert into auth.users (id, email) values ('{user}', '{user:N}@enrollments.test');
            insert into public.tenant_members (id, tenant_id, user_id, role, status) values ('{Guid.CreateVersion7()}', '{tenant}', '{user}', '{role}', 'ACTIVE');
            """);
        return user;
    }

    private Task<long> SqlAsync(Guid user, Guid tenant, string sql) =>
        _db.ScalarAsync<long>($"set request.jwt.claims = '{{\"sub\":\"{user}\"}}'; set request.jwt.claim.sub = '{user}'; set app.tenant_id = '{tenant}'; {sql}", _db.AppApiConnectionString);

    private Task<long> CountAsync(string from) => _db.ScalarAsync<long>($"select count(*) from public.{from}");
}
