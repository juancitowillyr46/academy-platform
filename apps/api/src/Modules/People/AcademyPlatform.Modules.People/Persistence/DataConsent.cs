using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Modules.People.Persistence;

/// <summary>Authorization to process personal data. Never deleted: the trigger <c>guard_data_consent</c> only lets <c>revoked_at</c> be added.</summary>
public sealed class DataConsent : ITenantEntity, IAuditable
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Guid SubjectPersonId { get; set; }
    public Guid GrantedByPersonId { get; set; }
    public ConsentPurpose Purpose { get; set; }
    public string PolicyVersion { get; set; } = "";
    public ConsentChannel Channel { get; set; }
    [AuditIgnore]
    public string? EvidencePath { get; set; }
    public DateTimeOffset GrantedAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
}

public sealed class DataConsentConfiguration : IEntityTypeConfiguration<DataConsent>
{
    public void Configure(EntityTypeBuilder<DataConsent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("data_consents", t =>
        {
            t.HasCheckConstraint("ck_data_consents_purpose", AuditColumns.InList<ConsentPurpose>("purpose"));
            t.HasCheckConstraint("ck_data_consents_channel", AuditColumns.InList<ConsentChannel>("channel"));
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        RejectSimultaneousRevocations(builder);
        builder.HasOne<Person>().WithMany()
            .HasForeignKey(x => new { x.TenantId, x.SubjectPersonId }).HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Person>().WithMany()
            .HasForeignKey(x => new { x.TenantId, x.GrantedByPersonId }).HasPrincipalKey(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.TenantId, x.SubjectPersonId, x.GrantedByPersonId, x.Purpose, x.PolicyVersion })
            .IsUnique().HasFilter("revoked_at is null").HasDatabaseName("ix_data_consents_active");
        builder.ConfigureAudit();
    }

    private static void RejectSimultaneousRevocations(EntityTypeBuilder<DataConsent> builder) =>
        builder.Property(x => x.RevokedAt).IsConcurrencyToken();
}
