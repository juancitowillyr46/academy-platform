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
    private const IsolationLevel RejectStaleWrites = IsolationLevel.RepeatableRead;

    public async Task<LegalProfileResponse> Handle(SaveLegalProfileRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                return await ReplaceWholeProfileAsync(request, ct);
            }
            catch (Exception ex) when (attempt < MaxAttempts && AnotherRequestSavedFirst(ex))
            {
                db.ChangeTracker.Clear();
            }
        }
    }

    private static bool AnotherRequestSavedFirst(Exception ex) =>
        ex.GetBaseException() is DbException { SqlState: UniqueViolation or SerializationFailure };

    private async Task<LegalProfileResponse> ReplaceWholeProfileAsync(SaveLegalProfileRequest request, CancellationToken ct)
    {
        await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync(RejectStaleWrites, ct);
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
        await transaction.CommitAsync(ct);
        return LegalProfileResponse.From(profile);
    }
}
