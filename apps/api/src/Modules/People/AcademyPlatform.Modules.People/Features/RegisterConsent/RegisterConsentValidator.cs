using AcademyPlatform.Modules.People.Persistence;
using FluentValidation;

namespace AcademyPlatform.Modules.People.Features.RegisterConsent;

public sealed class RegisterConsentValidator : AbstractValidator<RegisterConsentRequest>
{
    public RegisterConsentValidator()
    {
        RuleFor(x => x.SubjectPersonId).NotEmpty();
        RuleFor(x => x.GrantedByPersonId).NotEmpty();
        RuleFor(x => x.Purpose).Cascade(CascadeMode.Stop).NotNull().IsInEnum()
            .NotEqual(ConsentPurpose.Health).WithMessage("La autorización de salud todavía no está disponible.");
        RuleFor(x => x.PolicyVersion).Cascade(CascadeMode.Stop).NotEmpty()
            .Matches("^[A-Za-z0-9._-]{1,20}\\z").WithMessage("La versión tiene hasta 20 letras, números, puntos o guiones.");
        RuleFor(x => x.Channel).Cascade(CascadeMode.Stop).NotNull().IsInEnum();
    }
}
