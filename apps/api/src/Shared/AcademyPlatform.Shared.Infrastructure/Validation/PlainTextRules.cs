using FluentValidation;

namespace AcademyPlatform.Shared.Infrastructure.Validation;

public static class PlainTextRules
{
    public static IRuleBuilderOptions<T, string?> WithoutControlCharacters<T>(this IRuleBuilder<T, string?> rule) =>
        rule.Matches("^\\P{Cc}*\\z").WithMessage("El texto no es válido.");
}
