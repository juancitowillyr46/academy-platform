using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.People.Features.CheckGuardianPhone;

public sealed class CheckGuardianPhoneHandler(AppDbContext db)
{
    public async Task<Result<CheckGuardianPhoneResponse>> Handle(CheckGuardianPhoneRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        bool inUse = await db.Set<Person>()
            .WithGuardianPhone(db.Set<Guardian>(), request.Phone!, request.ExceptPersonId ?? Guid.Empty)
            .AnyAsync(ct);
        return new CheckGuardianPhoneResponse(inUse);
    }
}
