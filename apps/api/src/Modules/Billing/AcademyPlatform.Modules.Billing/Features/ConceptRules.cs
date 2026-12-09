using FluentValidation;

namespace AcademyPlatform.Modules.Billing.Features;

/// <summary>Shape rules shared by creating and changing a concept.</summary>
internal static class ConceptRules
{
    private const decimal LargestPrice = 9_999_999_999m; // the column is numeric(12,2)

    public static IRuleBuilderOptions<T, string?> ConceptName<T>(this IRuleBuilderInitial<T, string?> rule) =>
        rule.Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(100).Matches("^\\P{Cc}*\\z").WithMessage("El texto no es válido.");

    public static IRuleBuilderOptions<T, decimal?> Price<T>(this IRuleBuilderInitial<T, decimal?> rule) =>
        rule.Cascade(CascadeMode.Stop).NotNull().GreaterThanOrEqualTo(0).LessThanOrEqualTo(LargestPrice)
            .Must(price => price == decimal.Truncate(price!.Value)).WithMessage("El precio va en pesos, sin centavos.");
}
