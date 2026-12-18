using AcademyPlatform.Modules.Tenancy.Persistence;

namespace AcademyPlatform.Modules.Tenancy.Features;

/// <summary>Answer of both legal profile slices. Without the invoicing data.</summary>
public sealed record LegalProfileResponse(
    string LegalName,
    TaxIdType TaxIdType,
    string TaxId,
    string? TaxIdDv,
    TaxRegime TaxRegime,
    string Address,
    string CityCode,
    string? Phone,
    string Email,
    string? DpaAcceptedVersion,
    DateTimeOffset? DpaAcceptedAt)
{
    public static LegalProfileResponse From(TenantLegalProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return new(
            profile.LegalName, profile.TaxIdType, profile.TaxId, profile.TaxIdDv, profile.TaxRegime, profile.Address,
            profile.CityCode, profile.Phone, profile.Email, profile.DpaAcceptedVersion, profile.DpaAcceptedAt);
    }
}
