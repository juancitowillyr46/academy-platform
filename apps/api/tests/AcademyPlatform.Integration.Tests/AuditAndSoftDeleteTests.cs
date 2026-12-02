using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using AcademyPlatform.Api.Configuration;
using AcademyPlatform.Integration.Tests.Tenancy;
using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;

namespace AcademyPlatform.Integration.Tests;

/// <summary>HU-00.10: auditoría y borrado lógico, siempre conectado como <c>app_api</c> (la API real con la RLS real).</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class AuditAndSoftDeleteTests : IAsyncLifetime, IDisposable
{
    private static readonly Guid Pumas = Guid.Parse("20000000-0000-0000-0000-000000000001");
    private static readonly Guid Tigres = Guid.Parse("20000000-0000-0000-0000-000000000002");
    private static readonly Guid Ana = Guid.Parse("10000000-0000-0000-0000-000000000001");     // OWNER de Pumas
    private static readonly Guid Carlos = Guid.Parse("10000000-0000-0000-0000-000000000003");  // STAFF de Pumas
    private static readonly Guid Gloria = Guid.Parse("10000000-0000-0000-0000-000000000005");  // ADMIN de Pumas, OWNER de Tigres

    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;

    public AuditAndSoftDeleteTests(DatabaseFixture db)
    {
        _db = db;
        _factory = new TenantApiFactory(db.AppApiConnectionString);
    }

    public Task InitializeAsync() => _db.ExecuteAsync("""
        drop table if exists public.test_items;
        create table public.test_items (
          id uuid primary key, tenant_id uuid not null references public.tenants (id), name text not null, secret text,
          created_at timestamptz not null default now(), created_by uuid, updated_at timestamptz not null default now(), updated_by uuid,
          deleted_at timestamptz, deleted_by uuid);
        create unique index ux_test_items_name on public.test_items (tenant_id, name) where deleted_at is null;
        alter table public.test_items enable row level security;
        create policy test_items_all on public.test_items for all to app_api using (true) with check (true);
        delete from public.audit_logs where entity = 'test_items';
        """);

    public Task DisposeAsync() => _db.ExecuteAsync("drop table if exists public.test_items; delete from public.audit_logs where entity = 'test_items';");

    public void Dispose() => _factory.Dispose();

    private HttpClient ClientFor(Guid userId)
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(userId));
        return client;
    }

    private static Uri Url(Guid tenantId, string path = "") => new($"/api/v1/tenants/{tenantId}/{path}", UriKind.Relative);

    private static async Task<ItemResponse> CreateAsync(HttpClient client, Guid tenant, string name)
    {
        using HttpResponseMessage response = await client.PostAsJsonAsync(Url(tenant, "test-items"), new CreateWidgetRequest(name));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<ItemResponse>())!;
    }

    private async Task<DateTimeOffset> RowTimeAsync(Guid id, string column) =>
        new(DateTime.SpecifyKind(await _db.ScalarAsync<DateTime>($"select {column} from public.test_items where id = '{id}'"), DateTimeKind.Utc));

    private static async Task<List<AuditEntry>> ItemLogsAsync(HttpClient client, Guid tenant) =>
        [.. (await client.GetFromJsonAsync<List<AuditEntry>>(Url(tenant, "audit-logs")))!.Where(l => l.Entity == "test_items")];

    // [Int] Criterio 1: created_*/updated_* los llena el interceptor, sin que la funcionalidad los asigne.
    [Fact]
    public async Task Create_and_update_fill_audit_columns_from_the_current_user()
    {
        using HttpClient ana = ClientFor(Ana);
        DateTimeOffset before = DateTimeOffset.UtcNow.AddSeconds(-5);
        ItemResponse item = await CreateAsync(ana, Pumas, "Balón");
        await Task.Delay(50);
        using HttpResponseMessage update = await ana.PutAsJsonAsync(Url(Pumas, $"test-items/{item.Id}"), new CreateWidgetRequest("Balón nº5"));
        Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);

        Assert.Equal(Ana, await _db.ScalarAsync<Guid>($"select created_by from public.test_items where id = '{item.Id}'"));
        Assert.Equal(Ana, await _db.ScalarAsync<Guid>($"select updated_by from public.test_items where id = '{item.Id}'"));
        DateTimeOffset created = await RowTimeAsync(item.Id, "created_at");
        DateTimeOffset updated = await RowTimeAsync(item.Id, "updated_at");
        Assert.True(created > before && created < DateTimeOffset.UtcNow.AddSeconds(5));
        Assert.True(updated > created);
    }

    // [Int] Criterio 2: audit_logs registra alta, cambio y borrado con tabla, id y antes/después.
    [Fact]
    public async Task Audit_logs_record_create_update_and_delete_with_before_and_after()
    {
        using HttpClient ana = ClientFor(Ana);
        ItemResponse item = await CreateAsync(ana, Pumas, "Cono");
        (await ana.PutAsJsonAsync(Url(Pumas, $"test-items/{item.Id}"), new CreateWidgetRequest("Cono grande"))).Dispose();
        (await ana.DeleteAsync(Url(Pumas, $"test-items/{item.Id}"))).Dispose();

        List<AuditEntry> logs = await ItemLogsAsync(ana, Pumas);

        Assert.Equal(["Create", "Update", "Delete"], logs.Select(l => l.Action));
        Assert.All(logs, l =>
        {
            Assert.Equal("test_items", l.Entity);
            Assert.Equal(item.Id, l.EntityId);
            Assert.Equal("User", l.ActorType);
            Assert.Equal(Ana, l.UserId);
        });
        using var create = JsonDocument.Parse(logs[0].Changes!);
        Assert.Equal("Cono", create.RootElement.GetProperty("after").GetProperty("name").GetString());
        using var update = JsonDocument.Parse(logs[1].Changes!);
        Assert.Equal("Cono", update.RootElement.GetProperty("before").GetProperty("name").GetString());
        Assert.Equal("Cono grande", update.RootElement.GetProperty("after").GetProperty("name").GetString());
        using var delete = JsonDocument.Parse(logs[2].Changes!);
        Assert.Equal("Cono grande", delete.RootElement.GetProperty("before").GetProperty("name").GetString());
    }

    // [Int] Criterio 2: cuando actúa el worker (sin usuario) el actor es SYSTEM y created_by queda vacío.
    // La membresía que exige la RLS se simula con la sesión de Ana; la vía real del worker queda en el pendiente "Worker y RLS" (HU-04.05).
    [Fact]
    public async Task Worker_without_user_is_recorded_as_SYSTEM()
    {
        var tenant = new TenantContext();
        typeof(TenantContext).GetMethod("Set", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .Invoke(tenant, [Pumas, Guid.NewGuid(), "OWNER"]);
        var modelOptions = new ModelConfigurationOptions();
        modelOptions.Assemblies.Add(typeof(TestItem).Assembly);
        var builder = new DbContextOptionsBuilder<AppDbContext>().EnableServiceProviderCaching(false); // el modelo con TestItem no debe compartir caché con el del fixture
        builder.UseAppDatabase(_db.AppApiConnectionString).AddInterceptors(
            new TenantSaveChangesInterceptor(tenant),
            new AuditSaveChangesInterceptor(new FixedUser(null)),
            new RlsSessionInterceptor(new FixedUser(Ana), tenant));
        DbContextOptions<AppDbContext> options = builder.Options;
        await using (var db = new AppDbContext(options, Options.Create(modelOptions), tenant))
        {
            db.Add(new TestItem { Name = "Del worker" });
            await db.SaveChangesAsync();
        }

        await using var read = new AppDbContext(options, Options.Create(modelOptions), tenant);
        List<AuditLog> logs = await read.Set<AuditLog>().Where(a => a.Entity == "test_items").ToListAsync();
        AuditLog log = Assert.Single(logs);
        Assert.Equal(AuditActorType.System, log.ActorType);
        Assert.Null(log.UserId);
        Assert.Null(await _db.ScalarAsync<Guid?>("select created_by from public.test_items where name = 'Del worker'"));
    }

    // [Int] Criterio 2 (aislamiento): la academia A no lee ni escribe el historial de B; el STAFF no lee audit_logs.
    [Fact]
    public async Task Audit_logs_are_isolated_per_academy()
    {
        using HttpClient ana = ClientFor(Ana);
        using HttpClient gloria = ClientFor(Gloria);
        await CreateAsync(ana, Pumas, "Solo Pumas");
        await CreateAsync(gloria, Tigres, "Solo Tigres");

        List<AuditEntry> pumasLogs = await ItemLogsAsync(gloria, Pumas);
        List<AuditEntry> tigresLogs = await ItemLogsAsync(gloria, Tigres);
        Assert.Single(pumasLogs);
        Assert.Single(tigresLogs);
        Assert.Contains("Solo Pumas", pumasLogs[0].Changes, StringComparison.Ordinal);
        Assert.Contains("Solo Tigres", tigresLogs[0].Changes, StringComparison.Ordinal);

        using HttpClient carlos = ClientFor(Carlos);
        Assert.Empty((await carlos.GetFromJsonAsync<List<AuditEntry>>(Url(Pumas, "audit-logs")))!);

        // Escritura: con la sesión de la academia A, la base rechaza una fila de audit_logs de B.
        await using var connection = new NpgsqlConnection(_db.AppApiConnectionString);
        await connection.OpenAsync();
        await using var set = new NpgsqlCommand(
            $"select set_config('request.jwt.claims', '{{\"sub\":\"{Ana}\"}}', false), set_config('request.jwt.claim.sub', '{Ana}', false), set_config('app.tenant_id', '{Pumas}', false)", connection);
        await set.ExecuteNonQueryAsync();
        await using var insert = new NpgsqlCommand(
            $"insert into public.audit_logs (id, tenant_id, actor_type, action, entity) values ('{Guid.CreateVersion7()}', '{Tigres}', 'USER', 'CREATE', 'x')", connection);
        PostgresException error = await Assert.ThrowsAsync<PostgresException>(() => insert.ExecuteNonQueryAsync());
        Assert.Equal("42501", error.SqlState);
    }

    // [Int] Una columna con [AuditIgnore] consta por su nombre con [REDACTED], nunca con su valor.
    [Fact]
    public async Task Columns_marked_AuditIgnore_are_redacted_in_audit_logs()
    {
        using HttpClient ana = ClientFor(Ana);
        ItemResponse item = await CreateAsync(ana, Pumas, "Con secreto");
        Assert.Equal("s3cr3t-value", await _db.ScalarAsync<string>($"select secret from public.test_items where id = '{item.Id}'"));

        AuditEntry log = Assert.Single(await ItemLogsAsync(ana, Pumas));
        Assert.Contains("Con secreto", log.Changes, StringComparison.Ordinal);
        using var changes = JsonDocument.Parse(log.Changes!);
        Assert.Equal("[REDACTED]", changes.RootElement.GetProperty("after").GetProperty("secret").GetString());
        Assert.DoesNotContain("s3cr3t-value", log.Changes, StringComparison.Ordinal);
    }

    // [Int] A no puede modificar ni borrar por id un registro de B, ni por la ruta de A ni por la de B.
    [Fact]
    public async Task Member_of_A_cannot_update_or_delete_a_row_of_B_by_id()
    {
        using HttpClient ana = ClientFor(Ana);
        using HttpClient gloria = ClientFor(Gloria);
        ItemResponse theirs = await CreateAsync(gloria, Tigres, "Intocable");

        foreach (Guid route in new[] { Pumas, Tigres })
        {
            using HttpResponseMessage put = await ana.PutAsJsonAsync(Url(route, $"test-items/{theirs.Id}"), new CreateWidgetRequest("hackeado"));
            Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);
            using HttpResponseMessage delete = await ana.DeleteAsync(Url(route, $"test-items/{theirs.Id}"));
            Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        }

        Assert.Equal("Intocable", await _db.ScalarAsync<string>($"select name from public.test_items where id = '{theirs.Id}'"));
        Assert.Null(await _db.ScalarAsync<DateTime?>($"select deleted_at from public.test_items where id = '{theirs.Id}'"));
    }

    // [Int] Criterio 3: Remove() es borrado lógico; la fila queda y desaparece de listas y de la búsqueda por id.
    [Fact]
    public async Task Remove_is_a_soft_delete_hidden_from_lists_and_by_id()
    {
        using HttpClient ana = ClientFor(Ana);
        ItemResponse item = await CreateAsync(ana, Pumas, "Borrable");

        using HttpResponseMessage delete = await ana.DeleteAsync(Url(Pumas, $"test-items/{item.Id}"));
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);

        Assert.Equal(1L, await _db.ScalarAsync<long>($"select count(*) from public.test_items where id = '{item.Id}'"));
        Assert.Equal(Ana, await _db.ScalarAsync<Guid>($"select deleted_by from public.test_items where id = '{item.Id}'"));
        Assert.NotNull(await _db.ScalarAsync<DateTime?>($"select deleted_at from public.test_items where id = '{item.Id}'"));
        Assert.Empty((await ana.GetFromJsonAsync<List<ItemResponse>>(Url(Pumas, "test-items")))!);
        using HttpResponseMessage byId = await ana.GetAsync(Url(Pumas, $"test-items/{item.Id}"));
        Assert.Equal(HttpStatusCode.NotFound, byId.StatusCode);

        // El nombre queda libre gracias al índice único parcial where deleted_at is null.
        await CreateAsync(ana, Pumas, "Borrable");
    }

    // [Int] Criterio 4: apagar solo SoftDelete muestra los borrados de la academia y nunca los de otra.
    [Fact]
    public async Task Ignoring_only_SoftDelete_shows_own_deleted_rows_and_never_other_academies()
    {
        using HttpClient ana = ClientFor(Ana);
        using HttpClient gloria = ClientFor(Gloria);
        ItemResponse mine = await CreateAsync(ana, Pumas, "Mío borrado");
        ItemResponse theirs = await CreateAsync(gloria, Tigres, "Ajeno borrado");
        (await ana.DeleteAsync(Url(Pumas, $"test-items/{mine.Id}"))).Dispose();
        (await gloria.DeleteAsync(Url(Tigres, $"test-items/{theirs.Id}"))).Dispose();

        var seen = (await ana.GetFromJsonAsync<List<ItemResponse>>(Url(Pumas, "test-items/with-deleted")))!;

        ItemResponse only = Assert.Single(seen);
        Assert.Equal(mine.Id, only.Id);
        Assert.NotNull(only.DeletedAt);
    }

    // [Int] Criterio 5: app_api no puede hacer DELETE físico en tablas con borrado lógico, financieras o legales.
    [Theory]
    [InlineData("test_items")]
    [InlineData("audit_logs")]
    [InlineData("tenant_invitations")]
    [InlineData("tenant_members")]
    public async Task Physical_delete_is_rejected_for_app_api(string table)
    {
        await using var connection = new NpgsqlConnection(_db.AppApiConnectionString);
        await connection.OpenAsync();
        await using var delete = new NpgsqlCommand($"delete from public.{table}", connection);
        PostgresException error = await Assert.ThrowsAsync<PostgresException>(() => delete.ExecuteNonQueryAsync());
        Assert.Equal("42501", error.SqlState);
    }

    private AppDbContext ContextFor(Guid user, Guid tenantId)
    {
        var tenant = new TenantContext();
        typeof(TenantContext).GetMethod("Set", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.Invoke(tenant, [tenantId, Guid.NewGuid(), "OWNER"]);
        var modelOptions = new ModelConfigurationOptions();
        modelOptions.Assemblies.Add(typeof(TestItem).Assembly);
        var builder = new DbContextOptionsBuilder<AppDbContext>().EnableServiceProviderCaching(false);
        builder.UseAppDatabase(_db.AppApiConnectionString).AddInterceptors(
            new TenantSaveChangesInterceptor(tenant), new AuditSaveChangesInterceptor(new FixedUser(user)), new RlsSessionInterceptor(new FixedUser(user), tenant));
        return new AppDbContext(builder.Options, Options.Create(modelOptions), tenant);
    }

    // [Int] Remove() armado a mano con el id de B y el TenantId de A (desde la ruta de A): B intacta y sin filas nuevas en audit_logs.
    [Fact]
    public async Task Forged_remove_with_B_id_and_A_tenant_leaves_B_intact_and_writes_no_audit_row()
    {
        using HttpClient gloria = ClientFor(Gloria);
        ItemResponse theirs = await CreateAsync(gloria, Tigres, "De Tigres");
        long logsBefore = await _db.ScalarAsync<long>("select count(*) from public.audit_logs");

        await using (AppDbContext db = ContextFor(Ana, Pumas))
        {
            db.Remove(new TestItem { Id = theirs.Id, TenantId = Pumas });
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => db.SaveChangesAsync());
        }

        Assert.Null(await _db.ScalarAsync<DateTime?>($"select deleted_at from public.test_items where id = '{theirs.Id}'"));
        Assert.Equal(Tigres, await _db.ScalarAsync<Guid>($"select tenant_id from public.test_items where id = '{theirs.Id}'"));
        Assert.Equal(logsBefore, await _db.ScalarAsync<long>("select count(*) from public.audit_logs"));
    }

    // [Int] audit_logs es inmutable en la base: app_api no puede UPDATE ni DELETE (permisos finales: migraciones + app_api.sql).
    [Theory]
    [InlineData("update public.audit_logs set entity = 'x'")]
    [InlineData("delete from public.audit_logs")]
    public async Task App_api_cannot_update_or_delete_audit_logs(string sql)
    {
        await using var connection = new NpgsqlConnection(_db.AppApiConnectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        PostgresException error = await Assert.ThrowsAsync<PostgresException>(() => command.ExecuteNonQueryAsync());
        Assert.Equal("42501", error.SqlState);
    }

    // [Int] audit_logs es inmutable en EF: una fila AuditLog Modified o Deleted lanza, también en SaveChanges síncrono.
    [Theory]
    [InlineData(true, false)]
    [InlineData(true, true)]
    [InlineData(false, false)]
    [InlineData(false, true)]
    public async Task EF_rejects_modified_or_deleted_AuditLog(bool modify, bool sync)
    {
        await using AppDbContext db = ContextFor(Ana, Pumas);
        var log = new AuditLog { Id = Guid.CreateVersion7(), TenantId = Pumas, Entity = "x" };
        if (modify)
        {
            db.Attach(log).State = EntityState.Modified;
        }
        else
        {
            db.Attach(log);
            db.Remove(log);
        }

        InvalidOperationException error = sync
            ? Assert.Throws<InvalidOperationException>(() => db.SaveChanges())
            : await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync());
        Assert.Contains("audit_logs", error.Message, StringComparison.Ordinal);
    }

    private sealed class FixedUser(Guid? userId) : ICurrentUser
    {
        public Guid? UserId { get; } = userId;
    }
}
