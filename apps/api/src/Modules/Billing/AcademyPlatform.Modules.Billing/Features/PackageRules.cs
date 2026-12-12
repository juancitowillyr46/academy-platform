using FluentValidation;

namespace AcademyPlatform.Modules.Billing.Features;

/// <summary>Shape rules shared by creating and replacing a package.</summary>
internal static class PackageRules
{
    private const string NoControlCharacters = "^\\P{Cc}*\\z";

    public static IRuleBuilderOptions<T, string?> Description<T>(this IRuleBuilderInitial<T, string?> rule) =>
        rule.Cascade(CascadeMode.Stop).MaximumLength(500).Matches(NoControlCharacters).WithMessage("El texto no es válido.");

    public static IRuleBuilderOptions<T, IReadOnlyList<PackageItemRequest>?> Items<T>(this IRuleBuilderInitial<T, IReadOnlyList<PackageItemRequest>?> rule) =>
        rule.Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Agrega al menos un concepto.")
            .Must(items => items!.All(i => i is not null)).WithMessage("El concepto no es válido.")
            .Must(items => items!.Select(i => i.ConceptId).Distinct().Count() == items!.Count).WithMessage("No repitas conceptos.");
}

public sealed class PackageItemValidator : AbstractValidator<PackageItemRequest>
{
    public PackageItemValidator()
    {
        RuleFor(x => x.ConceptId).NotNull();
        RuleFor(x => x.Price).Price().When(x => x.Price is not null);
        RuleFor(x => x.Price).NotNull().When(x => x.PromoMonths is not null).WithMessage("La promoción necesita un precio.");
        RuleFor(x => x.PromoMonths).InclusiveBetween(1, short.MaxValue);
        RuleFor(x => x.Quantity).InclusiveBetween(1, short.MaxValue);
    }
}
