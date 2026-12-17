using FluentValidation;

namespace AcademyPlatform.Modules.People.Features.CheckGuardianPhone;

public sealed class CheckGuardianPhoneValidator : AbstractValidator<CheckGuardianPhoneRequest>
{
    public CheckGuardianPhoneValidator() =>
        RuleFor(x => x.Phone).Cascade(CascadeMode.Stop).NotEmpty()
            .Matches("^\\+[0-9]{8,15}\\z").WithMessage("El celular empieza con + y tiene de 8 a 15 dígitos.");
}
