using System.Net;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text.Json;
using AcademyPlatform.Api.Configuration;
using AcademyPlatform.Integration.Tests.Tenancy;
using AcademyPlatform.Modules.Tenancy;
using AcademyPlatform.Modules.Tenancy.Persistence;
using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;

namespace AcademyPlatform.Integration.Tests;

/// <summary>HU-00.10: the real core entities with <c>tenant_id</c> are academy entities, are audited and do not expose their sensitive columns.</summary>
[Collection(DatabaseTests.Name)]
[Trait("Category", "Integration")]
public sealed class TenantEntitiesAuditTests : IAsyncLifetime, IDisposable
{
    private static readonly Guid Pumas = Guid.Parse("20000000-0000-0000-0000-000000000001");
    private static readonly Guid Tigres = Guid.Parse("20000000-0000-0000-0000-000000000002");
    private static readonly Guid Fresh = Guid.Parse("20000000-0000-0000-0000-0000000000f1");        // test-only academy, without branding or legal profile
    private static readonly Guid Ana = Guid.Parse("10000000-0000-0000-0000-000000000001");           // OWNER of Pumas
    private static readonly Guid Felipe = Guid.Parse("10000000-0000-0000-0000-000000000004");        // no academy
    private static readonly Guid Gloria = Guid.Parse("10000000-0000-0000-0000-000000000005");        // ADMIN of Pumas, OWNER of Tigres
    private static readonly Guid Hugo = Guid.Parse("10000000-0000-0000-0000-000000000006");          // OWNER of Halcones
    private static readonly Guid TigresInvitation = Guid.Parse("60000000-0000-0000-0000-0000000000a1");
    private static readonly Guid FreshMember = Guid.Parse("30000000-0000-0000-0000-0000000000f1");

    private readonly DatabaseFixture _db;
    private readonly TenantApiFactory _factory;
    private readonly ModelConfigurationOptions _modelOptions = new();

    public TenantEntitiesAuditTests(DatabaseFixture db)
    {
        _db = db;
        _factory = new TenantApiFactory(db.AppApiConnectionString);
        _modelOptions.Assemblies.Add(typeof(TenancyModule).Assembly);
    }

    public Task InitializeAsync() => _db.ExecuteAsync($"""
        {CleanSql}
        insert into public.tenants (id, name, slug, business_type, status) values ('{Fresh}', 'Academia Nueva', 'academia-nueva', 'ACADEMY', 'ACTIVE');
        insert into public.tenant_members (id, tenant_id, user_id, role, status) values
          ('30000000-0000-0000-0000-0000000000f0', '{Fresh}', '{Ana}', 'OWNER', 'ACTIVE'),
          ('{FreshMember}', '{Fresh}', '{Gloria}', 'STAFF', 'ACTIVE');
        insert into public.tenant_invitations (id, tenant_id, email, role, token_hash, expires_at)
          values ('{TigresInvitation}', '{Tigres}', 'nuevo@tigres.test', 'STAFF', 'hash-tigres', now() + interval '3 days');
        """);

    public Task DisposeAsync() => _db.ExecuteAsync(CleanSql);

    public void Dispose() => _factory.Dispose();

    private static string CleanSql => $"""
        delete from public.audit_logs where tenant_id = '{Fresh}' or entity in ('tenant_invitations', 'tenant_branding', 'tenant_legal_profiles', 'tenant_members');
        delete from public.tenant_invitations where id = '{TigresInvitation}' or tenant_id = '{Fresh}' or email = 'nuevo@pumas.test';
        delete from public.tenant_branding where tenant_id = '{Fresh}';
        delete from public.tenant_legal_profiles where tenant_id = '{Fresh}';
        delete from public.tenant_members where tenant_id = '{Fresh}';
        delete from public.tenants where id = '{Fresh}';
        """;

