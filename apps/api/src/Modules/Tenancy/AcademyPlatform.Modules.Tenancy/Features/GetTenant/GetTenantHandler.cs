using AcademyPlatform.Modules.Tenancy.Persistence;
using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Tenancy.Features.GetTenant;

public sealed class GetTenantHandler(AppDbContext db, ITenantContext tenant)
{
    // The route filter already checked the academy and the membership, so the row exists.
    public Task<GetTenantResponse> Handle(CancellationToken ct) =>
        db.Set<Tenant>().AsNoTracking()
            .Where(t => t.Id == tenant.TenantId)
            .Select(t => new GetTenantResponse(t.Id, t.Name, t.Slug, t.Timezone, t.Currency))
            .SingleAsync(ct);
}
