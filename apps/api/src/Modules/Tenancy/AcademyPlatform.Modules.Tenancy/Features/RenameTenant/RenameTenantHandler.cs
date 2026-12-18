using AcademyPlatform.Modules.Tenancy.Persistence;
using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Tenancy.Features.RenameTenant;

public sealed class RenameTenantHandler(AppDbContext db, ITenantContext tenant)
{
    public async Task<RenameTenantResponse> Handle(RenameTenantRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        Tenant academy = await db.Set<Tenant>().SingleAsync(t => t.Id == tenant.TenantId, ct);
        string name = request.Name.Trim();
        if (academy.Name != name)
        {
            academy.Name = name;
            await db.SaveChangesAsync(ct);
        }

        return new RenameTenantResponse(academy.Id, academy.Name);
    }
}
