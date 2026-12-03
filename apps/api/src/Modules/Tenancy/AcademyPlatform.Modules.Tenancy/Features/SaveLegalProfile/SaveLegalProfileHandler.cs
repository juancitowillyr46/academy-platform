using System.Data;
using System.Data.Common;
using AcademyPlatform.Modules.Tenancy.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace AcademyPlatform.Modules.Tenancy.Features.SaveLegalProfile;

public sealed class SaveLegalProfileHandler(AppDbContext db)
{
    private const string UniqueViolation = "23505";
    private const string SerializationFailure = "40001";
    private const int MaxAttempts = 5;

    public async Task<LegalProfileResponse> Handle(SaveLegalProfileRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                return await SaveAsync(request, ct);
            }
            catch (Exception ex) when (attempt < MaxAttempts && ex.GetBaseException() is DbException { SqlState: UniqueViolation or SerializationFailure })
            {
                // GetBaseException: EF wraps 40001 as a transient failure, not only as a DbUpdateException.
                // Another request saved in between: read its row and save over it. The last save wins as a whole.
                db.ChangeTracker.Clear();
            }
        }
    }

    // EF only writes the changed columns. Repeatable read rejects a stale write, so two saves never mix their fields.
    private async Task<LegalProfileResponse> SaveAsync(SaveLegalProfileRequest request, CancellationToken ct)
    {
        await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct);
        TenantLegalProfile? profile = await db.Set<TenantLegalProfile>().SingleOrDefaultAsync(ct);
        if (profile is null)
        {
            profile = new TenantLegalProfile();
            db.Add(profile);
        }

        profile.LegalName = request.LegalName.Trim();
        profile.TaxIdType = request.TaxIdType!.Value; // the validator requires it
        profile.TaxId = request.TaxId;
        profile.TaxIdDv = string.IsNullOrEmpty(request.TaxIdDv) ? null : request.TaxIdDv;
        profile.TaxRegime = request.TaxRegime!.Value; // the validator requires it
        profile.Address = request.Address.Trim();
        profile.CityCode = request.CityCode;
        profile.Phone = request.Phone;
        profile.Email = request.Email;

        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        return LegalProfileResponse.From(profile);
    }
}
