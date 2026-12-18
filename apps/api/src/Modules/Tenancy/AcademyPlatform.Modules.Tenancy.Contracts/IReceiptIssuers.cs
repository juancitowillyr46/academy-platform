using AcademyPlatform.Shared.Kernel.Results;

namespace AcademyPlatform.Modules.Tenancy.Contracts;

public interface IReceiptIssuers
{
    /// <summary>The academy of the request as its receipts show it; 409 <c>LEGAL_PROFILE_REQUIRED</c> without legal data.</summary>
    public Task<Result<ReceiptIssuer>> CurrentAsync(CancellationToken ct);
}

/// <summary><c>TaxId</c> is already written («NIT 901.234.567-7»); <c>City</c> is empty if its DANE code is unknown.</summary>
public sealed record ReceiptIssuer(
    string DisplayName, string LegalName, string TaxId, string Address, string? City, string? Phone, string Email, string? Footer);
