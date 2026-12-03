using AcademyPlatform.Modules.Tenancy.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Tenancy.Features.GetLegalProfile;

public sealed class GetLegalProfileHandler(AppDbContext db)
{
    private static readonly Error NotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "La academia aún no tiene datos legales.", StatusCodes.Status404NotFound);

    public async Task<Result<LegalProfileResponse>> Handle(CancellationToken ct)
    {
        TenantLegalProfile? profile = await db.Set<TenantLegalProfile>().AsNoTracking().SingleOrDefaultAsync(ct);
        if (profile is null)
        {
            return NotFound;
        }

        return LegalProfileResponse.From(profile);
    }
}
