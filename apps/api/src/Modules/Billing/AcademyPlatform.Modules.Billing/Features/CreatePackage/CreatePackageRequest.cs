namespace AcademyPlatform.Modules.Billing.Features.CreatePackage;

/// <summary><c>IsActive</c> defaults to true; empty dates mean no limit.</summary>
public sealed record CreatePackageRequest(string? Name, string? Description, DateOnly? ValidFrom, DateOnly? ValidTo, bool? IsActive, IReadOnlyList<PackageItemRequest>? Items);