    private AppDbContext ContextFor(Guid user, Guid tenantId)
    {
        var tenant = new TenantContext();
        typeof(TenantContext).GetMethod("Set", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(tenant, [tenantId, Guid.NewGuid(), "OWNER"]);
        var builder = new DbContextOptionsBuilder<AppDbContext>().EnableServiceProviderCaching(false);
        builder.UseAppDatabase(_db.AppApiConnectionString).AddInterceptors(
            new TenantSaveChangesInterceptor(tenant),
            new AuditSaveChangesInterceptor(new FixedUser(user)),
            new RlsSessionInterceptor(new FixedUser(user), tenant));
        return new AppDbContext(builder.Options, Options.Create(_modelOptions), tenant);
    }

    private static async Task<List<AuditLog>> LogsAsync(AppDbContext db, string table) =>
        await db.Set<AuditLog>().Where(a => a.Entity == table).OrderBy(a => a.Id).ToListAsync();

    // [Int] The real EF model: every entity with a TenantId property is an ITenantEntity (Tenant filter, concurrency token, interceptor).
    [Fact]
    public void Every_entity_with_a_TenantId_property_is_a_tenant_entity()
    {
        var builder = new DbContextOptionsBuilder<AppDbContext>();
        builder.UseAppDatabase("Host=localhost;Username=x;Password=x;Database=x");
        using var db = new AppDbContext(builder.Options, Options.Create(_modelOptions), new TenantContext());

        string[] offenders = [.. db.Model.GetEntityTypes()
            .Where(t => t.FindProperty("TenantId") is not null && !typeof(ITenantEntity).IsAssignableFrom(t.ClrType))
            .Select(t => t.ClrType.Name)];

        Assert.True(offenders.Length == 0, $"Entities with TenantId that are not ITenantEntity: {string.Join(", ", offenders)}");
    }

    // [Int] TenantBranding (TenantId is the key): isolation, create, change and audit.
    [Fact]
    public async Task TenantBranding_is_isolated_created_updated_and_audited()
    {
        await using (AppDbContext a = ContextFor(Ana, Pumas))
        {
            Assert.All(await a.Set<TenantBranding>().ToListAsync(), b => Assert.Equal(Pumas, b.TenantId));
            Assert.Single(await a.Set<TenantBranding>().ToListAsync());
        }

        await using (AppDbContext b = ContextFor(Gloria, Tigres))
        {
            Assert.All(await b.Set<TenantBranding>().ToListAsync(), x => Assert.Equal(Tigres, x.TenantId));
        }

        await using (AppDbContext db = ContextFor(Ana, Fresh))
        {
            db.Add(new TenantBranding { DisplayName = "Nueva marca" });
            await db.SaveChangesAsync();
        }

        Assert.Equal(Fresh, await _db.ScalarAsync<Guid>($"select tenant_id from public.tenant_branding where display_name = 'Nueva marca'"));
        Assert.Equal(Ana, await _db.ScalarAsync<Guid>($"select created_by from public.tenant_branding where tenant_id = '{Fresh}'"));

        await using (AppDbContext db = ContextFor(Ana, Fresh))
        {
            TenantBranding branding = await db.Set<TenantBranding>().SingleAsync();
            branding.DisplayName = "Marca renovada";
            await db.SaveChangesAsync();
        }

        await using AppDbContext read = ContextFor(Ana, Fresh);
        List<AuditLog> logs = await LogsAsync(read, "tenant_branding");
        Assert.Equal([AuditAction.Create, AuditAction.Update], logs.Select(l => l.Action));
        Assert.All(logs, l => Assert.Equal(Fresh, l.EntityId));
        using var update = JsonDocument.Parse(logs[1].Changes!);
        Assert.Equal("Nueva marca", update.RootElement.GetProperty("before").GetProperty("display_name").GetString());
        Assert.Equal("Marca renovada", update.RootElement.GetProperty("after").GetProperty("display_name").GetString());
    }

    // [Int] TenantLegalProfile (TenantId is the key): isolation, create, change, audit and InvoicingCredentialsRef always [REDACTED].
    [Fact]
    public async Task TenantLegalProfile_is_isolated_audited_and_never_exposes_credentials_ref()
    {
        await using (AppDbContext a = ContextFor(Ana, Pumas))
        {
            TenantLegalProfile own = Assert.Single(await a.Set<TenantLegalProfile>().ToListAsync());
            Assert.Equal(Pumas, own.TenantId);
        }

        await using (AppDbContext db = ContextFor(Ana, Fresh))
        {
            db.Add(new TenantLegalProfile
            {
                LegalName = "Club Nuevo",
                TaxIdType = TaxIdType.Nit,
                TaxId = "900000099",
                TaxRegime = TaxRegime.NotVatResponsible,
                Address = "Cra 1 # 2-3",
                CityCode = "66001",
                Email = "facturacion@nuevo.test",
                InvoicingCredentialsRef = "vault://credencial-real",
            });
            await db.SaveChangesAsync();
        }

        await using (AppDbContext db = ContextFor(Ana, Fresh))
        {
            TenantLegalProfile profile = await db.Set<TenantLegalProfile>().SingleAsync();
            profile.InvoicingCredentialsRef = "vault://otra-credencial";   // ONLY the sensitive column changes
            await db.SaveChangesAsync();
            profile.LegalName = "Club Nuevo S.A.";
            profile.InvoicingCredentialsRef = "vault://tercera";            // mixed change
            await db.SaveChangesAsync();
        }

        await using AppDbContext read = ContextFor(Ana, Fresh);
        List<AuditLog> logs = await LogsAsync(read, "tenant_legal_profiles");
        Assert.Equal([AuditAction.Create, AuditAction.Update, AuditAction.Update], logs.Select(l => l.Action));
        Assert.All(logs, l => Assert.DoesNotContain("vault://", l.Changes, StringComparison.Ordinal));

        using var only = JsonDocument.Parse(logs[1].Changes!);
        Assert.Equal("[REDACTED]", only.RootElement.GetProperty("before").GetProperty("invoicing_credentials_ref").GetString());
        Assert.Equal("[REDACTED]", only.RootElement.GetProperty("after").GetProperty("invoicing_credentials_ref").GetString());
        Assert.Single(only.RootElement.GetProperty("after").EnumerateObject());

        using var mixed = JsonDocument.Parse(logs[2].Changes!);
        Assert.Equal("Club Nuevo S.A.", mixed.RootElement.GetProperty("after").GetProperty("legal_name").GetString());
        Assert.Equal("[REDACTED]", mixed.RootElement.GetProperty("after").GetProperty("invoicing_credentials_ref").GetString());
    }

    // [Int] TenantInvitation: isolation, audited create and change, TokenHash always [REDACTED].
    [Fact]
    public async Task TenantInvitation_is_isolated_audited_and_never_exposes_token_hash()
    {
        await using (AppDbContext a = ContextFor(Ana, Pumas))
        {
            Assert.DoesNotContain(await a.Set<TenantInvitation>().ToListAsync(), i => i.Id == TigresInvitation || i.TenantId == Tigres);
        }

        await using (AppDbContext b = ContextFor(Gloria, Tigres))
        {
            Assert.Contains(await b.Set<TenantInvitation>().ToListAsync(), i => i.Id == TigresInvitation);
        }

        var invitation = new TenantInvitation
        {
            Id = Guid.CreateVersion7(),
            Email = "nuevo@pumas.test",
            Role = InvitationRole.Staff,
            TokenHash = "hash-super-secreto",
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(3),
        };
        await using (AppDbContext db = ContextFor(Ana, Pumas))
        {
            db.Add(invitation);
            await db.SaveChangesAsync();
            invitation.TokenHash = "otro-hash-secreto";
            await db.SaveChangesAsync();
            invitation.RevokedAt = DateTimeOffset.UtcNow;
            await db.SaveChangesAsync();
        }

        await using AppDbContext read = ContextFor(Ana, Pumas);
        var logs = (await LogsAsync(read, "tenant_invitations")).Where(l => l.EntityId == invitation.Id).ToList();
        Assert.Equal([AuditAction.Create, AuditAction.Update, AuditAction.Update], logs.Select(l => l.Action));
        Assert.All(logs, l => Assert.DoesNotContain("secreto", l.Changes, StringComparison.Ordinal));
        using var created = JsonDocument.Parse(logs[0].Changes!);
        Assert.Equal("[REDACTED]", created.RootElement.GetProperty("after").GetProperty("token_hash").GetString());
        using var tokenOnly = JsonDocument.Parse(logs[1].Changes!);
        Assert.Equal("[REDACTED]", tokenOnly.RootElement.GetProperty("after").GetProperty("token_hash").GetString());
    }

    // [Int] TenantMember: isolation, audited change.
    [Fact]
    public async Task TenantMember_is_isolated_and_audited()
    {
        await using (AppDbContext a = ContextFor(Ana, Pumas))
        {
            List<TenantMember> members = await a.Set<TenantMember>().ToListAsync();
            Assert.NotEmpty(members);
            Assert.All(members, m => Assert.Equal(Pumas, m.TenantId));
        }

        await using (AppDbContext db = ContextFor(Ana, Fresh))
        {
            TenantMember member = await db.Set<TenantMember>().SingleAsync(m => m.Id == FreshMember);
            member.Role = MemberRole.Admin;
            await db.SaveChangesAsync();
        }

        await using AppDbContext read = ContextFor(Ana, Fresh);
        AuditLog log = Assert.Single(await LogsAsync(read, "tenant_members"));
        Assert.Equal(AuditAction.Update, log.Action);
        Assert.Equal(FreshMember, log.EntityId);
        using var changes = JsonDocument.Parse(log.Changes!);
        Assert.Equal("STAFF", changes.RootElement.GetProperty("before").GetProperty("role").GetString());
        Assert.Equal("ADMIN", changes.RootElement.GetProperty("after").GetProperty("role").GetString());
    }

    // [Int] A non-member of the academy does not read its audit_logs, through the API or in an SQL session as app_api.
    [Fact]
    public async Task Non_member_cannot_read_audit_logs_through_the_api_or_a_sql_session()
    {
        Assert.True(await _db.ScalarAsync<long>($"select count(*) from public.audit_logs where tenant_id = '{Pumas}'") > 0);

        using HttpClient felipe = _factory.CreateClient();
        felipe.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TenantApiFactory.Token(Felipe));
        using HttpResponseMessage response = await felipe.GetAsync(new Uri($"/api/v1/tenants/{Pumas}/audit-logs", UriKind.Relative));
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        foreach (Guid stranger in new[] { Felipe, Hugo })
        {
            await using var connection = new NpgsqlConnection(_db.AppApiConnectionString);
            await connection.OpenAsync();
            await using var set = new NpgsqlCommand(
                $"select set_config('request.jwt.claims', '{{\"sub\":\"{stranger}\"}}', false), set_config('request.jwt.claim.sub', '{stranger}', false), set_config('app.tenant_id', '{Pumas}', false)", connection);
            await set.ExecuteNonQueryAsync();
            await using var count = new NpgsqlCommand("select count(*) from public.audit_logs", connection);
            Assert.Equal(0L, (long)(await count.ExecuteScalarAsync())!);
        }
    }

