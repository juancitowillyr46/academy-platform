using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using AcademyPlatform.Integration.Tests.Tenancy;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace AcademyPlatform.Integration.Tests.Billing;

/// <summary>HU-05.08: the cash receipt in PDF and its issuer, through the API and directly in the database as <c>app_api</c>.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed partial class ReceiptTests : IAsyncLifetime, IDisposable
{
    private const string Signature = "public.receipt_issuer()";

    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private Guid _tenant;
    private Guid _owner;
    private Guid _staff;
    private Guid _viewer;
    private Guid _concept;
    private Guid _player;
    private Guid _guardian;

    public ReceiptTests(DatabaseFixture db)
    {
        ArgumentNullException.ThrowIfNull(db);
        _db = db;
        _factory = new TenantApiFactory(db.AppApiConnectionString);
    }

    public async Task InitializeAsync()
    {
        _tenant = await CreateTenantAsync("Academia Los Pumas");
        _owner = await CreateMemberAsync(_tenant, "OWNER", "Ana Gómez");
        _staff = await CreateMemberAsync(_tenant, "STAFF", "Diego Pérez");
        _viewer = await CreateMemberAsync(_tenant, "VIEWER", "Eva Ruiz");
        _concept = (await SentAsync(_owner, HttpMethod.Post, $"{Tenant(_tenant)}/billing-concepts",
            new JsonObject { ["name"] = "Uniforme", ["category"] = "OTHER", ["billingPeriod"] = "ONCE", ["defaultPrice"] = 120000 })).GetProperty("id").GetGuid();
        JsonElement player = await SentAsync(_owner, HttpMethod.Post, $"{Tenant(_tenant)}/players", new JsonObject
        {
            ["player"] = new JsonObject { ["firstName"] = "Tomás", ["lastName"] = "Ríos", ["documentType"] = "TI", ["documentNumber"] = "1000001", ["birthDate"] = "2016-05-14" },
            ["guardian"] = new JsonObject { ["firstName"] = "Laura", ["lastName"] = "Ríos", ["documentType"] = "CC", ["documentNumber"] = "52123456", ["phone"] = "+573101234567" },
            ["relationship"] = "MOTHER",
        });
        (_player, _guardian) = (player.GetProperty("playerId").GetGuid(), player.GetProperty("guardianId").GetGuid());
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose() => _factory.Dispose();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();

    // [Int] Criteria 1 and 4: STAFF, who cannot read the legal data, gets a letter-size PDF with everything the receipt shows.
    [Fact]
    public async Task The_receipt_shows_the_payment()
    {
        await SaveLegalProfileAsync();
        await SetFooterAsync(_tenant, "Gracias por confiar en nosotros.");
        Guid uniform = await InsertChargeAsync(40000, "Uniforme completo");
        Guid monthly = await InsertChargeAsync(80000, "Mensualidad noviembre");
        await InsertChargeAsync(160000, "Torneo");
        Guid payment = await PayAsync(100000, (uniform, 40000), (monthly, 60000));
        await _db.ExecuteAsync($"update public.tenants set timezone = 'America/Bogota' where id = '{_tenant}'");
        string expectedDate = await _db.ScalarAsync<string>($"""
            select to_char(paid_on, 'DD/MM/YYYY') || ', ' || to_char(created_at at time zone 'America/Bogota', 'FMHH12:MI ') ||
              case when extract(hour from created_at at time zone 'America/Bogota') < 12 then 'a. m.' else 'p. m.' end
            from public.payments where id = '{payment}'
            """) ?? "";

        using HttpResponseMessage response = await SendAsync(_staff, HttpMethod.Get, Receipt(_tenant, payment));
        byte[] file = await response.Content.ReadAsByteArrayAsync();

        Assert.True(response.StatusCode == HttpStatusCode.OK, string.Join('\n', _factory.ServerErrors));
        Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("receipt-RC-000001.pdf", response.Content.Headers.ContentDisposition?.FileName);
        using var pdf = PdfDocument.Open(file);
        Assert.Equal((612, 792), (pdf.GetPage(1).Width, pdf.GetPage(1).Height));
        string text = TextOf(file);
        foreach (string expected in (string[])
            ["Academia Los Pumas", "Club Deportivo Los Pumas", "NIT 900.000.001-2", "Cra 10 # 20-30 · Pereira", "Tel. 310 123 4567 · facturacion@lospumas.test",
             "RECIBO DE CAJA", "N.º RC-000001", expectedDate, "Laura Ríos · CC 52123456", "CIEN MIL PESOS M/CTE", "Nequi · Ref. M98765432",
             "Tomás Ríos Uniforme completo $ 40.000 $ 0", "Tomás Ríos Mensualidad noviembre $ 60.000 $ 20.000", "Total $ 100.000", "Total que queda pendiente $ 180.000",
             "Registrado por Diego Pérez", "Gracias por confiar en nosotros.", "Este documento no es factura de venta."])
        {
            Assert.Contains(expected, text, StringComparison.Ordinal);
        }

        Assert.DoesNotContain("ANULADO", text, StringComparison.Ordinal);
    }

    // [Int] Criterion 2: the receipt of a reversed payment says so, with when, who and why, and no longer what was pending.
    [Fact]
    public async Task The_receipt_of_a_reversed_payment_is_void()
    {
        await SaveLegalProfileAsync();
        Guid payment = await PayAsync(40000, (await InsertChargeAsync(40000, "Uniforme"), 40000));
        await SentAsync(_owner, HttpMethod.Post, $"{Tenant(_tenant)}/payments/{payment}/reverse", new JsonObject { ["reason"] = "Se registró dos veces." });
        string reversedOn = await _db.ScalarAsync<string>(
            $"select to_char(p.reversed_at at time zone t.timezone, 'DD/MM/YYYY') from public.payments p join public.tenants t on t.id = p.tenant_id where p.id = '{payment}'") ?? "";

        string text = await ReceiptTextAsync(_staff, payment);

        Assert.Contains($"RECIBO ANULADO El {reversedOn} por Ana Gómez: Se registró dos veces.", text, StringComparison.Ordinal);
        Assert.Contains("N.º RC-000001", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Total que queda pendiente", text, StringComparison.Ordinal);
    }

    // [Int] Criterion 3: balances and who registered it are the saved ones; the academy and the payer are the current ones.
    [Fact]
    public async Task The_receipt_keeps_the_payment_and_shows_the_current_academy()
    {
        await SaveLegalProfileAsync();
        Guid uniform = await InsertChargeAsync(120000, "Uniforme");
        Guid payment = await PayAsync(40000, (uniform, 40000));

        await PayAsync(30000, (uniform, 30000));
        await _db.ExecuteAsync($"""
            update public.profiles set full_name = 'Otro Nombre' where id = '{_staff}';
            update public.people set last_name = 'Ríos Mora', document_number = '52999999' where id = '{_guardian}';
            """);
        await SaveLegalProfileAsync("Corporación Los Pumas");

        string text = await ReceiptTextAsync(_owner, payment);
        foreach (string expected in (string[])["Uniforme $ 40.000 $ 80.000", "Total que queda pendiente $ 80.000", "Registrado por Diego Pérez", "Corporación Los Pumas", "Laura Ríos Mora · CC 52999999"])
        {
            Assert.Contains(expected, text, StringComparison.Ordinal);
        }
    }

    // [Int] Criterion 5: without legal data the payment is registered but has no receipt; once they are complete, it has one.
    [Fact]
    public async Task Receipts_need_the_legal_data()
    {
        Guid payment = await PayAsync(40000, (await InsertChargeAsync(40000, "Uniforme"), 40000));
        foreach (string url in (string[])[Receipt(_tenant, payment), Issuer(_tenant)])
        {
            using HttpResponseMessage missing = await SendAsync(_staff, HttpMethod.Get, url);
            await AssertProblemAsync(missing, HttpStatusCode.Conflict, "LEGAL_PROFILE_REQUIRED");
        }

        await SaveLegalProfileAsync();

        Assert.Contains("Club Deportivo Los Pumas NIT 900.000.001-2", await ReceiptTextAsync(_staff, payment), StringComparison.Ordinal);
    }

    // [Int] Criteria 4 and 6: OWNER, ADMIN and STAFF get the issuer; VIEWER gets neither it nor a receipt.
    [Fact]
    public async Task Only_money_handlers_get_receipts()
    {
        await SaveLegalProfileAsync();
        await SetFooterAsync(_tenant, "Gracias.");
        Guid admin = await CreateMemberAsync(_tenant, "ADMIN", "Luis Mora");
        Guid payment = await PayAsync(40000, (await InsertChargeAsync(40000, "Uniforme"), 40000));

        foreach (Guid user in (Guid[])[_owner, admin, _staff])
        {
            Assert.Equal("""{"displayName":"Academia Los Pumas","legalName":"Club Deportivo Los Pumas","taxId":"NIT 900.000.001-2","footer":"Gracias."}""",
                (await SentAsync(user, HttpMethod.Get, Issuer(_tenant))).GetRawText());
        }

        foreach (string url in (string[])[Receipt(_tenant, payment), Issuer(_tenant)])
        {
            using HttpResponseMessage forbidden = await SendAsync(_viewer, HttpMethod.Get, url);
            await AssertProblemAsync(forbidden, HttpStatusCode.Forbidden, "INSUFFICIENT_ROLE");
        }
    }

    // [Int] Criterion 4: A gets neither B's receipts nor B's issuer, by its own route or by B's.
    [Fact]
    public async Task Another_academy_is_isolated()
    {
        await SaveLegalProfileAsync();
        Guid payment = await PayAsync(40000, (await InsertChargeAsync(40000, "Uniforme"), 40000));
        Guid tenantB = await CreateTenantAsync("Club B");
        Guid adminB = await CreateMemberAsync(tenantB, "ADMIN", "Beto Sáenz");

        foreach (string url in (string[])[Receipt(tenantB, payment), Receipt(_tenant, payment), Issuer(_tenant)])
        {
            using HttpResponseMessage foreign = await SendAsync(adminB, HttpMethod.Get, url);
            await AssertProblemAsync(foreign, HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND");
        }
    }

    // [Int] Criterion 4, in the database: receipt_issuer answers only to money handlers of the session academy, and STAFF still cannot read the table.
    [Fact]
    public async Task The_database_gives_the_issuer_only_to_money_handlers()
    {
        await SaveLegalProfileAsync();
        Guid adminB = await CreateMemberAsync(await CreateTenantAsync("Club B"), "ADMIN", "Beto Sáenz");

        Assert.Equal(1, await SqlAsync(_staff, _tenant, $"select count(*) from {Signature} where legal_name = 'Club Deportivo Los Pumas'"));
        Assert.Equal(0, await SqlAsync(_staff, _tenant, "select count(*) from public.tenant_legal_profiles"));
        Assert.Equal(0, await SqlAsync(_viewer, _tenant, $"select count(*) from {Signature}"));
        Assert.Equal(0, await SqlAsync(adminB, _tenant, $"select count(*) from {Signature}"));
        Assert.Equal(0, await _db.ScalarAsync<long>($"select count(*) from {Signature}", _db.AppApiConnectionString));
        foreach (string role in (string[])["anon", "authenticated", "service_role"])
        {
            Assert.False(await _db.ScalarAsync<bool>($"select has_function_privilege('{role}', '{Signature}', 'EXECUTE')"));
        }
    }

    private static string Tenant(Guid tenant) => $"/api/v1/tenants/{tenant}";

    private static string Receipt(Guid tenant, Guid payment) => $"{Tenant(tenant)}/payments/{payment}/receipt";

    private static string Issuer(Guid tenant) => $"{Tenant(tenant)}/receipt-issuer";

    private static string TextOf(byte[] file)
    {
        using var pdf = PdfDocument.Open(file);
        return Whitespace().Replace(string.Join(' ', pdf.GetPages().Select(page => ContentOrderTextExtractor.GetText(page))), " ");
    }

    private async Task<string> ReceiptTextAsync(Guid user, Guid payment)
    {
        using HttpResponseMessage response = await SendAsync(user, HttpMethod.Get, Receipt(_tenant, payment));
        Assert.True(response.StatusCode == HttpStatusCode.OK, string.Join('\n', _factory.ServerErrors));
        return TextOf(await response.Content.ReadAsByteArrayAsync());
    }

    private Task<JsonElement> SaveLegalProfileAsync(string legalName = "Club Deportivo Los Pumas") =>
        SentAsync(_owner, HttpMethod.Put, $"{Tenant(_tenant)}/legal-profile", new JsonObject
        {
            ["legalName"] = legalName,
            ["taxIdType"] = "NIT",
            ["taxId"] = "900000001",
            ["taxIdDv"] = "2",
            ["taxRegime"] = "NOT_VAT_RESPONSIBLE",
            ["address"] = "Cra 10 # 20-30",
            ["cityCode"] = "66001",
            ["phone"] = "+573101234567",
            ["email"] = "facturacion@lospumas.test",
        });

    private Task SetFooterAsync(Guid tenant, string footer) => _db.ExecuteAsync(
        $"insert into public.tenant_branding (tenant_id, receipt_footer) values ('{tenant}', '{footer}') on conflict (tenant_id) do update set receipt_footer = excluded.receipt_footer");

    private async Task<Guid> PayAsync(decimal amount, params (Guid Charge, decimal Amount)[] allocations)
    {
        string today = await _db.ScalarAsync<string>($"select to_char(now() at time zone timezone, 'YYYY-MM-DD') from public.tenants where id = '{_tenant}'") ?? "";
        JsonElement payment = await SentAsync(_staff, HttpMethod.Post, $"{Tenant(_tenant)}/payments", new JsonObject
        {
            ["payerGuardianId"] = _guardian,
            ["amount"] = amount,
            ["method"] = "NEQUI",
            ["reference"] = "M98765432",
            ["paidOn"] = today,
            ["allocations"] = new JsonArray([.. allocations.Select(a => (JsonNode)new JsonObject { ["chargeId"] = a.Charge, ["amount"] = a.Amount })]),
        });
        return payment.GetProperty("id").GetGuid();
    }

    private async Task<Guid> InsertChargeAsync(decimal amount, string description)
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"""
            insert into public.charges (id, tenant_id, player_id, concept_id, responsible_guardian_id, description, amount, due_date, status)
            values ('{id}', '{_tenant}', '{_player}', '{_concept}', '{_guardian}', '{description}', {amount.ToString(CultureInfo.InvariantCulture)}, current_date, 'PENDING')
            """);
        return id;
    }

    private async Task<HttpResponseMessage> SendAsync(Guid user, HttpMethod method, string url, JsonObject? body = null)
    {
        HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(user));
        using var request = new HttpRequestMessage(method, url) { Content = body is null ? null : JsonContent.Create(body) };
        request.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString());
        return await client.SendAsync(request);
    }

    private async Task<JsonElement> SentAsync(Guid user, HttpMethod method, string url, JsonObject? body = null)
    {
        using HttpResponseMessage response = await SendAsync(user, method, url, body);
        string text = await response.Content.ReadAsStringAsync();
        Assert.True(response.IsSuccessStatusCode, text);
        return JsonSerializer.Deserialize<JsonElement>(text);
    }

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        string text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == status, text);
        Assert.Equal(code, JsonSerializer.Deserialize<JsonElement>(text).GetProperty("code").GetString());
    }

    private async Task<Guid> CreateTenantAsync(string name)
    {
        var id = Guid.CreateVersion7();
        await _db.ExecuteAsync($"insert into public.tenants (id, name, slug, business_type, status) values ('{id}', '{name}', 't-{id:N}', 'ACADEMY', 'ACTIVE')");
        return id;
    }

    private async Task<Guid> CreateMemberAsync(Guid tenant, string role, string fullName)
    {
        var user = Guid.CreateVersion7();
        await _db.ExecuteAsync($"""
            insert into auth.users (id, email) values ('{user}', '{user:N}@receipts.test');
            insert into public.tenant_members (id, tenant_id, user_id, role, status) values ('{Guid.CreateVersion7()}', '{tenant}', '{user}', '{role}', 'ACTIVE');
            insert into public.profiles (id, full_name) values ('{user}', '{fullName}');
            """);
        return user;
    }

    private Task<long> SqlAsync(Guid user, Guid tenant, string sql) =>
        _db.ScalarAsync<long>($"set request.jwt.claims = '{{\"sub\":\"{user}\"}}'; set request.jwt.claim.sub = '{user}'; set app.tenant_id = '{tenant}'; {sql}", _db.AppApiConnectionString);
}
