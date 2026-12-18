using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using AcademyPlatform.Integration.Tests.Tenancy;
using Npgsql;

namespace AcademyPlatform.Integration.Tests.Billing;

/// <summary>HU-05.01 and HU-05.04: registering a payment split among charges and reversing it, through the API and directly in the database as <c>app_api</c>.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class PaymentTests : IAsyncLifetime, IDisposable
{
    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private Guid _tenant;
    private Guid _admin;
    private Guid _staff;
    private Guid _concept;
    private Guid _player;
    private Guid _sibling;
    private Guid _guardian;
    private DateOnly _today;

    public PaymentTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _db = db;
        _factory = new TenantApiFactory(db.AppApiConnectionString);
    }

    public async Task InitializeAsync()
    {
        _tenant = await CreateTenantAsync();
        _admin = await CreateMemberAsync(_tenant, "ADMIN");
        _staff = await CreateMemberAsync(_tenant, "STAFF", "Diego Pérez");
        _concept = await CreateConceptAsync(_admin, _tenant);
        (_player, _guardian) = await CreatePlayerAsync(_admin, _tenant, "Juan", "1000001", "2000001");
        (_sibling, Guid guardian) = await CreatePlayerAsync(_admin, _tenant, "Tomás", "1000002", "2000001");
        Assert.Equal(_guardian, guardian);
        _today = DateOnly.Parse(
            await _db.ScalarAsync<string>($"select to_char(now() at time zone timezone, 'YYYY-MM-DD') from public.tenants where id = '{_tenant}'") ?? "",
            CultureInfo.InvariantCulture);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose() => _factory.Dispose();

    // [Int] Criteria 1 and 8: one payment covers two siblings; the first charge is left PARTIAL and the second PAID, and the
    // payment keeps the balances, the pending total of the responsible guardian and who registered it.
    [Fact]
    public async Task A_payment_covers_charges_of_siblings()
    {
        Guid uniform = await InsertChargeAsync(_player, 120000, "Uniforme completo");
        Guid monthly = await InsertChargeAsync(_sibling, 100000, "Mensualidad");
        await InsertChargeAsync(_sibling, 50000, "Torneo");

        JsonElement body = await PaidAsync(_staff, Payment(160000, (uniform, 60000), (monthly, 100000)));

        Assert.Equal(("RC-000001", 160000m, "NEQUI", "CONFIRMED", Date(_today)), (body.GetProperty("receiptCode").GetString(), body.GetProperty("amount").GetDecimal(),
            body.GetProperty("method").GetString(), body.GetProperty("status").GetString(), body.GetProperty("paidOn").GetString()));
        Assert.Equal((_guardian, "María Gómez", "Diego Pérez", 110000m), (body.GetProperty("payer").GetProperty("id").GetGuid(),
            body.GetProperty("payer").GetProperty("fullName").GetString(), body.GetProperty("registeredByName").GetString(), body.GetProperty("pendingAfter").GetDecimal()));
        Assert.Equal(["Mensualidad|Tomás Pérez|100000|0", "Uniforme completo|Juan Pérez|60000|60000"], Allocations(body));
        Assert.Equal(1, await CountAsync($"charges where id = '{uniform}' and status = 'PARTIAL'"));
        Assert.Equal(1, await CountAsync($"charges where id = '{monthly}' and status = 'PAID'"));
        Assert.Equal(body.GetRawText(), (await ReadAsync(_staff, body.GetProperty("id").GetGuid())).GetRawText());
    }

    // [Int] Criterion 2: a secondary guardian pays the charges of their player; not those of a player they are not linked to.
    [Fact]
    public async Task Only_a_linked_guardian_pays()
    {
        Guid uniform = await InsertChargeAsync(_player, 120000, "Uniforme");
        Guid monthly = await InsertChargeAsync(_sibling, 100000, "Mensualidad");
        Guid father = await LinkAsync(_sibling, "2000009");

        using HttpResponseMessage both = await SendAsync(_admin, HttpMethod.Post, Url(_tenant), Payment(220000, father, (uniform, 120000), (monthly, 100000)));
        await AssertProblemAsync(both, HttpStatusCode.Conflict, "PAYER_NOT_LINKED");
        Assert.Equal(0, await CountAsync($"payments where tenant_id = '{_tenant}'"));
        Assert.Equal(2, await CountAsync($"charges where tenant_id = '{_tenant}' and status = 'PENDING'"));

        JsonElement body = await PaidAsync(_admin, Payment(100000, father, (monthly, 100000)));
        Assert.Equal(father, body.GetProperty("payer").GetProperty("id").GetGuid());
    }

    // [Int] Criterion 3: more than the balance, a paid or void charge and allocations that do not add up change nothing.
    [Fact]
    public async Task Allocations_follow_the_balance()
    {
        Guid uniform = await InsertChargeAsync(_player, 120000, "Uniforme");
        Guid paid = await InsertChargeAsync(_player, 50000, "Matrícula", "PAID");
        Guid voided = await InsertChargeAsync(_player, 50000, "Torneo", "VOID");

        using HttpResponseMessage more = await SendAsync(_admin, HttpMethod.Post, Url(_tenant), Payment(130000, (uniform, 130000)));
        await AssertProblemAsync(more, HttpStatusCode.Conflict, "ALLOCATION_EXCEEDS_BALANCE");
        foreach (Guid charge in (Guid[])[paid, voided])
        {
            using HttpResponseMessage closed = await SendAsync(_admin, HttpMethod.Post, Url(_tenant), Payment(10000, (charge, 10000)));
            await AssertProblemAsync(closed, HttpStatusCode.Conflict, "CHARGE_ALREADY_PAID");
        }

        using HttpResponseMessage credit = await SendAsync(_admin, HttpMethod.Post, Url(_tenant), Payment(130000, (uniform, 120000)));
        await AssertFieldAsync(credit, "allocations");
        JsonObject tomorrow = Payment(120000, (uniform, 120000));
        tomorrow["paidOn"] = Date(_today.AddDays(1));
        using HttpResponseMessage future = await SendAsync(_admin, HttpMethod.Post, Url(_tenant), tomorrow);
        await AssertFieldAsync(future, "paidOn");

        Assert.Equal(0, await CountAsync($"payments where tenant_id = '{_tenant}'"));
        Assert.Equal(1, await CountAsync($"charges where id = '{uniform}' and status = 'PENDING'"));
    }

    // [Int] Criterion 12: cents in the payment or in an allocation are refused and nothing is saved.
    [Fact]
    public async Task A_payment_has_no_cents()
    {
        Guid uniform = await InsertChargeAsync(_player, 120000, "Uniforme");
        Guid tournament = await InsertChargeAsync(_player, 120000, "Torneo");

        using HttpResponseMessage payment = await SendAsync(_admin, HttpMethod.Post, Url(_tenant), Payment(80000.50m, (uniform, 80000.50m)));
        await AssertFieldAsync(payment, "amount");
        using HttpResponseMessage allocations = await SendAsync(_admin, HttpMethod.Post, Url(_tenant), Payment(80000, (uniform, 40000.50m), (tournament, 39999.50m)));
        await AssertFieldAsync(allocations, "allocations[0].amount");

        Assert.Equal(0, await CountAsync($"payments where tenant_id = '{_tenant}'"));
    }

    // [Int] Criterion 4: the same key with the same request registers one payment, also at once; with another request, 409; without it, 400.
    [Fact]
    public async Task The_same_key_registers_one_payment()
    {
        Guid uniform = await InsertChargeAsync(_player, 120000, "Uniforme");
        JsonObject request = Payment(40000, (uniform, 40000));
        string key = Guid.NewGuid().ToString();

        HttpResponseMessage[] responses = await Task.WhenAll(Enumerable.Range(0, 3).Select(_ => SendAsync(_admin, HttpMethod.Post, Url(_tenant), request, key)));
        string[] bodies = await Task.WhenAll(responses.Select(r => r.Content.ReadAsStringAsync()));
        Assert.All(responses, r => Assert.Equal(HttpStatusCode.Created, r.StatusCode));
        Assert.Single(bodies.Distinct());
        Assert.Equal(1, await CountAsync($"payments where tenant_id = '{_tenant}'"));
        Assert.Equal(1, await CountAsync($"payment_allocations where charge_id = '{uniform}'"));

        using HttpResponseMessage other = await SendAsync(_admin, HttpMethod.Post, Url(_tenant), Payment(50000, (uniform, 50000)), key);
        await AssertProblemAsync(other, HttpStatusCode.Conflict, "IDEMPOTENCY_KEY_REUSED");
        using HttpResponseMessage without = await SendAsync(_admin, HttpMethod.Post, Url(_tenant), request, key: null);
        await AssertFieldAsync(without, "idempotencyKey");
        Assert.Equal(1, await CountAsync($"payments where tenant_id = '{_tenant}'"));
        foreach (HttpResponseMessage response in responses)
        {
            response.Dispose();
        }
    }

    // [Int] Criterion 6: two payments at once on the same balance: one passes and the other is 409, never 500.
    [Fact]
    public async Task Payments_at_once_never_overpay()
    {
        Guid monthly = await InsertChargeAsync(_player, 80000, "Mensualidad");

        HttpResponseMessage[] responses = await Task.WhenAll(Enumerable.Range(0, 2)
            .Select(_ => SendAsync(_staff, HttpMethod.Post, Url(_tenant), Payment(50000, (monthly, 50000)))));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Created);
        await AssertProblemAsync(Assert.Single(responses, r => r.StatusCode != HttpStatusCode.Created), HttpStatusCode.Conflict, "ALLOCATION_EXCEEDS_BALANCE");
        Assert.Equal(1, await CountAsync($"payment_allocations where charge_id = '{monthly}'"));
        Assert.Equal(1, await CountAsync($"charges where id = '{monthly}' and status = 'PARTIAL'"));
        foreach (HttpResponseMessage response in responses)
        {
            response.Dispose();
        }
    }

    // [Int] Criterion 7: receipt numbers per academy, from 1, without gaps or repeats when registered at once.
    [Fact]
    public async Task Receipt_numbers_are_consecutive_per_academy()
    {
        Guid[] charges = await Task.WhenAll(Enumerable.Range(0, 10).Select(i => InsertChargeAsync(_player, 1000, $"Cobro {i}")));
        Guid tenantB = await CreateTenantAsync();
        Guid adminB = await CreateMemberAsync(tenantB, "ADMIN");
        (Guid playerB, Guid guardianB) = await CreatePlayerAsync(adminB, tenantB, "Ana", "3000001", "4000001");
        Guid chargeB = await InsertChargeAsync(playerB, 1000, "Cobro", tenant: tenantB, guardian: guardianB, concept: await CreateConceptAsync(adminB, tenantB));

        HttpResponseMessage[] responses = await Task.WhenAll(charges.Select(c => SendAsync(_staff, HttpMethod.Post, Url(_tenant), Payment(1000, (c, 1000)))));
        foreach (HttpResponseMessage response in responses)
        {
            Assert.True(response.StatusCode == HttpStatusCode.Created, await response.Content.ReadAsStringAsync() + string.Join('\n', _factory.ServerErrors));
            response.Dispose();
        }

        Assert.Equal(string.Join(',', Enumerable.Range(1, 10)),
            await _db.ScalarAsync<string>($"select string_agg(receipt_number::text, ',' order by receipt_number) from public.payments where tenant_id = '{_tenant}'"));
        using HttpResponseMessage inB = await SendAsync(adminB, HttpMethod.Post, Url(tenantB), Payment(1000, guardianB, (chargeB, 1000)));
        string text = await inB.Content.ReadAsStringAsync();
        Assert.True(inB.StatusCode == HttpStatusCode.Created, text);
        Assert.Equal("RC-000001", JsonSerializer.Deserialize<JsonElement>(text).GetProperty("receiptCode").GetString());
    }

    // [Int] Criterion 8: what the receipt shows does not change with later payments nor with the profile of who registered it.
    [Fact]
    public async Task The_payment_keeps_what_the_receipt_shows()
    {
        Guid uniform = await InsertChargeAsync(_player, 120000, "Uniforme");
        JsonElement first = await PaidAsync(_staff, Payment(40000, (uniform, 40000)));

        JsonElement second = await PaidAsync(_staff, Payment(30000, (uniform, 30000)));
        await _db.ExecuteAsync($"update public.profiles set full_name = 'Otro Nombre' where id = '{_staff}'");

        Assert.Equal(first.GetRawText(), (await ReadAsync(_admin, first.GetProperty("id").GetGuid())).GetRawText());
        Assert.Equal((80000m, 80000m), (first.GetProperty("pendingAfter").GetDecimal(), first.GetProperty("allocations")[0].GetProperty("balanceAfter").GetDecimal()));
        Assert.Equal(("RC-000002", 50000m), (second.GetProperty("receiptCode").GetString(), second.GetProperty("pendingAfter").GetDecimal()));
    }

    // [Int] Criterion 9: STAFF registers and updates charges in the database but never voids them; VIEWER gets 403 and sees nothing;
    // nobody rewrites or deletes a payment or an allocation.
    [Fact]
    public async Task Staff_registers_and_viewers_do_not()
    {
        Guid viewer = await CreateMemberAsync(_tenant, "VIEWER");
        Guid uniform = await InsertChargeAsync(_player, 120000, "Uniforme");
        Guid id = (await PaidAsync(_staff, Payment(40000, (uniform, 40000)))).GetProperty("id").GetGuid();

        foreach ((HttpMethod method, string url, JsonObject? body) in ((HttpMethod, string, JsonObject?)[])
            [(HttpMethod.Post, Url(_tenant), Payment(1000, (uniform, 1000))), (HttpMethod.Get, $"{Url(_tenant)}/{id}", null)])
        {
            using HttpResponseMessage response = await SendAsync(viewer, method, url, body);
            await AssertProblemAsync(response, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        }

        foreach (string table in (string[])["payments", "payment_allocations", "receipt_counters"])
        {
            Assert.Equal(0, await SqlAsync(viewer, _tenant, $"select count(*) from public.{table}"));
            Assert.Equal(1, await SqlAsync(_staff, _tenant, $"select count(*) from public.{table}"));
        }

        Assert.Equal(1, await SqlAsync(_staff, _tenant, $"with u as (update public.charges set status = 'PAID' where id = '{uniform}' returning 1) select count(*) from u"));
        Assert.Equal("AP006", await SqlStateAsync(_staff, $"update public.charges set status = 'VOID', void_reason = 'x' where id = '{uniform}'"));
        Assert.Equal("AP007", await SqlStateAsync(_admin, $"update public.payments set amount = 1 where id = '{id}'"));
        Assert.Equal(0, await SqlAsync(_staff, _tenant, $"with u as (update public.payments set status = 'REVERSED' where id = '{id}' returning 1) select count(*) from u"));
        foreach (string sql in (string[])[$"update public.payment_allocations set amount = 1 where payment_id = '{id}'",
            $"delete from public.payment_allocations where payment_id = '{id}'", $"delete from public.payments where id = '{id}'"])
        {
            Assert.Equal("42501", await SqlStateAsync(_admin, sql));
        }

        Assert.Equal(1, await CountAsync($"payments where id = '{id}' and amount = 40000 and status = 'CONFIRMED'"));
    }

    // [Int] Criterion 10: a guardian who paid is not deleted, even without players.
    [Fact]
    public async Task A_guardian_who_paid_is_not_deleted()
    {
        Guid monthly = await InsertChargeAsync(_sibling, 100000, "Mensualidad");
        Guid father = await LinkAsync(_sibling, "2000009");
        await PaidAsync(_admin, Payment(100000, father, (monthly, 100000)));
        await _db.ExecuteAsync($"delete from public.guardian_links where guardian_id = '{father}'");

        using HttpResponseMessage response = await SendAsync(_admin, HttpMethod.Delete, $"/api/v1/tenants/{_tenant}/guardians/{father}");

        await AssertProblemAsync(response, HttpStatusCode.Conflict, "GUARDIAN_IN_USE");
        Assert.Equal(1, await CountAsync($"guardians where person_id = '{father}' and deleted_at is null"));
    }

    // [Int] Criterion 11: A cannot pay B's charges, use B's guardians nor read B's payments; B does not change.
    [Fact]
    public async Task Another_academy_is_isolated()
    {
        Guid uniform = await InsertChargeAsync(_player, 120000, "Uniforme");
        Guid tenantB = await CreateTenantAsync();
        Guid adminB = await CreateMemberAsync(tenantB, "ADMIN");
        (Guid playerB, Guid guardianB) = await CreatePlayerAsync(adminB, tenantB, "Ana", "3000001", "4000001");
        Guid chargeB = await InsertChargeAsync(playerB, 1000, "Cobro", tenant: tenantB, guardian: guardianB, concept: await CreateConceptAsync(adminB, tenantB));
        Guid paymentB = (await PaidAsync(adminB, Payment(1000, guardianB, (chargeB, 1000)), tenantB)).GetProperty("id").GetGuid();

        foreach ((Guid user, string url, JsonObject? body) in ((Guid, string, JsonObject?)[])
            [(_admin, Url(_tenant), Payment(1000, (chargeB, 1000))), (_admin, Url(_tenant), Payment(1000, guardianB, (uniform, 1000))),
             (_admin, $"{Url(_tenant)}/{paymentB}", null), (_admin, Url(tenantB), Payment(1000, guardianB, (chargeB, 1000)))])
        {
            using HttpResponseMessage response = await SendAsync(user, body is null ? HttpMethod.Get : HttpMethod.Post, url, body);
            await AssertProblemAsync(response, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        }

        Assert.Equal(0, await SqlAsync(_admin, _tenant, $"select count(*) from public.payments where id = '{paymentB}'"));
        Assert.Equal(1, await CountAsync($"payments where tenant_id = '{tenantB}'"));
        Assert.Equal(0, await CountAsync($"payments where tenant_id = '{_tenant}'"));
        Assert.Equal(1, await CountAsync($"charges where id = '{chargeB}' and status = 'PAID'"));
    }

    // [Int] HU-05.04, criteria 1 and 2: the charges get their balance and status back, and the payment keeps its receipt number, which is not reused.
    [Fact]
    public async Task Reversing_a_payment_restores_its_charges()
    {
        Guid owner = await CreateMemberAsync(_tenant, "OWNER", "Ana Gómez");
        Guid uniform = await InsertChargeAsync(_player, 120000, "Uniforme");
        Guid monthly = await InsertChargeAsync(_sibling, 100000, "Mensualidad");
        await PaidAsync(_staff, Payment(30000, (uniform, 30000)));
        Guid mistaken = (await PaidAsync(_staff, Payment(160000, (uniform, 60000), (monthly, 100000)))).GetProperty("id").GetGuid();

        using HttpResponseMessage response = await ReverseAsync(owner, mistaken, " Se registró dos veces. ");

        string text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.OK, text);
        JsonElement body = JsonSerializer.Deserialize<JsonElement>(text);
        JsonElement reversal = body.GetProperty("reversal");
        Assert.Equal(("REVERSED", "RC-000002", "Ana Gómez", "Se registró dos veces."), (body.GetProperty("status").GetString(), body.GetProperty("receiptCode").GetString(),
            reversal.GetProperty("reversedByName").GetString(), reversal.GetProperty("reason").GetString()));
        Assert.InRange(reversal.GetProperty("reversedAt").GetDateTimeOffset(), body.GetProperty("registeredAt").GetDateTimeOffset(), DateTimeOffset.UtcNow.AddMinutes(1));
        Assert.Equal(text, (await ReadAsync(_staff, mistaken)).GetRawText());
        Assert.Equal("PARTIAL|90000", await StatusAndBalanceAsync(uniform));
        Assert.Equal("PENDING|100000", await StatusAndBalanceAsync(monthly));

        JsonElement next = await PaidAsync(_staff, Payment(100000, (monthly, 100000)));
        Assert.Equal(("RC-000003", JsonValueKind.Null), (next.GetProperty("receiptCode").GetString(), next.GetProperty("reversal").ValueKind));
    }

    // [Int] HU-05.04, criteria 1 and 2: once its only payment is reversed, the charges of the enrollment can be removed, and the payment keeps its receipt.
    [Fact]
    public async Task Charges_of_a_reversed_payment_can_be_removed()
    {
        Guid enrollment = await _db.ScalarAsync<Guid>($"select id from public.enrollments where player_id = '{_player}'");
        string charges = $"/api/v1/tenants/{_tenant}/enrollments/{enrollment}/charges";
        using HttpResponseMessage assigned = await SendAsync(_admin, HttpMethod.Post, charges, new JsonObject
        {
            ["items"] = new JsonArray(new JsonObject { ["conceptId"] = _concept }),
            ["billingDay"] = 5,
            ["startDate"] = Date(_today),
        });
        Assert.True(assigned.StatusCode == HttpStatusCode.OK, await assigned.Content.ReadAsStringAsync());
        Guid charge = await _db.ScalarAsync<Guid>($"select id from public.charges where enrollment_id = '{enrollment}'");
        Guid payment = (await PaidAsync(_staff, Payment(120000, (charge, 120000)))).GetProperty("id").GetGuid();
        using HttpResponseMessage paid = await SendAsync(_admin, HttpMethod.Post, $"{charges}/void", new JsonObject { ["reason"] = "Error" });
        await AssertProblemAsync(paid, HttpStatusCode.Conflict, "CHARGE_HAS_PAYMENTS");

        using HttpResponseMessage reversed = await ReverseAsync(_admin, payment, "Error");
        string receipt = await reversed.Content.ReadAsStringAsync();
        Assert.True(reversed.StatusCode == HttpStatusCode.OK, receipt);
        using HttpResponseMessage removed = await SendAsync(_admin, HttpMethod.Post, $"{charges}/void", new JsonObject { ["reason"] = "Error" });

        Assert.True(removed.StatusCode == HttpStatusCode.OK, await removed.Content.ReadAsStringAsync());
        Assert.Equal(1, await CountAsync($"charges where id = '{charge}' and status = 'VOID'"));
        JsonElement saved = await ReadAsync(_staff, payment);
        Assert.Equal(("RC-000001", "REVERSED"), (saved.GetProperty("receiptCode").GetString(), saved.GetProperty("status").GetString()));
        Assert.Equal(receipt, saved.GetRawText());
    }

    // [Int] HU-05.04, criterion 3: reversed twice, also at once, only the first passes; without a valid reason nothing changes.
    [Fact]
    public async Task A_payment_is_reversed_once_and_with_a_reason()
    {
        Guid uniform = await InsertChargeAsync(_player, 120000, "Uniforme");
        Guid payment = (await PaidAsync(_staff, Payment(40000, (uniform, 40000)))).GetProperty("id").GetGuid();
        foreach (string reason in (string[])["", "   ", new string('x', 501)])
        {
            using HttpResponseMessage invalid = await ReverseAsync(_admin, payment, reason);
            await AssertFieldAsync(invalid, "reason");
        }

        Assert.Equal("PARTIAL|80000", await StatusAndBalanceAsync(uniform));

        HttpResponseMessage[] responses = await Task.WhenAll(ReverseAsync(_admin, payment, "Primera"), ReverseAsync(_admin, payment, "Segunda"));
        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.OK);
        await AssertProblemAsync(Assert.Single(responses, r => r.StatusCode != HttpStatusCode.OK), HttpStatusCode.Conflict, "PAYMENT_ALREADY_REVERSED");
        string saved = (await ReadAsync(_admin, payment)).GetRawText();

        using HttpResponseMessage later = await ReverseAsync(_admin, payment, "Tercera");
        await AssertProblemAsync(later, HttpStatusCode.Conflict, "PAYMENT_ALREADY_REVERSED");
        Assert.Equal(saved, (await ReadAsync(_admin, payment)).GetRawText());
        Assert.Equal("PENDING|120000", await StatusAndBalanceAsync(uniform));
        foreach (HttpResponseMessage response in responses)
        {
            response.Dispose();
        }
    }

    // [Int] HU-05.04, criterion 4: a reversal and a payment at once on the same charge leave the right balance, never 500.
    [Fact]
    public async Task A_reversal_and_a_payment_at_once_keep_the_balance()
    {
        Guid monthly = await InsertChargeAsync(_player, 100000, "Mensualidad");
        Guid mistaken = (await PaidAsync(_staff, Payment(60000, (monthly, 60000)))).GetProperty("id").GetGuid();

        HttpResponseMessage[] responses = await Task.WhenAll(
            ReverseAsync(_admin, mistaken, "Monto equivocado"),
            SendAsync(_staff, HttpMethod.Post, Url(_tenant), Payment(40000, (monthly, 40000))));

        Assert.Equal([HttpStatusCode.OK, HttpStatusCode.Created], responses.Select(r => r.StatusCode));
        Assert.Equal("PARTIAL|60000", await StatusAndBalanceAsync(monthly));
        foreach (HttpResponseMessage response in responses)
        {
            response.Dispose();
        }
    }

    // [Int] HU-02.11 criterion 15: a reversed payment still blocks deleting the player who paid it and the player it was applied to.
    [Fact]
    public async Task A_player_with_a_reversed_payment_is_not_deleted()
    {
        Guid adult = await CreateAdultPlayerAsync();
        foreach ((Guid player, Guid payer) in ((Guid, Guid)[])[(adult, adult), (_player, _guardian)])
        {
            Guid charge = await InsertChargeAsync(player, 50000, "Uniforme", guardian: payer);
            Guid payment = (await PaidAsync(_staff, Payment(50000, payer, (charge, 50000)))).GetProperty("id").GetGuid();
            using HttpResponseMessage reversed = await ReverseAsync(_admin, payment, "Error");
            Assert.Equal(HttpStatusCode.OK, reversed.StatusCode);
            await _db.ExecuteAsync($"update public.charges set status = 'VOID', void_reason = 'Error' where id = '{charge}'");

            using HttpResponseMessage response = await SendAsync(_admin, HttpMethod.Delete, $"/api/v1/tenants/{_tenant}/players/{player}");

            await AssertProblemAsync(response, HttpStatusCode.Conflict, "PLAYER_IN_USE");
            Assert.Equal(1, await CountAsync($"people p join public.players j on j.person_id = p.id where p.id = '{player}' and p.deleted_at is null and j.deleted_at is null"));
            Assert.Equal(1, await CountAsync($"guardian_links where player_id = '{player}' and guardian_id = '{payer}'"));
            Assert.Equal(1, await CountAsync($"enrollments where player_id = '{player}' and status = 'ACTIVE'"));
        }
    }

    // [Int] HU-05.04, criterion 5: STAFF and VIEWER never reverse, nor does another academy; the database demands who, when and why,
    // and never confirms a reversed payment again.
    [Fact]
    public async Task Only_owners_and_admins_of_the_academy_reverse()
    {
        Guid viewer = await CreateMemberAsync(_tenant, "VIEWER");
        Guid adminB = await CreateMemberAsync(await CreateTenantAsync(), "ADMIN");
        Guid tenantB = await _db.ScalarAsync<Guid>($"select tenant_id from public.tenant_members where user_id = '{adminB}'");
        Guid uniform = await InsertChargeAsync(_player, 120000, "Uniforme");
        Guid payment = (await PaidAsync(_staff, Payment(40000, (uniform, 40000)))).GetProperty("id").GetGuid();

        foreach (Guid user in (Guid[])[_staff, viewer])
        {
            using HttpResponseMessage forbidden = await ReverseAsync(user, payment, "Error");
            await AssertProblemAsync(forbidden, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        }

        foreach (Guid tenant in (Guid[])[tenantB, _tenant])
        {
            using HttpResponseMessage foreign = await ReverseAsync(adminB, payment, "Error", tenant);
            await AssertProblemAsync(foreign, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        }

        string reversal = $"update public.payments set status = 'REVERSED', reversed_at = now(), reversed_by_member_id = registered_by_member_id, reversal_reason = 'Error' where id = '{payment}'";
        Assert.Equal(0, await SqlAsync(_staff, _tenant, $"with u as ({reversal} returning 1) select count(*) from u"));
        Assert.Equal("AP007", await SqlStateAsync(_admin, $"update public.payments set reversal_reason = 'Error' where id = '{payment}'"));
        foreach (string missing in (string[])["reversed_at = now(), reversed_by_member_id = registered_by_member_id", "reversed_at = now(), reversal_reason = 'Error'",
            "reversed_by_member_id = registered_by_member_id, reversal_reason = 'Error'"])
        {
            Assert.Equal("AP007", await SqlStateAsync(_admin, $"update public.payments set status = 'REVERSED', {missing} where id = '{payment}'"));
        }

        Assert.Equal("PARTIAL|80000", await StatusAndBalanceAsync(uniform));
        Assert.Equal(1, await SqlAsync(_admin, _tenant, $"with u as ({reversal} returning 1) select count(*) from u"));
        Assert.Equal("AP007", await SqlStateAsync(_admin, $"update public.payments set status = 'CONFIRMED' where id = '{payment}'"));
        Assert.Equal("AP007", await SqlStateAsync(_admin, $"update public.payments set reversal_reason = 'Otro' where id = '{payment}'"));
    }

    private static string Url(Guid tenant) => $"/api/v1/tenants/{tenant}/payments";

    private static string Date(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private JsonObject Payment(decimal amount, params (Guid Charge, decimal Amount)[] allocations) => Payment(amount, _guardian, allocations);

    private JsonObject Payment(decimal amount, Guid payer, params (Guid Charge, decimal Amount)[] allocations) => new()
    {
        ["payerGuardianId"] = payer,
        ["amount"] = amount,
        ["method"] = "NEQUI",
        ["reference"] = "M98765432",
        ["paidOn"] = Date(_today),
        ["notes"] = null,
        ["allocations"] = new JsonArray([.. allocations.Select(a => (JsonNode)new JsonObject { ["chargeId"] = a.Charge, ["amount"] = a.Amount })]),
    };

    private static string[] Allocations(JsonElement payment) => [.. payment.GetProperty("allocations").EnumerateArray().Select(a =>
        $"{a.GetProperty("description").GetString()}|{a.GetProperty("playerName").GetString()}|{a.GetProperty("amount").GetDecimal():0}|{a.GetProperty("balanceAfter").GetDecimal():0}")];

    private async Task<Guid> InsertChargeAsync(Guid player, decimal amount, string description, string status = "PENDING", Guid? tenant = null, Guid? guardian = null, Guid? concept = null)
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"""
            insert into public.charges (id, tenant_id, player_id, concept_id, responsible_guardian_id, description, amount, due_date, status, void_reason)
            values ('{id}', '{tenant ?? _tenant}', '{player}', '{concept ?? _concept}', '{guardian ?? _guardian}', '{description}', {amount.ToString(CultureInfo.InvariantCulture)},
              current_date, '{status}', {(status == "VOID" ? "'Error'" : "null")})
            """);
        return id;
    }

    private async Task<HttpResponseMessage> SendAsync(Guid user, HttpMethod method, string url, JsonObject? body = null, string? key = "new")
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        using var request = new HttpRequestMessage(method, url) { Content = body is null ? null : JsonContent.Create(body) };
        if (method == HttpMethod.Post && key is not null)
        {
            request.Headers.Add("Idempotency-Key", key == "new" ? Guid.NewGuid().ToString() : key);
        }

        return await client.SendAsync(request);
    }

    private Task<HttpResponseMessage> ReverseAsync(Guid user, Guid payment, string reason, Guid? tenant = null) =>
        SendAsync(user, HttpMethod.Post, $"{Url(tenant ?? _tenant)}/{payment}/reverse", new JsonObject { ["reason"] = reason });

    private Task<string?> StatusAndBalanceAsync(Guid charge) => _db.ScalarAsync<string>(
        $"select status || '|' || trunc(balance) from public.v_charge_balances where id = '{charge}'");

    private async Task<JsonElement> PaidAsync(Guid user, JsonObject request, Guid? tenant = null)
    {
        using HttpResponseMessage response = await SendAsync(user, HttpMethod.Post, Url(tenant ?? _tenant), request);
        string text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.Created, text);
        return JsonSerializer.Deserialize<JsonElement>(text);
    }

    private async Task<JsonElement> ReadAsync(Guid user, Guid payment)
    {
        using HttpResponseMessage response = await SendAsync(user, HttpMethod.Get, $"{Url(_tenant)}/{payment}");
        string text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.OK, text);
        return JsonSerializer.Deserialize<JsonElement>(text);
    }

    private async Task<Guid> CreateConceptAsync(Guid user, Guid tenant)
    {
        using HttpResponseMessage response = await SendAsync(user, HttpMethod.Post, $"/api/v1/tenants/{tenant}/billing-concepts",
            new JsonObject { ["name"] = "Uniforme", ["category"] = "OTHER", ["billingPeriod"] = "ONCE", ["defaultPrice"] = 120000 });
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }

    private async Task<(Guid Player, Guid Guardian)> CreatePlayerAsync(Guid user, Guid tenant, string firstName, string document, string guardianDocument)
    {
        using HttpResponseMessage response = await SendAsync(user, HttpMethod.Post, $"/api/v1/tenants/{tenant}/players", new JsonObject
        {
            ["player"] = new JsonObject { ["firstName"] = firstName, ["lastName"] = "Pérez", ["documentType"] = "TI", ["documentNumber"] = document, ["birthDate"] = "2016-05-14" },
            ["guardian"] = new JsonObject { ["firstName"] = "María", ["lastName"] = "Gómez", ["documentType"] = "CC", ["documentNumber"] = guardianDocument, ["phone"] = "+573101234567" },
            ["relationship"] = "MOTHER",
        });
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return (body.GetProperty("playerId").GetGuid(), body.GetProperty("guardianId").GetGuid());
    }

    private async Task<Guid> CreateAdultPlayerAsync()
    {
        using HttpResponseMessage response = await SendAsync(_admin, HttpMethod.Post, $"/api/v1/tenants/{_tenant}/players", new JsonObject
        {
            ["player"] = new JsonObject { ["firstName"] = "Pedro", ["lastName"] = "Ruiz", ["documentType"] = "CC", ["documentNumber"] = "1000009", ["birthDate"] = "1990-05-14", ["phone"] = "+573108888888" },
            ["relationship"] = "SELF",
        });
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("playerId").GetGuid();
    }

    private async Task<Guid> LinkAsync(Guid player, string document)
    {
        using HttpResponseMessage response = await SendAsync(_admin, HttpMethod.Post, $"/api/v1/tenants/{_tenant}/players/{player}/guardians", new JsonObject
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
        Assert.Contains(field, JsonSerializer.Deserialize<JsonElement>(text).GetProperty("errors").EnumerateObject().Select(p => p.Name));
    }

    private async Task<Guid> CreateTenantAsync()
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"insert into public.tenants (id, name, slug, business_type, status) values ('{id}', 'Club', 't-{id:N}', 'ACADEMY', 'ACTIVE')");
        return id;
    }

    private async Task<Guid> CreateMemberAsync(Guid tenant, string role, string? fullName = null)
    {
        var user = Guid.CreateVersion7();
        await _db.ExecuteAsync($"""
            insert into auth.users (id, email) values ('{user}', '{user:N}@payments.test');
            insert into public.tenant_members (id, tenant_id, user_id, role, status) values ('{Guid.CreateVersion7()}', '{tenant}', '{user}', '{role}', 'ACTIVE');
            {(fullName is null ? "" : $"insert into public.profiles (id, full_name) values ('{user}', '{fullName}');")}
            """);
        return user;
    }

    private async Task<string> SqlStateAsync(Guid user, string sql) =>
        (await Assert.ThrowsAsync<PostgresException>(() => SqlAsync(user, _tenant, sql))).SqlState;

    private Task<long> SqlAsync(Guid user, Guid tenant, string sql) =>
        _db.ScalarAsync<long>($"set request.jwt.claims = '{{\"sub\":\"{user}\"}}'; set request.jwt.claim.sub = '{user}'; set app.tenant_id = '{tenant}'; {sql}", _db.AppApiConnectionString);

    private Task<long> CountAsync(string from) => _db.ScalarAsync<long>($"select count(*) from public.{from}");
}
