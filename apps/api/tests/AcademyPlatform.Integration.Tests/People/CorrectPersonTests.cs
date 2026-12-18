using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using AcademyPlatform.Integration.Tests.Tenancy;
using Npgsql;

namespace AcademyPlatform.Integration.Tests.People;

/// <summary>HU-02.10: correcting the data of a player or a guardian.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class CorrectPersonTests : IAsyncLifetime, IDisposable
{
    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private Guid _tenant;
    private Guid _admin;
    private Guid _player;
    private Guid _guardian;

    public CorrectPersonTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _db = db;
        _factory = new TenantApiFactory(db.AppApiConnectionString);
    }

    public async Task InitializeAsync()
    {
        _tenant = await CreateTenantAsync();
        _admin = await CreateMemberAsync(_tenant, "ADMIN");
        (_player, _guardian) = await CreatePlayerAsync(_admin, _tenant, "1088123456", "42123456");
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose() => _factory.Dispose();

    // Criterion 1.
    [Theory]
    [InlineData("OWNER")]
    [InlineData("ADMIN")]
    public async Task Corrects_the_data_sent(string role)
    {
        Guid user = await CreateMemberAsync(_tenant, role);
        var body = new JsonObject
        {
            ["firstName"] = "Juan José",
            ["lastName"] = "Pérez Gómez",
            ["documentType"] = "RC",
            ["documentNumber"] = "ab123",
            ["birthDate"] = "2016-06-15",
            ["phone"] = "+573001112233",
            ["email"] = "juan@mail.test",
        };

        using HttpResponseMessage response = await CorrectAsync(user, _tenant, _player, body);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        JsonElement json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(["birthDate", "documentNumber", "documentType", "email", "firstName", "id", "lastName", "phone"], json.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.Equal((_player, "AB123", "RC"), (json.GetProperty("id").GetGuid(), json.GetProperty("documentNumber").GetString(), json.GetProperty("documentType").GetString()));
        Assert.Equal(1, await CountAsync($"""
            people where id = '{_player}' and first_name = 'Juan José' and last_name = 'Pérez Gómez' and document_type = 'RC' and document_number = 'AB123'
              and birth_date = '2016-06-15' and phone = '+573001112233' and email = 'juan@mail.test' and updated_by = '{user}'
            """));

        string guardian = await RowAsync(_guardian, "phone");
        (await CorrectAsync(user, _tenant, _guardian, new() { ["phone"] = "+573209998877" })).EnsureSuccessStatusCode();
        Assert.Equal(guardian, await RowAsync(_guardian, "phone"));
        Assert.Equal(1, await CountAsync($"people where id = '{_guardian}' and phone = '+573209998877'"));
    }

    // Criterion 2.
    [Fact]
    public async Task A_document_belongs_to_one_person()
    {
        string before = await RowAsync(_player);

        using HttpResponseMessage response = await CorrectAsync(_admin, _tenant, _player, new() { ["documentType"] = "CC", ["documentNumber"] = "42123456" });

        await AssertProblemAsync(response, HttpStatusCode.Conflict, "DOCUMENT_ALREADY_EXISTS");
        Assert.Equal(before, await RowAsync(_player));

        HttpResponseMessage[] responses = await Task.WhenAll(
            CorrectAsync(_admin, _tenant, _player, new() { ["documentType"] = "PA", ["documentNumber"] = "X999" }),
            CorrectAsync(_admin, _tenant, _guardian, new() { ["documentType"] = "PA", ["documentNumber"] = "x999" }));
        Assert.Equal([HttpStatusCode.OK, HttpStatusCode.Conflict], responses.Select(r => r.StatusCode).Order());
        Assert.Equal(1, await CountAsync($"people where tenant_id = '{_tenant}' and document_number = 'X999'"));
    }

    // Criterion 3.
    [Fact]
    public async Task Guardians_and_grantors_stay_adults()
    {
        (Guid own, _) = await CreatePlayerAsync(_admin, _tenant, "555", null, "1990-01-01");
        (Guid adult, _) = await CreatePlayerAsync(_admin, _tenant, "666", "42123456", "1990-01-01");
        (await PostAsync(_admin, $"/api/v1/tenants/{_tenant}/consents", new JsonObject
        {
            ["subjectPersonId"] = adult.ToString(),
            ["grantedByPersonId"] = adult.ToString(),
            ["purpose"] = "GENERAL",
            ["policyVersion"] = "1.0",
            ["channel"] = "APP",
        })).EnsureSuccessStatusCode();
        JsonObject minor() => new() { ["birthDate"] = "2015-01-01" };

        foreach (Guid person in (Guid[])[_guardian, own, adult])
        {
            string before = await RowAsync(person);
            using HttpResponseMessage response = await CorrectAsync(_admin, _tenant, person, minor());
            await AssertProblemAsync(response, HttpStatusCode.Conflict, "PERSON_MUST_BE_ADULT");
            Assert.Equal(before, await RowAsync(person));
        }

        using HttpResponseMessage player = await CorrectAsync(_admin, _tenant, _player, minor());
        Assert.Equal(HttpStatusCode.OK, player.StatusCode);
    }

    // Criterion 4.
    [Theory]
    [InlineData("""{"firstName":""}""", "firstName")]
    [InlineData("""{"lastName":"Pérez\u0000"}""", "lastName")]
    [InlineData("""{"documentNumber":"1.088"}""", "documentNumber")]
    [InlineData("""{"phone":"3101234567"}""", "phone")]
    [InlineData("""{"email":"correo"}""", "email")]
    [InlineData("""{"birthDate":"2999-01-01"}""", "birthDate")]
    [InlineData("""{"birthDate":"1899-12-31"}""", "birthDate")]
    [InlineData("{}", "body")]
    public async Task Invalid_data(string json, string field)
    {
        string before = await RowAsync(_player);

        using HttpResponseMessage response = await CorrectAsync(_admin, _tenant, _player, JsonNode.Parse(json)!.AsObject());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("VALIDATION_ERROR", body.GetProperty("code").GetString());
        Assert.Contains(field, body.GetProperty("errors").EnumerateObject().Select(p => p.Name));
        Assert.Equal(before, await RowAsync(_player));
    }

    // [Int] Criterion 11: the same day the player joined is the last one accepted.
    [Fact]
    public async Task A_birth_date_is_not_after_the_joined_date()
    {
        await _db.ExecuteAsync($"update public.players set joined_at = '2020-03-10' where person_id = '{_player}'");
        string before = await RowAsync(_player);

        using HttpResponseMessage after = await CorrectAsync(_admin, _tenant, _player, new() { ["birthDate"] = "2020-03-11" });

        Assert.Equal(HttpStatusCode.BadRequest, after.StatusCode);
        JsonElement problem = await after.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("VALIDATION_ERROR", problem.GetProperty("code").GetString());
        Assert.Equal("La fecha de nacimiento no puede ser posterior a la fecha de ingreso.", problem.GetProperty("errors").GetProperty("birthDate")[0].GetString());
        Assert.Equal(before, await RowAsync(_player));
        using HttpResponseMessage sameDay = await CorrectAsync(_admin, _tenant, _player, new() { ["birthDate"] = "2020-03-10" });
        Assert.Equal(HttpStatusCode.OK, sameDay.StatusCode);
    }

    // Criterion 5.
    [Theory]
    [InlineData("STAFF")]
    [InlineData("VIEWER")]
    public async Task Other_roles_cannot_correct(string role)
    {
        Guid user = await CreateMemberAsync(_tenant, role);
        string before = await RowAsync(_player);

        using HttpResponseMessage response = await CorrectAsync(user, _tenant, _player, new() { ["firstName"] = "Otro" });

        await AssertProblemAsync(response, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        Assert.Equal(before, await RowAsync(_player));
    }

    // Criterion 6: A cannot read or write B.
    [Fact]
    public async Task Another_academy_is_isolated()
    {
        Guid tenantB = await CreateTenantAsync();
        Guid adminB = await CreateMemberAsync(tenantB, "ADMIN");
        (Guid playerB, _) = await CreatePlayerAsync(adminB, tenantB, "1088123456", "42123456");
        string before = await RowAsync(playerB);

        foreach (Guid tenant in (Guid[])[_tenant, tenantB])
        {
            using HttpResponseMessage response = await CorrectAsync(_admin, tenant, playerB, new() { ["firstName"] = "Otro" });
            await AssertProblemAsync(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        }

        Assert.Equal(before, await RowAsync(playerB));
    }

    // Criterion 7.
    [Fact]
    public async Task Only_players_and_guardians_are_found()
    {
        var member = Guid.CreateVersion7();
        await _db.ExecuteAsync($"insert into public.people (id, tenant_id, first_name, last_name) values ('{member}', '{_tenant}', 'Ana', 'Restrepo')");

        foreach (Guid person in (Guid[])[Guid.CreateVersion7(), member])
        {
            using HttpResponseMessage response = await CorrectAsync(_admin, _tenant, person, new() { ["firstName"] = "Otro" });
            await AssertProblemAsync(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        }

        Assert.Equal(1, await CountAsync($"people where id = '{member}' and first_name = 'Ana'"));
    }

    // Criterion 8. An open transaction holds the row until both requests are waiting.
    [Fact]
    public async Task Two_corrections_at_once_keep_both_fields()
    {
        await using var connection = new NpgsqlConnection(_db.AdminConnectionString);
        await connection.OpenAsync();
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();
        await using (var lockRow = new NpgsqlCommand($"select 1 from public.people where id = '{_player}' for update", connection, transaction))
        {
            await lockRow.ExecuteNonQueryAsync();
        }

        Task<HttpResponseMessage>[] running =
        [
            CorrectAsync(_admin, _tenant, _player, new() { ["firstName"] = "Juan José" }),
            CorrectAsync(_admin, _tenant, _player, new() { ["phone"] = "+573001112233" }),
        ];
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        while (await _db.ScalarAsync<long>("select count(*) from pg_stat_activity where wait_event_type = 'Lock' and query ~ 'UPDATE people' and pid <> pg_backend_pid()") < 2)
        {
            await Task.Delay(50, timeout.Token);
        }

        await transaction.CommitAsync();
        HttpResponseMessage[] responses = await Task.WhenAll(running);

        Assert.All(responses, r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
        Assert.Equal(1, await CountAsync($"people where id = '{_player}' and first_name = 'Juan José' and phone = '+573001112233'"));
    }

    // Criterion 9.
    [Fact]
    public async Task A_failure_changes_nothing()
    {
        string before = await RowAsync(_player);
        long logs = await CountAsync($"audit_logs where tenant_id = '{_tenant}'");
        string name = $"test_fail_{_tenant:N}";
        await _db.ExecuteAsync($"""
            create function public.{name}() returns trigger language plpgsql as $$ begin if new.tenant_id = '{_tenant}' then raise exception 'test'; end if; return new; end $$;
            create trigger {name} before update on public.people for each row execute function public.{name}();
            """);
        try
        {
            using HttpResponseMessage response = await CorrectAsync(_admin, _tenant, _player, new() { ["firstName"] = "Otro" });

            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
            Assert.Equal(before, await RowAsync(_player));
            Assert.Equal(logs, await CountAsync($"audit_logs where tenant_id = '{_tenant}'"));
        }
        finally
        {
            await _db.ExecuteAsync($"drop trigger {name} on public.people; drop function public.{name}()");
        }
    }

    // Criterion 10.
    [Fact]
    public async Task The_audit_log_hides_personal_data()
    {
        (await CorrectAsync(_admin, _tenant, _guardian, new() { ["firstName"] = "Mariela", ["documentNumber"] = "52987654", ["phone"] = "+573209998877" })).EnsureSuccessStatusCode();

        string logs = $"audit_logs where tenant_id = '{_tenant}' and action = 'UPDATE' and entity = 'people'";
        Assert.Equal(1, await CountAsync($$"""
            {{logs}} and entity_id = '{{_guardian}}' and user_id = '{{_admin}}' and created_at is not null and changes = '{
              "before": {"first_name": "[REDACTED]", "document_number": "[REDACTED]", "phone": "[REDACTED]"},
              "after": {"first_name": "[REDACTED]", "document_number": "[REDACTED]", "phone": "[REDACTED]"} }'::jsonb
            """));
        string text = (await _db.ScalarAsync<string>($"select string_agg(changes::text, ' ') from public.{logs}"))!;
        foreach (string value in (string[])["Mar", "52987654", "42123456", "3209998877", "3101234567"])
        {
            Assert.DoesNotContain(value, text, StringComparison.Ordinal);
        }
    }

    // [Int] HU-02.13 criterion 1: documents of migrant families (PPT, PEP, FOREIGN_ID) at registration and correction.
    [Fact]
    public async Task Migrant_documents_are_accepted()
    {
        using HttpResponseMessage registered = await PostAsync(_admin, $"/api/v1/tenants/{_tenant}/players", new JsonObject
        {
            ["player"] = new JsonObject { ["firstName"] = "Ana", ["lastName"] = "Soto", ["documentType"] = "PPT", ["documentNumber"] = "5123456", ["birthDate"] = "2015-02-03" },
            ["guardian"] = new JsonObject { ["existingGuardianId"] = _guardian.ToString() },
            ["relationship"] = "MOTHER",
        });
        Assert.Equal(HttpStatusCode.Created, registered.StatusCode);
        Assert.Equal(1, await CountAsync($"people where tenant_id = '{_tenant}' and document_type = 'PPT' and document_number = '5123456'"));

        foreach (string type in (string[])["PEP", "FOREIGN_ID"])
        {
            using HttpResponseMessage corrected = await CorrectAsync(_admin, _tenant, _guardian, new JsonObject { ["documentType"] = type });
            Assert.Equal(HttpStatusCode.OK, corrected.StatusCode);
            Assert.Equal(1, await CountAsync($"people where id = '{_guardian}' and document_type = '{type}'"));
        }

        using HttpResponseMessage invalid = await CorrectAsync(_admin, _tenant, _guardian, new JsonObject { ["documentType"] = "XX" });
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.Equal("VALIDATION_ERROR", (await invalid.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("code").GetString());
        Assert.Equal(1, await CountAsync($"people where id = '{_guardian}' and document_type = 'FOREIGN_ID'"));
    }

    // Contract: 401.
    [Fact]
    public async Task A_session_is_required()
    {
        using HttpClient client = _factory.CreateClient();
        using HttpResponseMessage response = await client.PatchAsJsonAsync(Url(_tenant, _player), new JsonObject { ["firstName"] = "Otro" });

        await AssertProblemAsync(response, HttpStatusCode.Unauthorized, "UNAUTHENTICATED");
    }

    // [Int] HU-02.24 criteria 3 and 4, including legacy duplicates.
    [Fact]
    public async Task Guardian_phone_changes_are_unique_but_players_can_repeat()
    {
        (_, Guid other) = await CreatePlayerAsync(_admin, _tenant, "222", "333");
        string before = await RowAsync(other);
        long logs = await CountAsync($"audit_logs where tenant_id = '{_tenant}'");
        using HttpResponseMessage conflict = await CorrectAsync(_admin, _tenant, other, new() { ["phone"] = "+573101234567", ["firstName"] = "Otro" });
        Assert.Equal(HttpStatusCode.Conflict, conflict.StatusCode);
        JsonElement problem = await conflict.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("GUARDIAN_PHONE_ALREADY_EXISTS", problem.GetProperty("code").GetString());
        Assert.Equal("Ese celular ya es de otro acudiente.", problem.GetProperty("errors").GetProperty("phone")[0].GetString());
        Assert.Equal(before, await RowAsync(other));
        Assert.Equal(logs, await CountAsync($"audit_logs where tenant_id = '{_tenant}'"));
        using HttpResponseMessage player = await CorrectAsync(_admin, _tenant, _player, new() { ["phone"] = "+573101234567" });
        Assert.Equal(HttpStatusCode.OK, player.StatusCode);
        await _db.ExecuteAsync($"update public.people set phone = '+573101234567' where id = '{other}'");
        using HttpResponseMessage same = await CorrectAsync(_admin, _tenant, other, new() { ["phone"] = "+573101234567" });
        using HttpResponseMessage name = await CorrectAsync(_admin, _tenant, other, new() { ["firstName"] = "Otro" });
        Assert.Equal(HttpStatusCode.OK, same.StatusCode);
        Assert.Equal(HttpStatusCode.OK, name.StatusCode);
        Assert.Equal(3, await CountAsync($"people where tenant_id = '{_tenant}' and phone = '+573101234567'"));
    }

    private static string Url(Guid tenant, Guid person) => $"/api/v1/tenants/{tenant}/people/{person}";

    private async Task<HttpResponseMessage> CorrectAsync(Guid user, Guid tenant, Guid person, JsonObject body)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        return await client.PatchAsJsonAsync(Url(tenant, person), body);
    }

    // The row without the audit columns and the given columns.
    private async Task<string> RowAsync(Guid person, string except = "") =>
        (await _db.ScalarAsync<string>($"select (to_jsonb(p) - array['updated_at', 'updated_by', '{except}'])::text from public.people p where id = '{person}'"))!;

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

    private async Task<HttpResponseMessage> PostAsync(Guid user, string url, JsonObject body)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        return await client.PostAsJsonAsync(url, body);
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
            insert into auth.users (id, email) values ('{user}', '{user:N}@people.test');
            insert into public.tenant_members (id, tenant_id, user_id, role, status) values ('{Guid.CreateVersion7()}', '{tenant}', '{user}', '{role}', 'ACTIVE');
            """);
        return user;
    }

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

    private Task<long> SqlAsync(Guid user, Guid tenant, string sql) =>
        _db.ScalarAsync<long>($"set request.jwt.claims = '{{\"sub\":\"{user}\"}}'; set request.jwt.claim.sub = '{user}'; set app.tenant_id = '{tenant}'; {sql}", _db.AppApiConnectionString);

    private Task<long> CountAsync(string from) => _db.ScalarAsync<long>($"select count(*) from public.{from}");
}
