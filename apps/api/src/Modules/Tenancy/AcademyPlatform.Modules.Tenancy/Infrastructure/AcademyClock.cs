using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Modules.Tenancy.Persistence;
using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Tenancy.Infrastructure;

public sealed class AcademyClock(AppDbContext db, ITenantContext tenant) : IAcademyClock
{
    public async Task<DateOnly> TodayAsync(CancellationToken ct)
    {
        string timezone = await db.Set<Tenant>().Where(t => t.Id == tenant.TenantId).Select(t => t.Timezone).SingleAsync(ct);
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, TimeZoneInfo.FindSystemTimeZoneById(timezone)).DateTime);
    }
}
