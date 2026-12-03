using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AcademyPlatform.Modules.Tenancy.Persistence;

/// <summary>The <see cref="AuditLog"/> entity lives in the shared infrastructure; the module that owns <see cref="Tenant"/> declares its FK to <c>tenants</c>.</summary>
public sealed class AuditLogTenantRelation : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
    }
}
