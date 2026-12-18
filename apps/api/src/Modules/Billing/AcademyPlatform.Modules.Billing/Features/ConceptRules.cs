using AcademyPlatform.Modules.Billing.Domain;
using AcademyPlatform.Shared.Infrastructure.Validation;
using FluentValidation;

namespace AcademyPlatform.Modules.Billing.Features;

internal static class ConceptRules
{
    private static readonly decimal LargestWholePrice = decimal.Truncate(MoneyColumn.LargestValue);

    public static IRuleBuilderOptions<T, string?> ConceptName<T>(this IRuleBuilderInitial<T, string?> rule) =>
        rule.Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(100).WithoutControlCharacters();

    public static IRuleBuilderOptions<T, decimal?> Price<T>(this IRuleBuilderInitial<T, decimal?> rule) =>
        rule.Cascade(CascadeMode.Stop).NotNull().GreaterThanOrEqualTo(0).LessThanOrEqualTo(LargestWholePrice)
            .Must(price => price == decimal.Truncate(price!.Value)).WithMessage("El precio va en pesos, sin centavos.");
}
