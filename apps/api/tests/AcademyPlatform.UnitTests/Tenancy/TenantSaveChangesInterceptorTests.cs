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
}
