using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using AcademyPlatform.Integration.Tests.Tenancy;
using Npgsql;

namespace AcademyPlatform.Integration.Tests.People;

/// <summary>HU-02.01: registering a player with the primary guardian, through the API and directly in the database as <c>app_api</c>.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class RegisterPlayerTests : IAsyncLifetime, IDisposable
{
    private const int Repetitions = 20;

    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private Guid _tenant;
    private Guid _staff;

    public RegisterPlayerTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _db = db;
        _factory = new TenantApiFactory(db.AppApiConnectionString);
    }

    public async Task InitializeAsync()
    {
        _tenant = await CreateTenantAsync();
        _staff = await CreateMemberAsync(_tenant, "STAFF");
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose() => _factory.Dispose();

    // Criterion 1.
    [Theory]
    [InlineData("OWNER")]
    [InlineData("ADMIN")]
    [InlineData("STAFF")]
    public async Task Registers_a_player_with_a_new_guardian(string role)
    {
        Guid user = await CreateMemberAsync(_tenant, role);

        using HttpResponseMessage response = await RegisterAsync(user, _tenant, Body(b => b["player"]!["documentNumber"] = "ab123"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(["enrollmentId", "guardianId", "isPrimary", "playerId", "relationship"], body.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Guid player = body.GetProperty("playerId").GetGuid();
        Guid guardian = body.GetProperty("guardianId").GetGuid();
        Assert.Equal($"/api/v1/tenants/{_tenant}/players/{player}", response.Headers.Location!.ToString());
        Assert.Equal("MOTHER", body.GetProperty("relationship").GetString());
        Assert.True(body.GetProperty("isPrimary").GetBoolean());
        await AssertCountsAsync(people: 2, players: 1, guardians: 1, links: 1);
        Assert.Equal(1, await CountAsync($"people where id = '{player}' and first_name = 'Juan' and last_name = 'Pérez' and birth_date = '2016-05-14' and document_type = 'TI' and document_number = 'AB123' and created_by = '{user}'"));
        Assert.Equal(1, await CountAsync($"people where id = '{guardian}' and document_type = 'CC' and phone = '+573101234567' and email = 'maria@mail.test' and birth_date is null"));
        Assert.Equal(1, await CountAsync($"players where person_id = '{player}' and status = 'ACTIVE'"));
        Assert.Equal(1, await CountAsync($"guardians where person_id = '{guardian}' and notify_channel = 'WHATSAPP'"));
        Assert.Equal(1, await CountAsync($"guardian_links where guardian_id = '{guardian}' and player_id = '{player}' and relationship = 'MOTHER' and is_primary and receives_notifications and not is_emergency_contact"));
    }

    // Criterion 1: 25 hours apart, so these two never share the date.
    [Theory]
    [InlineData("Pacific/Kiritimati")]
    [InlineData("Pacific/Pago_Pago")]
    public async Task Join_date_uses_the_time_zone_of_the_academy(string timezone)
    {
        await _db.ExecuteAsync($"update public.tenants set timezone = '{timezone}' where id = '{_tenant}'");

        (await RegisterAsync(_staff, _tenant, Body())).EnsureSuccessStatusCode();

        Assert.Equal(1, await CountAsync($"players where tenant_id = '{_tenant}' and joined_at = (now() at time zone '{timezone}')::date"));
    }

    // Criterion 2.
    [Fact]
    public async Task Existing_people_are_reused_without_changes()
    {
        Guid guardian = await GuardianOfAsync(await RegisterAsync(_staff, _tenant, Body()));
        string before = await RowAsync(guardian);

        Guid byDocument = await GuardianOfAsync(await RegisterAsync(_staff, _tenant, Body(b =>
        {
            b["player"]!["documentNumber"] = "222";
            b["guardian"]!["firstName"] = "Otro nombre";
            b["guardian"]!["phone"] = "+570000000000";
        })));
        Guid byId = await GuardianOfAsync(await RegisterAsync(_staff, _tenant, Body(b =>
        {
            b["player"]!["documentNumber"] = "333";
            b["guardian"] = new JsonObject { ["existingGuardianId"] = guardian.ToString() };
        })));

        Assert.Equal(guardian, byDocument);
        Assert.Equal(guardian, byId);
        Assert.Equal(before, await RowAsync(guardian));
        await AssertCountsAsync(people: 4, players: 3, guardians: 1, links: 3);

        // The guardian becomes a player: only the empty birth date is completed.
        using HttpResponseMessage self = await RegisterAsync(_staff, _tenant, Body(b =>
        {
            b["player"] = Person("Otro", "Apellido", "CC", "42123456", "1985-01-02");
            b["guardian"] = null;
            b["relationship"] = "SELF";
        }));

        Assert.Equal(HttpStatusCode.Created, self.StatusCode);
        Assert.Equal(1, await CountAsync($"people where id = '{guardian}' and first_name = 'María' and birth_date = '1985-01-02'"));
        await AssertCountsAsync(people: 4, players: 4, guardians: 1, links: 4);
    }

    // Criterion 4.
    [Fact]
    public async Task An_adult_is_their_own_guardian()
    {
        using HttpResponseMessage response = await RegisterAsync(_staff, _tenant, Self("2000-01-01", "+573009998877"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(body.GetProperty("playerId").GetGuid(), body.GetProperty("guardianId").GetGuid());
        await AssertCountsAsync(people: 1, players: 1, guardians: 1, links: 1);
    }

    // Criterion 5.
    [Fact]
    public async Task A_viewer_cannot_register()
    {
        Guid viewer = await CreateMemberAsync(_tenant, "VIEWER");
        var id = Guid.CreateVersion7();

        using HttpResponseMessage response = await RegisterAsync(viewer, _tenant, Body());

        await AssertProblemAsync(response, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        foreach (string insert in Inserts(_tenant, id))
        {
            PostgresException ex = await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(viewer, _tenant, insert));
            Assert.Equal("42501", ex.SqlState);
        }

        Guid guardian = await GuardianOfAsync(await RegisterAsync(_staff, _tenant, Body()));
        Assert.Equal(2, await SqlAsync(viewer, _tenant, "select count(*) from public.people")); // reads
        Assert.Equal(0, await SqlAsync(viewer, _tenant, $"with u as (update public.people set first_name = 'X' where id = '{guardian}' returning 1) select count(*) from u"));
        Assert.Equal(1, await SqlAsync(_staff, _tenant, $"with u as (update public.people set first_name = 'X' where id = '{guardian}' returning 1) select count(*) from u"));
    }

    // Criterion 6: A cannot read or write B.
    [Fact]
    public async Task Another_academy_is_isolated()
    {
        Guid tenantB = await CreateTenantAsync();
        Guid staffB = await CreateMemberAsync(tenantB, "STAFF");
        Guid guardianB = await GuardianOfAsync(await RegisterAsync(staffB, tenantB, Body()));

        using HttpResponseMessage inB = await RegisterAsync(_staff, tenantB, Body(b => b["player"]!["documentNumber"] = "999"));
        using HttpResponseMessage guardianOfB = await RegisterAsync(_staff, _tenant, Body(b => b["guardian"] = new JsonObject { ["existingGuardianId"] = guardianB.ToString() }));

        await AssertProblemAsync(inB, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        await AssertProblemAsync(guardianOfB, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        await AssertCountsAsync(0, 0, 0, 0);
        foreach (string table in (string[])["people", "players", "guardians", "guardian_links"])
        {
            Assert.Equal(0, await SqlAsync(_staff, tenantB, $"select count(*) from public.{table}"));
            Assert.Equal(0, await SqlAsync(_staff, _tenant, $"select count(*) from public.{table}"));
        }

        foreach (string insert in Inserts(tenantB, Guid.CreateVersion7()))
        {
            Assert.Equal("42501", (await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(_staff, tenantB, insert))).SqlState);
            Assert.Equal("42501", (await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(_staff, _tenant, insert))).SqlState);
        }

        // A role in A cannot point to a person of B.
        PostgresException foreign = await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(_staff, _tenant, $"with i as (insert into public.players (tenant_id, person_id, status, joined_at) values ('{_tenant}', '{guardianB}', 'ACTIVE', '2026-01-01') returning 1) select count(*) from i"));
        Assert.Equal("23503", foreign.SqlState);

        (await RegisterAsync(_staff, _tenant, Body())).EnsureSuccessStatusCode(); // same documents as in B
        await AssertCountsAsync(people: 2, players: 1, guardians: 1, links: 1);
        Assert.Equal(2, await CountAsync($"people where tenant_id = '{tenantB}'"));
    }

    // Contract: 401.
    [Fact]
    public async Task A_session_is_required()
    {
        using HttpClient client = _factory.CreateClient();
        using HttpResponseMessage response = await client.PostAsJsonAsync(Url(_tenant), Body());

        await AssertProblemAsync(response, HttpStatusCode.Unauthorized, "UNAUTHENTICATED");
    }

    // Criterion 7.
    [Fact]
    public async Task An_unknown_guardian_is_not_found()
    {
        using HttpResponseMessage registered = await RegisterAsync(_staff, _tenant, Body());
        Guid player = (await registered.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("playerId").GetGuid();

        foreach (Guid id in (Guid[])[Guid.CreateVersion7(), player])
        {
            using HttpResponseMessage response = await RegisterAsync(_staff, _tenant, Body(b =>
            {
                b["player"]!["documentNumber"] = "222";
                b["guardian"] = new JsonObject { ["existingGuardianId"] = id.ToString() };
            }));
            await AssertProblemAsync(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        }

        await AssertCountsAsync(people: 2, players: 1, guardians: 1, links: 1);
    }

    // Criterion 8.
    [Fact]
    public async Task A_player_is_registered_once()
    {
        (await RegisterAsync(_staff, _tenant, Body())).EnsureSuccessStatusCode();
        long logs = await CountAsync($"audit_logs where tenant_id = '{_tenant}'");

        using HttpResponseMessage response = await RegisterAsync(_staff, _tenant, Body(b =>
        {
            b["player"]!["firstName"] = "Otro";
            b["guardian"]!["documentNumber"] = "555";
        }));

        // [Int] HU-02.25 criterion 4: registration names the player, not any person.
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        JsonElement problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("DOCUMENT_ALREADY_EXISTS", problem.GetProperty("code").GetString());
        Assert.Equal("Existe un jugador con ese documento.", problem.GetProperty("detail").GetString());
        await AssertCountsAsync(people: 2, players: 1, guardians: 1, links: 1);
        Assert.Equal(logs, await CountAsync($"audit_logs where tenant_id = '{_tenant}'"));
    }

    // Criterion 9.
    [Theory]
    [InlineData("player", "firstName", null)]
    [InlineData("player", "lastName", "Pérez\u0000")]
    [InlineData("player", "birthDate", null)]
    [InlineData("player", "birthDate", "2999-01-01")]
    [InlineData("player", "documentType", null)]
    [InlineData("player", "documentNumber", "1.088")]
    [InlineData("guardian", "firstName", null)]
    [InlineData("guardian", "documentType", null)]
    [InlineData("guardian", "documentNumber", null)]
    [InlineData("guardian", "phone", null)]
    [InlineData("guardian", "phone", "3101234567")]
    [InlineData("guardian", "email", "correo")]
    [InlineData("player", "phone", "3101234567")] // HU-02.23, criterion 2
    public async Task Invalid_data(string part, string field, string? value)
    {
        using HttpResponseMessage response = await RegisterAsync(_staff, _tenant, Body(b => b[part]![field] = value));

        await AssertInvalidAsync(response, $"{part}.{field}");
    }

    // Criterion 9.
    [Theory]
    [InlineData("player")]
    [InlineData("guardian")]
    [InlineData("relationship")]
    public async Task Missing_parts(string part)
    {
        using HttpResponseMessage response = await RegisterAsync(_staff, _tenant, Body(b => b.Remove(part)));

        await AssertInvalidAsync(response, part);
    }

    // Criterion 9: the contract takes an id or the data, and no guardian with SELF.
    [Fact]
    public async Task Ambiguous_guardian()
    {
        using HttpResponseMessage both = await RegisterAsync(_staff, _tenant, Body(b => b["guardian"]!["existingGuardianId"] = Guid.CreateVersion7().ToString()));
        using HttpResponseMessage self = await RegisterAsync(_staff, _tenant, Body(b =>
        {
            b["player"]!["birthDate"] = "2000-01-01";
            b["relationship"] = "SELF";
        }));

        await AssertInvalidAsync(both, "guardian.existingGuardianId");
        await AssertInvalidAsync(self, "guardian");
    }

    // Criterion 10.
    [Fact]
    public async Task Minors_need_another_adult()
    {
        using HttpResponseMessage self = await RegisterAsync(_staff, _tenant, Self("2016-01-01"));
        using HttpResponseMessage same = await RegisterAsync(_staff, _tenant, Body(b =>
        {
            b["guardian"]!["documentType"] = "TI";
            b["guardian"]!["documentNumber"] = "1088123456";
        }));
        await AssertInvalidAsync(self, "relationship");
        await AssertInvalidAsync(same, "guardian.documentNumber");

        // A saved minor, and a guardian registered as a player under themselves.
        Guid guardian = await GuardianOfAsync(await RegisterAsync(_staff, _tenant, Body()));
        using HttpResponseMessage minor = await RegisterAsync(_staff, _tenant, Body(b =>
        {
            b["player"]!["documentNumber"] = "222";
            b["guardian"]!["documentType"] = "TI";
            b["guardian"]!["documentNumber"] = "1088123456";
        }));
        using HttpResponseMessage samePerson = await RegisterAsync(_staff, _tenant, Body(b =>
        {
            b["player"] = Person("María", "Gómez", "CC", "42123456", "1985-01-02");
            b["guardian"] = new JsonObject { ["existingGuardianId"] = guardian.ToString() };
        }));

        await AssertProblemAsync(minor, HttpStatusCode.BadRequest, "VALIDATION_ERROR");
        await AssertProblemAsync(samePerson, HttpStatusCode.BadRequest, "VALIDATION_ERROR");
        await AssertCountsAsync(people: 2, players: 1, guardians: 1, links: 1);
        Assert.Equal(1, await CountAsync($"people where id = '{guardian}' and birth_date is null"));
    }

    // Criterion 11; HU-02.18 criterion 1: repeated, because a single race once ended in 500 in CI.
    [Fact]
    public async Task The_same_player_at_once()
    {
        for (int i = 1; i <= Repetitions; i++)
        {
            JsonObject body = Body(b =>
            {
                b["player"]!["documentNumber"] = $"71{i:D3}";
                b["guardian"]!["documentNumber"] = $"81{i:D3}";
                b["guardian"]!["phone"] = $"+573100081{i:D3}";
            });

            HttpResponseMessage[] responses = await AtOnceAsync(body, body.DeepClone().AsObject());

            AssertStatuses(i, responses, HttpStatusCode.Created, HttpStatusCode.Conflict);
            await AssertProblemAsync(responses.Single(r => r.StatusCode == HttpStatusCode.Conflict), HttpStatusCode.Conflict, "DOCUMENT_ALREADY_EXISTS");
            await AssertCountsAsync(people: 2 * i, players: i, guardians: i, links: i);
        }

        Assert.Equal(0, await _db.ScalarAsync<long>($"select count(*) from (select 1 from public.people where tenant_id = '{_tenant}' group by document_type, document_number having count(*) > 1) d"));
    }

    // Criterion 11; HU-02.18 criterion 2.
    [Fact]
    public async Task The_same_new_guardian_at_once()
    {
        for (int i = 1; i <= Repetitions; i++)
        {
            string guardian = $"82{i:D3}";
            HttpResponseMessage[] responses = await AtOnceAsync(
                Body(b => { b["player"]!["documentNumber"] = $"72{i:D3}"; b["guardian"]!["documentNumber"] = guardian; b["guardian"]!["phone"] = $"+573100082{i:D3}"; }),
                Body(b => { b["player"]!["documentNumber"] = $"73{i:D3}"; b["guardian"]!["documentNumber"] = guardian; b["guardian"]!["phone"] = $"+573100082{i:D3}"; }));

            AssertStatuses(i, responses, HttpStatusCode.Created, HttpStatusCode.Created);
            await AssertCountsAsync(people: 3 * i, players: 2 * i, guardians: i, links: 2 * i);
        }
    }

    // HU-02.18 criterion 3: a database error that is not part of the race stays a 500 and shows nothing internal.
    [Fact]
    public async Task Another_database_error_is_not_hidden()
    {
        string name = $"test_fk_{_tenant:N}";
        await _db.ExecuteAsync($"""
            create function public.{name}() returns trigger language plpgsql as $$ begin if new.tenant_id = '{_tenant}' then raise exception 'secret_detail' using errcode = '23503'; end if; return new; end $$;
            create trigger {name} before insert on public.guardian_links for each row execute function public.{name}();
            """);
        try
        {
            using HttpResponseMessage response = await RegisterAsync(_staff, _tenant, Body());

            await AssertProblemAsync(response, HttpStatusCode.InternalServerError, "INTERNAL_ERROR");
            string text = await response.Content.ReadAsStringAsync();
            foreach (string value in (string[])["secret_detail", "23503", "guardian_links", "Npgsql", "Exception"])
            {
                Assert.DoesNotContain(value, text, StringComparison.Ordinal);
            }

            await AssertCountsAsync(0, 0, 0, 0);
            Assert.Contains(_factory.ServerErrors, e => e.Contains("SqlState 23503", StringComparison.Ordinal)); // the cause stays in the server log
        }
        finally
        {
            await _db.ExecuteAsync($"drop trigger {name} on public.guardian_links; drop function public.{name}()");
        }
    }

    // HU-02.18 criterion 4: a registration the database cancels for a deadlock is tried again.
    [Fact]
    public async Task A_deadlock_is_retried()
    {
        await WithDeadlocksAsync(deadlocks: 1, async attempts =>
        {
            using HttpResponseMessage response = await RegisterAsync(_staff, _tenant, Body());

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            await AssertCountsAsync(people: 2, players: 1, guardians: 1, links: 1);
            Assert.Equal(2, await attempts());
        });
    }

    // HU-02.18 criterion 4 and HU-00.13 criterion 4: twelve deadlocks in a row end in 500, with nothing saved and nothing internal shown.
    [Fact]
    public async Task A_repeated_deadlock_saves_nothing()
    {
        await WithDeadlocksAsync(deadlocks: 100, async attempts =>
        {
            using HttpResponseMessage response = await RegisterAsync(_staff, _tenant, Body());

            await AssertProblemAsync(response, HttpStatusCode.InternalServerError, "INTERNAL_ERROR");
            string text = await response.Content.ReadAsStringAsync();
            foreach (string value in (string[])["secret_detail", "40P01", "Npgsql", "Exception"])
            {
                Assert.DoesNotContain(value, text, StringComparison.Ordinal);
            }

            await AssertCountsAsync(0, 0, 0, 0);
            Assert.Equal(12, await attempts());
        });
    }

    // Raises a deadlock on the first inserts of a player of this academy. A sequence counts them: it is not rolled back.
    private async Task WithDeadlocksAsync(int deadlocks, Func<Func<Task<long>>, Task> test)
    {
        string name = $"test_deadlock_{_tenant:N}";
        await _db.ExecuteAsync($"""
            create sequence public.{name}_seq;
            create function public.{name}() returns trigger language plpgsql security definer as $$ begin if new.tenant_id = '{_tenant}' then if nextval('public.{name}_seq') <= {deadlocks} then raise exception 'secret_detail' using errcode = '40P01'; end if; end if; return new; end $$;
            create trigger {name} before insert on public.players for each row execute function public.{name}();
            """);
        try
        {
            await test(() => _db.ScalarAsync<long>($"select last_value from public.{name}_seq"));
        }
        finally
        {
            await _db.ExecuteAsync($"drop trigger {name} on public.players; drop function public.{name}(); drop sequence public.{name}_seq");
        }
    }

    // Criterion 12.
    [Fact]
    public async Task A_failure_leaves_nothing()
    {
        string name = $"test_fail_{_tenant:N}";
        await _db.ExecuteAsync($"""
            create function public.{name}() returns trigger language plpgsql as $$ begin if new.tenant_id = '{_tenant}' then raise exception 'test'; end if; return new; end $$;
            create trigger {name} before insert on public.guardian_links for each row execute function public.{name}();
            """);
        try
        {
            using HttpResponseMessage response = await RegisterAsync(_staff, _tenant, Body());

            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
            await AssertCountsAsync(0, 0, 0, 0);
            Assert.Equal(0, await CountAsync($"audit_logs where tenant_id = '{_tenant}'"));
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
        (await RegisterAsync(_staff, _tenant, Body())).EnsureSuccessStatusCode();

        string logs = $"audit_logs where tenant_id = '{_tenant}'";
        Assert.Equal(6, await CountAsync($"{logs} and action = 'CREATE' and user_id = '{_staff}'"));
        Assert.Equal(2, await CountAsync($"{logs} and entity = 'people' and changes->'after'->>'first_name' = '[REDACTED]'"));
        Assert.Equal(1, await CountAsync($"{logs} and entity = 'guardian_links' and changes->'after'->>'relationship' = 'MOTHER'"));
        string text = (await _db.ScalarAsync<string>($"select string_agg(changes::text, ' ') from public.{logs}"))!;
        foreach (string value in (string[])["Juan", "rez", "1088123456", "2016-05-14", "Mar", "mez", "42123456", "3101234567", "mail.test", "\"TI\"", "\"CC\""])
        {
            Assert.DoesNotContain(value, text, StringComparison.Ordinal);
        }
    }

    // HU-02.23, criteria 1 and 6 (STAFF saves the positions); another academy cannot write it here.
    [Fact]
    public async Task Registers_every_enrollment_field()
    {
        JsonObject body = Body(b =>
        {
            JsonNode player = b["player"]!;
            player["gender"] = "FEMALE";
            player["joinedAt"] = "2024-02-01";
            player["phone"] = "+573001112233";
            player["email"] = "juan@mail.test";
            player["primaryPosition"] = "FORWARD";
            player["otherPositions"] = new JsonArray("MIDFIELDER");
            player["dominantFoot"] = "LEFT";
            player["leagueCardNumber"] = "ab12";
        });
        Guid tenantB = await CreateTenantAsync();
        using HttpResponseMessage foreign = await RegisterAsync(await CreateMemberAsync(tenantB, "STAFF"), _tenant, body.DeepClone().AsObject());
        await AssertProblemAsync(foreign, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        await AssertCountsAsync(0, 0, 0, 0);

        using HttpResponseMessage response = await RegisterAsync(_staff, _tenant, body);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Guid id = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("playerId").GetGuid();
        Assert.Equal(1, await CountAsync($"people where id = '{id}' and gender = 'FEMALE' and phone = '+573001112233' and email = 'juan@mail.test'"));
        Assert.Equal(1, await CountAsync($"players where person_id = '{id}' and joined_at = '2024-02-01' and dominant_foot = 'LEFT' and league_card_number = 'AB12'"));
        Assert.Equal(1, await CountAsync($"player_positions where player_id = '{id}' and position = 'FORWARD' and is_primary"));
        Assert.Equal(1, await CountAsync($"player_positions where player_id = '{id}' and position = 'MIDFIELDER' and not is_primary"));
    }

    // HU-02.23, criterion 2: the birth date is the one sent here, or the one already saved.
    [Fact]
    public async Task The_join_date_is_not_before_the_birth_date()
    {
        using HttpResponseMessage response = await RegisterAsync(_staff, _tenant, Body(b => b["player"]!["joinedAt"] = "2016-05-13"));

        await AssertInvalidAsync(response, "player.joinedAt");
    }

    // HU-02.23, criterion 3.
    [Fact]
    public async Task A_self_guardian_needs_a_phone()
    {
        using HttpResponseMessage newPerson = await RegisterAsync(_staff, _tenant, Self("2000-01-01"));
        await AssertInvalidAsync(newPerson, "player.phone");

        Guid guardian = await GuardianOfAsync(await RegisterAsync(_staff, _tenant, Body()));
        await _db.ExecuteAsync($"update public.people set phone = null where id = '{guardian}'");
        using HttpResponseMessage existing = await RegisterAsync(_staff, _tenant, Body(b =>
        {
            b["player"] = Person("María", "Gómez", "CC", "42123456", "1985-01-02");
            b["guardian"] = null;
            b["relationship"] = "SELF";
        }));

        await AssertProblemAsync(existing, HttpStatusCode.Conflict, "GUARDIAN_PHONE_REQUIRED");
        await AssertCountsAsync(people: 2, players: 1, guardians: 1, links: 1);
    }

    // HU-02.23, criterion 4.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task A_registered_guardian_needs_a_phone(bool byId)
    {
        Guid guardian = await GuardianOfAsync(await RegisterAsync(_staff, _tenant, Body()));
        await _db.ExecuteAsync($"update public.people set phone = null where id = '{guardian}'");
        JsonObject Second(string? phone) => Body(b =>
        {
            b["player"]!["documentNumber"] = "222";
            if (byId)
            {
                b["guardian"] = new JsonObject { ["existingGuardianId"] = guardian.ToString() };
            }

            b["guardian"]!["phone"] = phone;
        });

        using HttpResponseMessage without = await RegisterAsync(_staff, _tenant, Second(null));
        await AssertProblemAsync(without, HttpStatusCode.Conflict, "GUARDIAN_PHONE_REQUIRED");
        await AssertCountsAsync(people: 2, players: 1, guardians: 1, links: 1);

        Assert.Equal(guardian, await GuardianOfAsync(await RegisterAsync(_staff, _tenant, Second("+573005556677"))));
        Assert.Equal(1, await CountAsync($"people where id = '{guardian}' and phone = '+573005556677'"));
    }

    // HU-02.23, criterion 5.
    [Fact]
    public async Task Saved_data_is_only_completed()
    {
        Guid guardian = await GuardianOfAsync(await RegisterAsync(_staff, _tenant, Body()));
        await _db.ExecuteAsync($"update public.people set gender = 'FEMALE', email = null where id = '{guardian}'");

        using HttpResponseMessage response = await RegisterAsync(_staff, _tenant, Body(b =>
        {
            b["player"] = Person("Otro", "Apellido", "CC", "42123456", "1985-01-02");
            b["player"]!["gender"] = "MALE";
            b["player"]!["phone"] = "+570000000000";
            b["player"]!["email"] = "nuevo@mail.test";
            b["guardian"] = null;
            b["relationship"] = "SELF";
        }));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(1, await CountAsync($"people where id = '{guardian}' and first_name = 'María' and gender = 'FEMALE' and phone = '+573101234567' and email = 'nuevo@mail.test'"));
    }

    // [Int] HU-02.24 criterion 1: no person, role, link or audit entry remains.
    [Theory]
    [InlineData(false, "guardian.phone")]
    [InlineData(true, "player.phone")]
    public async Task Another_guardian_phone_cannot_be_registered(bool self, string field)
    {
        await GuardianOfAsync(await RegisterAsync(_staff, _tenant, Body()));
        long logs = await CountAsync($"audit_logs where tenant_id = '{_tenant}'");
        JsonObject body = self ? Self("1990-01-01", "+573101234567") : Body(b => b["guardian"]!["documentNumber"] = "999");
        body["player"]!["documentNumber"] = "222";
        using HttpResponseMessage response = await RegisterAsync(_staff, _tenant, body);
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        JsonElement problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("GUARDIAN_PHONE_ALREADY_EXISTS", problem.GetProperty("code").GetString());
        Assert.Equal("Ese celular ya es de otro acudiente.", problem.GetProperty("errors").GetProperty(field)[0].GetString());
        await AssertCountsAsync(2, 1, 1, 1);
        Assert.Equal(logs, await CountAsync($"audit_logs where tenant_id = '{_tenant}'"));
    }

    // [Int] HU-02.24 criterion 4: siblings and their guardian may share a phone.
    [Fact]
    public async Task Players_can_share_the_guardian_phone()
    {
        for (int i = 1; i <= 2; i++)
        {
            using HttpResponseMessage response = await RegisterAsync(_staff, _tenant, Body(b =>
            {
                b["player"]!["documentNumber"] = $"100{i}";
                b["player"]!["phone"] = "+573101234567";
            }));
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        await AssertCountsAsync(3, 2, 1, 2);
    }

    // [Int] HU-02.24 criterion 5: force overlapping serializable reads, twenty times.
    [Fact]
    public async Task Different_guardians_with_the_same_phone_at_once()
    {
        for (int i = 1; i <= 20; i++)
        {
            string phone = $"+573100099{i:D3}";
            JsonObject BodyFor(int side) => Body(b =>
            {
                b["player"]!["documentNumber"] = $"P{i:D3}{side}";
                b["guardian"]!["documentNumber"] = $"G{i:D3}{side}";
                b["guardian"]!["phone"] = phone;
            });
            HttpResponseMessage[] responses = await AtOnceAsync(BodyFor(1), BodyFor(2));
            try
            {
                AssertStatuses(i, responses, HttpStatusCode.Created, HttpStatusCode.Conflict);
                await AssertProblemAsync(responses.Single(r => r.StatusCode == HttpStatusCode.Conflict), HttpStatusCode.Conflict, "GUARDIAN_PHONE_ALREADY_EXISTS");
                Assert.Equal(1, await CountAsync($"people p join public.guardians g on g.person_id = p.id where p.tenant_id = '{_tenant}' and p.phone = '{phone}'"));
                await AssertCountsAsync(2 * i, i, i, i);
            }
            finally
            {
                foreach (HttpResponseMessage response in responses)
                {
                    response.Dispose();
                }
            }
        }
    }

    // [Int] HU-02.24 criterion 6: only live guardians of this academy reserve the phone.
    [Fact]
    public async Task Another_academy_and_deleted_guardians_do_not_reserve_the_phone()
    {
        Guid tenantB = await CreateTenantAsync();
        Guid staffB = await CreateMemberAsync(tenantB, "STAFF");
        Guid guardianB = await GuardianOfAsync(await RegisterAsync(staffB, tenantB, Body()));
        string beforeB = await RowAsync(guardianB);
        Guid guardian = await GuardianOfAsync(await RegisterAsync(_staff, _tenant, Body()));
        await _db.ExecuteAsync($"update public.people set deleted_at = now() where id = '{guardian}'");
        using HttpResponseMessage response = await RegisterAsync(_staff, _tenant, Body(b =>
        {
            b["player"]!["documentNumber"] = "222";
            b["guardian"]!["documentNumber"] = "333";
        }));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(beforeB, await RowAsync(guardianB));
        Assert.Equal(1, await CountAsync($"people p join public.guardians g on g.person_id = p.id where p.tenant_id = '{_tenant}' and p.phone = '+573101234567' and p.deleted_at is null"));
    }

    private static string Url(Guid tenant) => $"/api/v1/tenants/{tenant}/players";

    private static JsonObject Person(string firstName, string lastName, string type, string number, string birthDate) => new()
    {
        ["firstName"] = firstName,
        ["lastName"] = lastName,
        ["documentType"] = type,
        ["documentNumber"] = number,
        ["birthDate"] = birthDate,
    };

    private static JsonObject Body(Action<JsonObject>? change = null)
    {
        var body = new JsonObject
        {
            ["player"] = Person("Juan", "Pérez", "TI", "1088123456", "2016-05-14"),
            ["guardian"] = new JsonObject
            {
                ["firstName"] = "María",
                ["lastName"] = "Gómez",
                ["documentType"] = "CC",
                ["documentNumber"] = "42123456",
                ["phone"] = "+573101234567",
                ["email"] = "maria@mail.test",
            },
            ["relationship"] = "MOTHER",
        };
        change?.Invoke(body);
        return body;
    }

    private static JsonObject Self(string birthDate, string? phone = null) => Body(b =>
    {
        b["player"]!["birthDate"] = birthDate;
        b["player"]!["phone"] = phone;
        b["guardian"] = null;
        b["relationship"] = "SELF";
    });

    private static string[] Inserts(Guid tenant, Guid id) =>
    [
        .. new[]
        {
            $"insert into public.people (id, tenant_id, first_name, last_name) values ('{id}', '{tenant}', 'X', 'X')",
            $"insert into public.players (tenant_id, person_id, status, joined_at) values ('{tenant}', '{id}', 'ACTIVE', '2026-01-01')",
            $"insert into public.guardians (tenant_id, person_id, notify_channel) values ('{tenant}', '{id}', 'EMAIL')",
            $"insert into public.guardian_links (tenant_id, guardian_id, player_id, relationship, is_primary, receives_notifications, is_emergency_contact) values ('{tenant}', '{id}', '{id}', 'OTHER', true, true, false)",
        }.Select(i => $"with i as ({i} returning 1) select count(*) from i"),
    ];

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
        await AssertCountsAsync(0, 0, 0, 0);
    }

    // On an unexpected status, says which repetition failed and what the API logged (HU-02.18: CI kept no server exception).
    private void AssertStatuses(int repetition, HttpResponseMessage[] responses, params HttpStatusCode[] expected)
    {
        HttpStatusCode[] actual = [.. responses.Select(r => r.StatusCode).Order()];
        Assert.True(
            actual.SequenceEqual(expected.Order()),
            $"Repetition {repetition}: [{string.Join(", ", actual)}]. Server errors: {string.Join(" | ", _factory.ServerErrors)}");
    }

    private async Task AssertCountsAsync(long people, long players, long guardians, long links)
    {
        string where = $"where tenant_id = '{_tenant}'";
        Assert.Equal(
            (people, players, guardians, links),
            (await CountAsync($"people {where}"), await CountAsync($"players {where}"), await CountAsync($"guardians {where}"), await CountAsync($"guardian_links {where} and is_primary")));
    }

    private async Task<HttpResponseMessage> RegisterAsync(Guid user, Guid tenant, JsonObject body)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        return await client.PostAsJsonAsync(Url(tenant), body);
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

        Task<HttpResponseMessage>[] running = [.. bodies.Select(b => RegisterAsync(_staff, _tenant, b))];
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        while (await _db.ScalarAsync<long>("select count(*) from pg_stat_activity where wait_event_type = 'Lock' and query ~ 'INSERT INTO (people|audit_logs)' and pid <> pg_backend_pid()") < bodies.Length)
        {
            await Task.Delay(50, timeout.Token);
        }

        await transaction.CommitAsync();
        return await Task.WhenAll(running);
    }

    private Task<long> SqlAsync(Guid user, Guid tenant, string sql) =>
        _db.ScalarAsync<long>($"set request.jwt.claims = '{{\"sub\":\"{user}\"}}'; set request.jwt.claim.sub = '{user}'; set app.tenant_id = '{tenant}'; {sql}", _db.AppApiConnectionString);

    private Task<long> CountAsync(string from) => _db.ScalarAsync<long>($"select count(*) from public.{from}");

    private async Task<string> RowAsync(Guid person) => (await _db.ScalarAsync<string>($"select to_jsonb(p)::text from public.people p where id = '{person}'"))!;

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
