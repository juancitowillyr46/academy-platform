using AcademyPlatform.Shared.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Integration.Tests.Tenancy;

/// <summary>Test-ONLY academy entity (HU-00.04): the fixture creates the <c>test_widgets</c> table, never a migration.</summary>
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
