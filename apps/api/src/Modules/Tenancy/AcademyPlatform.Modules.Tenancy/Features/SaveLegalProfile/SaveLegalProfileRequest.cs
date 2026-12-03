using AcademyPlatform.Modules.Tenancy.Persistence;

namespace AcademyPlatform.Modules.Tenancy.Features.SaveLegalProfile;

public sealed record SaveLegalProfileRequest(
    string LegalName,
    TaxIdType? TaxIdType,
    string TaxId,
    string? TaxIdDv,
    TaxRegime? TaxRegime,
    string Address,
    string CityCode,
    string? Phone,
    string Email);
