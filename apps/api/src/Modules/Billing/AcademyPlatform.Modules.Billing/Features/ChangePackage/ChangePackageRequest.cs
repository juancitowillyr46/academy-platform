namespace AcademyPlatform.Modules.Billing.Features.ChangePackage;

/// <summary>Only <c>IsActive</c>, or the whole package, which replaces its data and items.</summary>
public sealed record ChangePackageRequest(string? Name, string? Description, DateOnly? ValidFrom, DateOnly? ValidTo, bool? IsActive, IReadOnlyList<PackageItemRequest>? Items)
{
    internal bool OnlyActivation => this is { IsActive: not null, Name: null, Description: null, ValidFrom: null, ValidTo: null, Items: null };
}
