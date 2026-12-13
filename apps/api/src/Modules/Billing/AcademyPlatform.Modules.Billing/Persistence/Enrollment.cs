using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Modules.Billing.Persistence;

/// <summary>A player enrolled in the academy (HU-04.03). Financial record: never deleted, it is ended.</summary>
public sealed class Enrollment : ITenantEntity, IAuditable
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid PlayerId { get; set; }
    public Guid? PackageId { get; set; }
    public short BillingDay { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
{
    public void Configure(EntityTypeBuilder<Enrollment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("enrollments", t =>
        {
            t.HasCheckConstraint("ck_enrollments_billing_day", "billing_day between 1 and 28");
            t.HasCheckConstraint("ck_enrollments_status", AuditColumns.InList<EnrollmentStatus>("status"));
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.TenantId).ValueGeneratedNever();
        builder.HasAlternateKey(x => new { x.TenantId, x.Id }).HasName("ak_enrollments_tenant_id_id");
        builder.HasOne<EnrollmentPackage>().WithMany()
            .HasForeignKey(x => new { x.TenantId, x.PackageId }).HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_enrollments_enrollment_packages_tenant_id_package_id");
        // The foreign key to players is added by the migration: Billing does not see People's entities.
        builder.HasIndex(x => new { x.TenantId, x.PlayerId }).IsUnique().HasFilter("status <> 'ENDED'").HasDatabaseName("ix_enrollments_open");
        builder.ConfigureAudit();
    }
}
