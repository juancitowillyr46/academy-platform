using AcademyPlatform.Modules.Tenancy.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Tenancy.Features.SaveLegalProfile;

public sealed class SaveLegalProfileHandler(AppDbContext db)
{
    public Task<Result<LegalProfileResponse>> Handle(SaveLegalProfileRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SerializableTransaction.RunRetryingConflictsAsync(db, () => ReplaceWholeProfileAsync(request, ct), ct);
    }

    private async Task<Result<LegalProfileResponse>> ReplaceWholeProfileAsync(SaveLegalProfileRequest request, CancellationToken ct)
    {
        TenantLegalProfile? profile = await db.Set<TenantLegalProfile>().SingleOrDefaultAsync(ct);
        if (profile is null)
        {
            profile = new TenantLegalProfile();
            db.Add(profile);
        }

        profile.LegalName = request.LegalName.Trim();
        profile.TaxIdType = request.TaxIdType!.Value;
        profile.TaxId = request.TaxId;
        profile.TaxIdDv = string.IsNullOrEmpty(request.TaxIdDv) ? null : request.TaxIdDv;
        profile.TaxRegime = request.TaxRegime!.Value;
        profile.Address = request.Address.Trim();
        profile.CityCode = request.CityCode;
        profile.Phone = request.Phone;
        profile.Email = request.Email;

        await db.SaveChangesAsync(ct);
        return LegalProfileResponse.From(profile);
    }
}