    // [Int] Changing the TenantId (the key) of TenantBranding or TenantLegalProfile is rejected by EF/interceptor and by the database as app_api; the row does not change.
    [Theory]
    [InlineData("tenant_branding")]
    [InlineData("tenant_legal_profiles")]
    public async Task Changing_the_TenantId_key_is_rejected_by_ef_and_by_the_database(string table)
    {
        string snapshotSql = $"select count(*) from public.{table} where tenant_id = '{Pumas}'";
        Assert.Equal(1L, await _db.ScalarAsync<long>(snapshotSql));
        string before = (await _db.ScalarAsync<string>($"select t::text from public.{table} t where tenant_id = '{Pumas}'"))!;

        await using (AppDbContext db = ContextFor(Ana, Pumas))
        {
            if (table == "tenant_branding")
            {
                (await db.Set<TenantBranding>().SingleAsync()).TenantId = Tigres;
            }
            else
            {
                (await db.Set<TenantLegalProfile>().SingleAsync()).TenantId = Tigres;
            }

            await Assert.ThrowsAnyAsync<InvalidOperationException>(() => db.SaveChangesAsync());
        }

        await using var connection = new NpgsqlConnection(_db.AppApiConnectionString);
        await connection.OpenAsync();
        await using var set = new NpgsqlCommand(
            $"select set_config('request.jwt.claims', '{{\"sub\":\"{Ana}\"}}', false), set_config('request.jwt.claim.sub', '{Ana}', false), set_config('app.tenant_id', '{Pumas}', false)", connection);
        await set.ExecuteNonQueryAsync();
        await using var update = new NpgsqlCommand($"update public.{table} set tenant_id = '{Tigres}' where tenant_id = '{Pumas}'", connection);
        await Assert.ThrowsAsync<PostgresException>(() => update.ExecuteNonQueryAsync());

        Assert.Equal(before, await _db.ScalarAsync<string>($"select t::text from public.{table} t where tenant_id = '{Pumas}'"));
        Assert.Equal(1L, await _db.ScalarAsync<long>(snapshotSql));
    }

    private sealed class FixedUser(Guid? userId) : ICurrentUser
    {
        public Guid? UserId { get; } = userId;
    }
}
