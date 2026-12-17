using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Modules.People.Persistence;

/// <summary>Person of one academy (ADR 0008). Personal data never reaches <c>audit_logs</c>.</summary>
public sealed class Person : ITenantEntity, IAuditable, ISoftDeletable
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    [AuditIgnore]
    public string FirstName { get; set; } = "";
    [AuditIgnore]
    public string LastName { get; set; } = "";
    [AuditIgnore]
    public DateOnly? BirthDate { get; set; }
    [AuditIgnore]
    public DocumentType? DocumentType { get; set; }
    [AuditIgnore]
    public string? DocumentNumber { get; set; }
    [AuditIgnore]
    public string? Phone { get; set; }
    [AuditIgnore]
    public string? Email { get; set; }
    [AuditIgnore]
    public Gender? Gender { get; set; }
    public Guid? UserId { get; set; }
    public DateTimeOffset? AnonymizedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public Guid? DeletedBy { get; set; }
}

public sealed class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.ToTable("people", t =>
        {
            t.HasCheckConstraint("ck_people_document_type", AuditColumns.InList<DocumentType>("document_type"));
            t.HasCheckConstraint("ck_people_gender", AuditColumns.InList<Gender>("gender"));
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.TenantId).ValueGeneratedNever();
        builder.HasAlternateKey(x => new { x.TenantId, x.Id });
        builder.HasIndex(x => new { x.TenantId, x.DocumentType, x.DocumentNumber }).IsUnique().HasFilter("deleted_at is null");
        builder.HasIndex(x => new { x.TenantId, x.Phone }).HasFilter("phone is not null and deleted_at is null");
        builder.ConfigureAudit();
    }
}
