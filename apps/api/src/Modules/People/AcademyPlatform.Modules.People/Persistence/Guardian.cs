using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Modules.People.Persistence;

/// <summary>Guardian role (1 to 1 with <see cref="Person"/>).</summary>
public sealed class Guardian : ITenantEntity, IAuditable, ISoftDeletable
{
    public Guid PersonId { get; set; }
    public Guid TenantId { get; set; }
    [AuditIgnore]
    public string? InvoiceName { get; set; }
    [AuditIgnore]
    public InvoiceDocumentType? InvoiceDocumentType { get; set; }
    [AuditIgnore]
    public string? InvoiceDocumentNumber { get; set; }
    [AuditIgnore]
    public string? InvoiceEmail { get; set; }
    [AuditIgnore]
    public string? Address { get; set; }
    [AuditIgnore]
    public string? CityCode { get; set; }
    public NotifyChannel NotifyChannel { get; set; } = NotifyChannel.Whatsapp;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public Guid? DeletedBy { get; set; }
}

public sealed class GuardianConfiguration : IEntityTypeConfiguration<Guardian>
{
    public void Configure(EntityTypeBuilder<Guardian> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("guardians", t =>
        {
            t.HasCheckConstraint("ck_guardians_invoice_document_type", AuditColumns.InList<InvoiceDocumentType>("invoice_document_type"));
            t.HasCheckConstraint("ck_guardians_notify_channel", AuditColumns.InList<NotifyChannel>("notify_channel"));
        });
        builder.HasKey(x => x.PersonId);
        builder.Property(x => x.PersonId).ValueGeneratedNever();
        builder.Property(x => x.TenantId).ValueGeneratedNever();
        builder.HasAlternateKey(x => new { x.TenantId, x.PersonId });
        builder.HasOne<Person>().WithOne()
            .HasForeignKey<Guardian>(x => new { x.TenantId, x.PersonId }).HasPrincipalKey<Person>(x => new { x.TenantId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        builder.ConfigureAudit();
    }
}
