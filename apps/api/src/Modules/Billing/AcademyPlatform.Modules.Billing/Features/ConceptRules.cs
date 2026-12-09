using FluentValidation;

namespace AcademyPlatform.Modules.Billing.Features;

/// <summary>Shape rules shared by creating and changing a concept.</summary>
internal static class ConceptRules
{
    public static IRuleBuilderOptions<T, string?> ConceptName<T>(this IRuleBuilderInitial<T, string?> rule) =>
        rule.Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(100).Matches("^\\P{Cc}*\\z").WithMessage("El texto no es válido.");

    public static IRuleBuilderOptions<T, decimal?> Price<T>(this IRuleBuilderInitial<T, decimal?> rule) =>
        rule.Cascade(CascadeMode.Stop).NotNull().GreaterThanOrEqualTo(0)
            .PrecisionScale(12, 2, ignoreTrailingZeros: true).WithMessage("El precio admite hasta 10 dígitos y 2 decimales.");
}
