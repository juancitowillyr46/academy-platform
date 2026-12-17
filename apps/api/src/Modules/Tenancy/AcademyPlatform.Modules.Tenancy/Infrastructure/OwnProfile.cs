using AcademyPlatform.Modules.Tenancy.Contracts;
using AcademyPlatform.Modules.Tenancy.Persistence;
using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Tenancy.Infrastructure;

public sealed class OwnProfile(AppDbContext db, ICurrentUser user) : IOwnProfile
{
    public async Task<string?> FullNameAsync(CancellationToken ct) =>
        await db.Set<Profile>().Where(p => p.Id == user.UserId && p.FullName != "").Select(p => p.FullName).SingleOrDefaultAsync(ct);
}
