namespace AcademyPlatform.Modules.Tenancy.Features.GetReceiptIssuer;

/// <summary>Who issues the receipts, to show them on screen; the tax id is already written («NIT 901.234.567-7»).</summary>
public sealed record ReceiptIssuerResponse(string DisplayName, string LegalName, string TaxId, string? Footer);
