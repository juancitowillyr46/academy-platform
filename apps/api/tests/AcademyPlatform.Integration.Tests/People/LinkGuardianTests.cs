using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using AcademyPlatform.Integration.Tests.Tenancy;
using Npgsql;

namespace AcademyPlatform.Integration.Tests.People;

/// <summary>HU-02.03: linking an additional guardian, through the API and directly in the database as <c>app_api</c>.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class LinkGuardianTests : IAsyncLifetime, IDisposable
{
    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private Guid _tenant;
    private Guid _staff;
    private Guid _player;
    private Guid _primary;

    public LinkGuardianTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _db = db;
        _factory = new TenantApiFactory(db.AppApiConnectionString);
    }

    public async Task InitializeAsync()
    {
        _tenant = await CreateTenantAsync();
        _staff = await CreateMemberAsync(_tenant, "STAFF");
        (_player, _primary) = await CreatePlayerAsync(_staff, _tenant, "1088123456", "42123456");
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose() => _factory.Dispose();

    // Criteria 1 and 9.
    [Theory]
    [InlineData("OWNER")]
    [InlineData("ADMIN")]
    [InlineData("STAFF")]
    public async Task Links_a_new_guardian(string role)
    {
        Guid user = await CreateMemberAsync(_tenant, role);

        using HttpResponseMessage response = await LinkAsync(user, _tenant, _player, Body(b => b["documentNumber"] = "ab123"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal($"/api/v1/tenants/{_tenant}/players/{_player}", response.Headers.Location!.ToString());
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(["guardianId", "isPrimary", "playerId", "receivesNotifications", "relationship"], body.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.Equal(_player, body.GetProperty("playerId").GetGuid());
        Assert.Equal("FATHER", body.GetProperty("relationship").GetString());
        Assert.False(body.GetProperty("isPrimary").GetBoolean());
        Assert.True(body.GetProperty("receivesNotifications").GetBoolean());
        Guid guardian = body.GetProperty("guardianId").GetGuid();
        await AssertCountsAsync(people: 3, guardians: 2, links: 2);
        Assert.Equal(1, await CountAsync($"people where id = '{guardian}' and first_name = 'Andrés' and last_name = 'Pérez' and document_type = 'CC' and document_number = 'AB123' and phone = '+573109999999' and email = 'andres@mail.test' and created_by = '{user}'"));
        Assert.Equal(1, await CountAsync($"guardian_links where guardian_id = '{guardian}' and player_id = '{_player}' and relationship = 'FATHER' and not is_primary and receives_notifications"));
        Assert.Equal(1, await CountAsync($"guardian_links where guardian_id = '{_primary}' and player_id = '{_player}' and is_primary"));
    }

    // Criterion 2.
    [Fact]
    public async Task A_guardian_is_linked_once()
    {
        Guid second = await GuardianOfAsync(await LinkAsync(_staff, _tenant, _player, Body()));
        long logs = await CountAsync($"audit_logs where tenant_id = '{_tenant}'");

        foreach (JsonObject body in (JsonObject[])[Body(), Existing(second), Existing(_primary), Body(b => b["documentNumber"] = "42123456")])
        {
            using HttpResponseMessage response = await LinkAsync(_staff, _tenant, _player, body);
            await AssertProblemAsync(response, HttpStatusCode.Conflict, "GUARDIAN_ALREADY_LINKED");
        }

        await AssertCountsAsync(people: 3, guardians: 2, links: 2);
        Assert.Equal(1, await CountAsync($"guardian_links where guardian_id = '{_primary}' and is_primary"));
        Assert.Equal(logs, await CountAsync($"audit_logs where tenant_id = '{_tenant}'"));
    }

    // Criterion 3.
    [Fact]
    public async Task Existing_people_are_reused_without_changes()
    {
        (Guid sibling, Guid other) = await CreatePlayerAsync(_staff, _tenant, "222", "333");
        (Guid adult, _) = await CreatePlayerAsync(_staff, _tenant, "444", "333", "1990-01-01");
        await _db.ExecuteAsync($"update public.people set phone = '+573108888888' where id = '{adult}'");
        // Legacy duplicates remain usable without changing their saved contact.
        await _db.ExecuteAsync($"update public.people set phone = '+573101234567' where id = '{other}'");
        string before = await RowsAsync();

        Guid byId = await GuardianOfAsync(await LinkAsync(_staff, _tenant, _player, Existing(other)));
        Guid byDocument = await GuardianOfAsync(await LinkAsync(_staff, _tenant, sibling, Body(b => b["documentNumber"] = "42123456")));
        Guid onlyPlayer = await GuardianOfAsync(await LinkAsync(_staff, _tenant, _player, Body(b =>
        {
            b["documentType"] = "TI";
            b["documentNumber"] = "444";
            b["receivesNotifications"] = false;
            b["phone"] = "+573108888888";
        })));

        Assert.Equal((other, _primary, adult), (byId, byDocument, onlyPlayer));
        Assert.Equal(before, await RowsAsync());
        Assert.Equal(1, await CountAsync($"guardians where person_id = '{adult}'"));
    }

    // Criterion 4.
    [Fact]
    public async Task A_viewer_cannot_link()
    {
        Guid viewer = await CreateMemberAsync(_tenant, "VIEWER");
        (_, Guid other) = await CreatePlayerAsync(_staff, _tenant, "222", "333");

        using HttpResponseMessage response = await LinkAsync(viewer, _tenant, _player, Existing(other));

        await AssertProblemAsync(response, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        Assert.Equal("42501", (await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(viewer, _tenant, Insert(_tenant, other, _player)))).SqlState);
        Assert.Equal(1, await SqlAsync(_staff, _tenant, Insert(_tenant, other, _player)));
    }

    // Criterion 5: A cannot read or write B.
    [Fact]
    public async Task Another_academy_is_isolated()
    {
        Guid tenantB = await CreateTenantAsync();
        Guid staffB = await CreateMemberAsync(tenantB, "STAFF");
        (Guid playerB, Guid guardianB) = await CreatePlayerAsync(staffB, tenantB, "1088123456", "42123456");
        (_, Guid otherB) = await CreatePlayerAsync(staffB, tenantB, "222", "333");

        using HttpResponseMessage inB = await LinkAsync(_staff, tenantB, playerB, Existing(otherB));
        using HttpResponseMessage playerOfB = await LinkAsync(_staff, _tenant, playerB, Body());
        using HttpResponseMessage guardianOfB = await LinkAsync(_staff, _tenant, _player, Existing(guardianB));

        await AssertProblemAsync(inB, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        await AssertProblemAsync(playerOfB, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        await AssertProblemAsync(guardianOfB, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        await AssertCountsAsync(people: 2, guardians: 1, links: 1);
        Assert.Equal(2, await CountAsync($"guardian_links where tenant_id = '{tenantB}'"));
        Assert.Equal(0, await SqlAsync(_staff, tenantB, "select count(*) from public.guardian_links"));
        Assert.Equal(0, await SqlAsync(_staff, _tenant, $"select count(*) from public.guardian_links where tenant_id = '{tenantB}'"));
        Assert.Equal("42501", (await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(_staff, tenantB, Insert(tenantB, otherB, playerB)))).SqlState);
        Assert.Equal("42501", (await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(_staff, _tenant, Insert(tenantB, otherB, playerB)))).SqlState);
        Assert.Equal("23503", (await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(_staff, _tenant, Insert(_tenant, guardianB, _player)))).SqlState);
    }

    // Criterion 6.
    [Fact]
    public async Task Unknown_player_or_guardian_is_not_found()
    {
        (Guid onlyPlayer, _) = await CreatePlayerAsync(_staff, _tenant, "222", "42123456");

        foreach ((Guid player, JsonObject body) in ((Guid, JsonObject)[])[(Guid.CreateVersion7(), Body()), (_primary, Body()), (_player, Existing(Guid.CreateVersion7())), (_player, Existing(onlyPlayer))])
        {
            using HttpResponseMessage response = await LinkAsync(_staff, _tenant, player, body);
            await AssertProblemAsync(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        }

        await AssertCountsAsync(people: 3, guardians: 1, links: 2);
    }

    // Criterion 7.
    [Theory]
    [InlineData("firstName", null)]
    [InlineData("lastName", "Pérez\u0000")]
    [InlineData("documentType", null)]
    [InlineData("documentNumber", "1.088")]
    [InlineData("phone", "3101234567")]
    [InlineData("email", "correo")]
    [InlineData("relationship", null)]
    [InlineData("existingGuardianId", "0199aaaa-0000-7000-8000-000000000001")]
    public async Task Invalid_data(string field, string? value)
    {
        using HttpResponseMessage response = await LinkAsync(_staff, _tenant, _player, Body(b => b[field] = value));

        await AssertInvalidAsync(response, field);
    }

    // Criterion 8.
    [Fact]
    public async Task The_guardian_is_another_adult()
    {
        (Guid own, _) = await CreatePlayerAsync(_staff, _tenant, "555", null, "1990-01-01");
        using HttpResponseMessage self = await LinkAsync(_staff, _tenant, _player, Body(b => b["relationship"] = "SELF"));
        using HttpResponseMessage sameById = await LinkAsync(_staff, _tenant, own, Existing(own));
        using HttpResponseMessage sameByDocument = await LinkAsync(_staff, _tenant, own, Body(b =>
        {
            b["documentType"] = "TI";
            b["documentNumber"] = "555";
        }));
        (Guid sibling, _) = await CreatePlayerAsync(_staff, _tenant, "222", "42123456");
        using HttpResponseMessage minor = await LinkAsync(_staff, _tenant, sibling, Body(b =>
        {
            b["documentType"] = "TI";
            b["documentNumber"] = "1088123456";
        }));
        await _db.ExecuteAsync($"update public.people set birth_date = '2015-01-01' where id = '{_primary}'");
        using HttpResponseMessage minorById = await LinkAsync(_staff, _tenant, own, Existing(_primary));

        foreach (HttpResponseMessage response in (HttpResponseMessage[])[self, sameById, sameByDocument, minor, minorById])
        {
            await AssertProblemAsync(response, HttpStatusCode.BadRequest, "VALIDATION_ERROR");
        }

        await AssertCountsAsync(people: 4, guardians: 2, links: 3);
    }

    // Criterion 9.
    [Fact]
    public async Task Notifications_can_be_off()
    {
        using HttpResponseMessage response = await LinkAsync(_staff, _tenant, _player, Body(b => b["receivesNotifications"] = false));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.False((await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("receivesNotifications").GetBoolean());
        Assert.Equal(1, await CountAsync($"guardian_links where tenant_id = '{_tenant}' and not is_primary and not receives_notifications"));
    }

    // [Int] HU-02.24 criterion 7: every new guardian needs a phone.
    [Fact]
    public async Task A_new_guardian_always_needs_a_phone()
    {
        using HttpResponseMessage withNotifications = await LinkAsync(_staff, _tenant, _player, Body(b => b.Remove("phone")));
        await AssertInvalidAsync(withNotifications, "phone");

        using HttpResponseMessage without = await LinkAsync(_staff, _tenant, _player, Body(b =>
        {
            b.Remove("phone");
            b["receivesNotifications"] = false;
        }));

        await AssertInvalidAsync(without, "phone");
    }

    // [Int] HU-02.24 criterion 8: a saved guardian without a phone cannot be linked, even without notifications.
    [Fact]
    public async Task A_saved_guardian_without_phone_cannot_be_linked()
    {
        (Guid other, _) = await CreatePlayerAsync(_staff, _tenant, "222", "333");
        await _db.ExecuteAsync($"update public.people set phone = null where id = '{_primary}'");

        using HttpResponseMessage byId = await LinkAsync(_staff, _tenant, other, Existing(_primary));
        // By document, the phone sent is not saved: existing people are reused without changes (criterion 3 of HU-02.03).
        using HttpResponseMessage byDocument = await LinkAsync(_staff, _tenant, other, Body(b => b["documentNumber"] = "42123456"));

        await AssertProblemAsync(byId, HttpStatusCode.Conflict, "GUARDIAN_PHONE_REQUIRED");
        await AssertProblemAsync(byDocument, HttpStatusCode.Conflict, "GUARDIAN_PHONE_REQUIRED");
        await AssertCountsAsync(people: 4, guardians: 2, links: 2);

        JsonObject silentBody = Existing(_primary);
        silentBody["receivesNotifications"] = false;
        using HttpResponseMessage silent = await LinkAsync(_staff, _tenant, other, silentBody);
        await AssertProblemAsync(silent, HttpStatusCode.Conflict, "GUARDIAN_PHONE_REQUIRED");
        await AssertCountsAsync(people: 4, guardians: 2, links: 2);
    }

    // [Int] HU-04.12 criterion 7: the phone sent completes an adult who was not a guardian yet; a saved one stays.
    [Theory]
    [InlineData(null, "+573109999999")]
    [InlineData("+573101111111", "+573101111111")]
    public async Task Linking_completes_a_missing_phone(string? saved, string expected)
    {
        (Guid adult, _) = await CreatePlayerAsync(_staff, _tenant, "444", "333", "1990-01-01");
        string value = saved is null ? "null" : $"'{saved}'";
        await _db.ExecuteAsync($"update public.people set phone = {value} where id = '{adult}'");

        Guid guardian = await GuardianOfAsync(await LinkAsync(_staff, _tenant, _player, Body(b =>
        {
            b["documentType"] = "TI";
            b["documentNumber"] = "444";
        })));

        Assert.Equal(adult, guardian);
        Assert.Equal(1, await CountAsync($"people where id = '{adult}' and phone = '{expected}' and first_name = 'Juan'"));
    }

    // [Int] HU-04.12 criterion 6: a minor's document is reported on its field, at registration and when linking.
    [Fact]
    public async Task A_minor_guardian_is_reported_on_the_document()
    {
        (Guid sibling, _) = await CreatePlayerAsync(_staff, _tenant, "222", "42123456");

        using HttpResponseMessage linked = await LinkAsync(_staff, _tenant, sibling, Body(b =>
        {
            b["documentType"] = "TI";
            b["documentNumber"] = "1088123456";
        }));
        using HttpResponseMessage registered = await PostAsync(_staff, $"/api/v1/tenants/{_tenant}/players", new JsonObject
        {
            ["player"] = new JsonObject { ["firstName"] = "Ana", ["lastName"] = "Pérez", ["documentType"] = "TI", ["documentNumber"] = "333", ["birthDate"] = "2017-01-01" },
            ["guardian"] = new JsonObject { ["firstName"] = "Otro", ["lastName"] = "Nombre", ["documentType"] = "TI", ["documentNumber"] = "1088123456", ["phone"] = "+573101234567" },
            ["relationship"] = "OTHER",
        });

        foreach ((HttpResponseMessage response, string field) in ((HttpResponseMessage, string)[])[(linked, "documentNumber"), (registered, "guardian.documentNumber")])
        {
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal("VALIDATION_ERROR", body.GetProperty("code").GetString());
            Assert.Equal([field], body.GetProperty("errors").EnumerateObject().Select(p => p.Name));
            Assert.Equal("El acudiente debe ser mayor de edad.", body.GetProperty("errors").GetProperty(field)[0].GetString());
        }

        await AssertCountsAsync(people: 3, guardians: 1, links: 2);
    }

    // Criterion 10.
    [Theory]
    [InlineData("ACTIVE")]
    [InlineData("INACTIVE")]
    [InlineData("GRADUATED")]
    public async Task Players_of_any_status(string status)
    {
        await _db.ExecuteAsync($"update public.players set status = '{status}' where person_id = '{_player}'");

        using HttpResponseMessage response = await LinkAsync(_staff, _tenant, _player, Body());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    // Criterion 11.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task The_same_link_at_once(bool isNew)
    {
        (_, Guid other) = await CreatePlayerAsync(_staff, _tenant, "222", "333");
        Func<JsonObject> body = isNew ? () => Body() : () => Existing(other);

        HttpResponseMessage[] responses = await AtOnceAsync(body(), body());

        Assert.Equal([HttpStatusCode.Created, HttpStatusCode.Conflict], responses.Select(r => r.StatusCode).Order());
        await AssertProblemAsync(responses.Single(r => r.StatusCode == HttpStatusCode.Conflict), HttpStatusCode.Conflict, "GUARDIAN_ALREADY_LINKED");
        await AssertCountsAsync(people: isNew ? 5 : 4, guardians: isNew ? 3 : 2, links: 3);
    }

    // Criterion 12.
    [Fact]
    public async Task A_failure_leaves_nothing()
    {
        long logs = await CountAsync($"audit_logs where tenant_id = '{_tenant}'");
        string name = $"test_fail_{_tenant:N}";
        await _db.ExecuteAsync($"""
            create function public.{name}() returns trigger language plpgsql as $$ begin if new.tenant_id = '{_tenant}' then raise exception 'test'; end if; return new; end $$;
            create trigger {name} before insert on public.guardian_links for each row execute function public.{name}();
            """);
        try
        {
            using HttpResponseMessage response = await LinkAsync(_staff, _tenant, _player, Body());

            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
            await AssertCountsAsync(people: 2, guardians: 1, links: 1);
            Assert.Equal(logs, await CountAsync($"audit_logs where tenant_id = '{_tenant}'"));
        }
        finally
        {
            await _db.ExecuteAsync($"drop trigger {name} on public.guardian_links; drop function public.{name}()");
        }
    }

    // Criterion 13.
    [Fact]
    public async Task The_audit_log_hides_personal_data()
    {
        Guid admin = await CreateMemberAsync(_tenant, "ADMIN");
        (await LinkAsync(admin, _tenant, _player, Body())).EnsureSuccessStatusCode();

        string logs = $"audit_logs where tenant_id = '{_tenant}' and user_id = '{admin}'";
        Assert.Equal(3, await CountAsync($"{logs} and action = 'CREATE' and created_at is not null and entity in ('people', 'guardians', 'guardian_links')"));
        Assert.Equal(3, await CountAsync(logs));
        Assert.Equal(1, await CountAsync($"{logs} and entity = 'guardian_links' and changes->'after'->>'relationship' = 'FATHER'"));
        string text = (await _db.ScalarAsync<string>($"select string_agg(changes::text, ' ') from public.{logs}"))!;
        foreach (string value in (string[])["Andr", "rez", "79123456", "3109999999", "mail.test", "\"CC\""])
        {
            Assert.DoesNotContain(value, text, StringComparison.Ordinal);
        }
    }

    // Contract: 401.
    [Fact]
    public async Task A_session_is_required()
    {
        using HttpClient client = _factory.CreateClient();
        using HttpResponseMessage response = await client.PostAsJsonAsync(Url(_tenant, _player), Body());

        await AssertProblemAsync(response, HttpStatusCode.Unauthorized, "UNAUTHENTICATED");
    }

    // [Int] HU-02.24 criterion 2: both sent and saved phones are checked before promotion.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Another_guardian_phone_cannot_be_linked(bool saved)
    {
        JsonObject body = Body(b => b["phone"] = "+573101234567");
        if (saved)
        {
            (Guid adult, _) = await CreatePlayerAsync(_staff, _tenant, "444", "42123456", "1990-01-01");
            await _db.ExecuteAsync($"update public.people set phone = '+573101234567' where id = '{adult}'");
            body["documentType"] = "TI";
            body["documentNumber"] = "444";
            body["phone"] = "+573108888888";
        }

        string before = await RowsAsync();
        long guardians = await CountAsync($"guardians where tenant_id = '{_tenant}'");
        long links = await CountAsync($"guardian_links where tenant_id = '{_tenant}'");
        long logs = await CountAsync($"audit_logs where tenant_id = '{_tenant}'");
        using HttpResponseMessage response = await LinkAsync(_staff, _tenant, _player, body);
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        JsonElement problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("GUARDIAN_PHONE_ALREADY_EXISTS", problem.GetProperty("code").GetString());
        Assert.Equal("Ese celular ya es de otro acudiente.", problem.GetProperty("errors").GetProperty("phone")[0].GetString());
        Assert.Equal(before, await RowsAsync());
        Assert.Equal(guardians, await CountAsync($"guardians where tenant_id = '{_tenant}'"));
        Assert.Equal(links, await CountAsync($"guardian_links where tenant_id = '{_tenant}'"));
        Assert.Equal(logs, await CountAsync($"audit_logs where tenant_id = '{_tenant}'"));
    }

    // [Int] HU-02.24 criterion 7: existing people use the saved phone without sending it again.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Existing_people_use_the_saved_phone_or_report_it_missing(bool hasPhone)
    {
        (Guid adult, _) = await CreatePlayerAsync(_staff, _tenant, "444", "42123456", "1990-01-01");
        string value = hasPhone ? "'+573108888888'" : "null";
        await _db.ExecuteAsync($"update public.people set phone={value} where id='{adult}'");
        string before = await RowsAsync();
        long links = await CountAsync($"guardian_links where tenant_id='{_tenant}'");
        using HttpResponseMessage response = await LinkAsync(_staff, _tenant, _player, Body(b =>
        {
            b["documentType"] = "TI";
            b["documentNumber"] = "444";
            b["phone"] = null;
            b["receivesNotifications"] = false;
        }));
        Assert.Equal(hasPhone ? HttpStatusCode.Created : HttpStatusCode.BadRequest, response.StatusCode);
        if (!hasPhone)
        {
            JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal("VALIDATION_ERROR", body.GetProperty("code").GetString());
            Assert.Equal(["phone"], body.GetProperty("errors").EnumerateObject().Select(p => p.Name));
        }

        Assert.Equal(before, await RowsAsync());
        Assert.Equal(hasPhone ? 1 : 0, await CountAsync($"guardians where person_id='{adult}'"));
        Assert.Equal(links + (hasPhone ? 1 : 0), await CountAsync($"guardian_links where tenant_id='{_tenant}'"));
    }

    private static string Url(Guid tenant, Guid player) => $"/api/v1/tenants/{tenant}/players/{player}/guardians";

    private static JsonObject Body(Action<JsonObject>? change = null)
    {
        var body = new JsonObject
        {
            ["firstName"] = "Andrés",
            ["lastName"] = "Pérez",
            ["documentType"] = "CC",
            ["documentNumber"] = "79123456",
            ["phone"] = "+573109999999",
            ["email"] = "andres@mail.test",
            ["relationship"] = "FATHER",
        };
        change?.Invoke(body);
        return body;
    }

    private static JsonObject Existing(Guid guardian) => new() { ["existingGuardianId"] = guardian.ToString(), ["relationship"] = "FATHER" };

    private static string Insert(Guid tenant, Guid guardian, Guid player) =>
        $"with i as (insert into public.guardian_links (tenant_id, guardian_id, player_id, relationship, is_primary, receives_notifications, is_emergency_contact) values ('{tenant}', '{guardian}', '{player}', 'OTHER', false, true, false) returning 1) select count(*) from i";

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
    }

    private static async Task<Guid> GuardianOfAsync(HttpResponseMessage response)
    {
        response.EnsureSuccessStatusCode();
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        response.Dispose();
        return body.GetProperty("guardianId").GetGuid();
    }

    private async Task AssertInvalidAsync(HttpResponseMessage response, string field)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("VALIDATION_ERROR", body.GetProperty("code").GetString());
        Assert.Contains(field, body.GetProperty("errors").EnumerateObject().Select(p => p.Name));
        await AssertCountsAsync(people: 2, guardians: 1, links: 1);
    }

    private async Task AssertCountsAsync(long people, long guardians, long links)
    {
        string where = $"where tenant_id = '{_tenant}'";
        Assert.Equal((people, guardians, links), (await CountAsync($"people {where}"), await CountAsync($"guardians {where}"), await CountAsync($"guardian_links {where}")));
    }

    private async Task<HttpResponseMessage> PostAsync(Guid user, string url, JsonObject body)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        return await client.PostAsJsonAsync(url, body);
    }

    private Task<HttpResponseMessage> LinkAsync(Guid user, Guid tenant, Guid player, JsonObject body) => PostAsync(user, Url(tenant, player), body);

    // Without a guardian document, the player is their own guardian.
    private async Task<(Guid Player, Guid Guardian)> CreatePlayerAsync(Guid user, Guid tenant, string document, string? guardianDocument, string birthDate = "2016-05-14")
    {
        using HttpResponseMessage response = await PostAsync(user, $"/api/v1/tenants/{tenant}/players", new JsonObject
        {
            ["player"] = new JsonObject { ["firstName"] = "Juan", ["lastName"] = "Pérez", ["documentType"] = "TI", ["documentNumber"] = document, ["birthDate"] = birthDate, ["phone"] = guardianDocument is null ? $"+57{document.PadLeft(10, '0')}" : null },
            ["guardian"] = guardianDocument is null ? null : new JsonObject { ["firstName"] = "María", ["lastName"] = "Gómez", ["documentType"] = "CC", ["documentNumber"] = guardianDocument, ["phone"] = guardianDocument == "42123456" ? "+573101234567" : $"+57{guardianDocument.PadLeft(10, '0')}" },
            ["relationship"] = guardianDocument is null ? "SELF" : "MOTHER",
        });
        response.EnsureSuccessStatusCode();
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return (body.GetProperty("playerId").GetGuid(), body.GetProperty("guardianId").GetGuid());
    }

    // An open transaction holds the academy row, which the foreign keys need, until both requests are waiting.
    private async Task<HttpResponseMessage[]> AtOnceAsync(params JsonObject[] bodies)
    {
        await using var connection = new NpgsqlConnection(_db.AdminConnectionString);
        await connection.OpenAsync();
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();
        await using (var lockRow = new NpgsqlCommand($"select 1 from public.tenants where id = '{_tenant}' for update", connection, transaction))
        {
            await lockRow.ExecuteNonQueryAsync();
        }

        Task<HttpResponseMessage>[] running = [.. bodies.Select(b => LinkAsync(_staff, _tenant, _player, b))];
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        while (await _db.ScalarAsync<long>("select count(*) from pg_stat_activity where wait_event_type = 'Lock' and query ~ 'INSERT INTO (people|guardian_links|audit_logs)' and pid <> pg_backend_pid()") < bodies.Length)
        {
            await Task.Delay(50, timeout.Token);
        }

        await transaction.CommitAsync();
        return await Task.WhenAll(running);
    }

    private Task<long> SqlAsync(Guid user, Guid tenant, string sql) =>
        _db.ScalarAsync<long>($"set request.jwt.claims = '{{\"sub\":\"{user}\"}}'; set request.jwt.claim.sub = '{user}'; set app.tenant_id = '{tenant}'; {sql}", _db.AppApiConnectionString);

    private Task<long> CountAsync(string from) => _db.ScalarAsync<long>($"select count(*) from public.{from}");

    private async Task<string> RowsAsync() => (await _db.ScalarAsync<string>($"select string_agg(to_jsonb(p)::text, '|' order by id) from public.people p where tenant_id = '{_tenant}'"))!;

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
            insert into auth.users (id, email) values ('{user}', '{user:N}@people.test');
            insert into public.tenant_members (id, tenant_id, user_id, role, status) values ('{Guid.CreateVersion7()}', '{tenant}', '{user}', '{role}', 'ACTIVE');
            """);
        return user;
    }
}
