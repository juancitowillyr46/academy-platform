using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.UnitTests.Tenancy;

[Trait("Category", "Unit")]
public sealed class TenantSaveChangesInterceptorTests
{
    private sealed class Widget : ITenantEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid TenantId { get; set; }
    }

    private sealed class FakeTenantContext(Guid? tenantId) : ITenantContext
    {
        public Guid? TenantId => tenantId;

        public Guid? MemberId => null;

        public string? Role => null;
    }

    private sealed class WidgetDbContext(DbContextOptions<WidgetDbContext> options) : DbContext(options)
    {
        public DbSet<Widget> Widgets => Set<Widget>();

        // Igual que AppDbContext: TenantId es token de concurrencia, así UPDATE/DELETE no afectan filas de otra academia.
        protected override void OnModelCreating(ModelBuilder modelBuilder) =>
            modelBuilder.Entity<Widget>().Property(w => w.TenantId).IsConcurrencyToken();
    }

    private static WidgetDbContext CreateDb(string name, Guid? tenantId) =>
        new(new DbContextOptionsBuilder<WidgetDbContext>()
            .UseInMemoryDatabase(name)
            .AddInterceptors(new TenantSaveChangesInterceptor(new FakeTenantContext(tenantId)))
            .Options);

    // [Unit] Criterio 4: al crear asigna TenantId desde ITenantContext.
    [Fact]
    public async Task Create_assigns_TenantId_from_context_and_overrides_any_value()
    {
        var tenant = Guid.NewGuid();
        await using var db = CreateDb(nameof(Create_assigns_TenantId_from_context_and_overrides_any_value), tenant);
        var widget = new Widget { TenantId = Guid.NewGuid() };
        db.Add(widget);

        await db.SaveChangesAsync();

        Assert.Equal(tenant, widget.TenantId);
    }

    // [Unit] Criterio 4: sin tenant en el contexto no se crea nada.
    [Fact]
    public async Task Create_without_tenant_throws()
    {
        await using var db = CreateDb(nameof(Create_without_tenant_throws), null);
        db.Add(new Widget());

        await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync());
    }

    // [Unit] Criterio 4: si TenantId cambia al modificar, lanza error.
    [Fact]
    public async Task Modifying_TenantId_throws()
    {
        var tenant = Guid.NewGuid();
        await using var db = CreateDb(nameof(Modifying_TenantId_throws), tenant);
        var widget = new Widget();
        db.Add(widget);
        await db.SaveChangesAsync();

        widget.TenantId = Guid.NewGuid();

        await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync());
    }

    private static async Task<WidgetDbContext> SeedAsync(string name, Guid tenant, Guid id)
    {
        await using var seed = CreateDb(name, tenant);
        seed.Add(new Widget { Id = id });
        await seed.SaveChangesAsync();
        return CreateDb(name, tenant);
    }

    // [Unit] Update de una entidad no cargada de otra academia (Id y TenantId ajenos) lanza.
    [Fact]
    public async Task Update_of_unloaded_entity_from_another_tenant_throws()
    {
        var other = Guid.NewGuid();
        await using var db = CreateDb(nameof(Update_of_unloaded_entity_from_another_tenant_throws), Guid.NewGuid());
        db.Update(new Widget { TenantId = other });

        await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync());
    }

    // [Unit] Remove de una entidad de otra academia lanza.
    [Fact]
    public async Task Remove_of_entity_from_another_tenant_throws()
    {
        await using var db = CreateDb(nameof(Remove_of_entity_from_another_tenant_throws), Guid.NewGuid());
        db.Remove(new Widget { TenantId = Guid.NewGuid() });

        await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync());
    }

    // [Unit] Update y Remove de la propia academia funcionan.
    [Fact]
    public async Task Update_and_remove_of_own_tenant_entity_work()
    {
        var tenant = Guid.NewGuid();
        var id = Guid.NewGuid();
        await using (var db = await SeedAsync(nameof(Update_and_remove_of_own_tenant_entity_work), tenant, id))
        {
            db.Update(new Widget { Id = id, TenantId = tenant });
            await db.SaveChangesAsync();
        }

        await using var other = CreateDb(nameof(Update_and_remove_of_own_tenant_entity_work), tenant);
        other.Remove(new Widget { Id = id, TenantId = tenant });
        await other.SaveChangesAsync();
        Assert.Empty(await other.Widgets.ToListAsync());
    }

    // [Unit] Update/Remove con el Id de otra academia pero el TenantId de la propia: el token de concurrencia lo frena y la fila ajena queda intacta.
    [Fact]
    public async Task Update_and_remove_with_foreign_Id_and_own_TenantId_do_not_touch_the_foreign_row()
    {
        string name = nameof(Update_and_remove_with_foreign_Id_and_own_TenantId_do_not_touch_the_foreign_row);
        var mine = Guid.NewGuid();
        var foreignTenant = Guid.NewGuid();
        var foreignId = Guid.NewGuid();
        await using (var seed = CreateDb(name, foreignTenant))
        {
            seed.Add(new Widget { Id = foreignId });
            await seed.SaveChangesAsync();
        }

        await using (var db = CreateDb(name, mine))
        {
            db.Update(new Widget { Id = foreignId, TenantId = mine });
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => db.SaveChangesAsync());
        }

        await using (var db = CreateDb(name, mine))
        {
            db.Remove(new Widget { Id = foreignId, TenantId = mine });
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => db.SaveChangesAsync());
        }

        await using var check = CreateDb(name, foreignTenant);
        Assert.Equal(foreignTenant, (await check.Widgets.SingleAsync(w => w.Id == foreignId)).TenantId);
    }
}
