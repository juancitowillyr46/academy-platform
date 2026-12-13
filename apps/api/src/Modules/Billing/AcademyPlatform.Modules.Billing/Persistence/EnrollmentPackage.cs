using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Modules.Billing.Persistence;

/// <summary>Concepts grouped to enroll faster (HU-04.02). A catalog: soft deleted.</summary>
public sealed class EnrollmentPackage : ITenantEntity, IAuditable, ISoftDeletable
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public DateOnly? ValidFrom { get; set; }
    public DateOnly? ValidTo { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public Guid? DeletedBy { get; set; }
}

public sealed class EnrollmentPackageConfiguration : IEntityTypeConfiguration<EnrollmentPackage>
{
    public void Configure(EntityTypeBuilder<EnrollmentPackage> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("enrollment_packages", t => t.HasCheckConstraint("ck_enrollment_packages_valid_to", "valid_to >= valid_from"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.TenantId).ValueGeneratedNever();
        builder.Property(x => x.IsActive).HasDefaultValue(true).ValueGeneratedNever();
        builder.HasAlternateKey(x => new { x.TenantId, x.Id }).HasName("ak_enrollment_packages_tenant_id_id"); // for the composite foreign keys of the tables that use a package
        builder.ConfigureAudit();
    }
}
