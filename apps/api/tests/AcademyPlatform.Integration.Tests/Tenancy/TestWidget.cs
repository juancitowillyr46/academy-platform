using AcademyPlatform.Shared.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Integration.Tests.Tenancy;

/// <summary>Entidad de academia SOLO de pruebas (HU-00.04): la tabla <c>test_widgets</c> la crea el fixture, nunca una migración.</summary>
public sealed class TestWidget : ITenantEntity
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    public Guid TenantId { get; set; }

    public string Name { get; set; } = "";
}

public sealed class TestWidgetConfiguration : IEntityTypeConfiguration<TestWidget>
{
    public void Configure(EntityTypeBuilder<TestWidget> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("test_widgets");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
    }
}
