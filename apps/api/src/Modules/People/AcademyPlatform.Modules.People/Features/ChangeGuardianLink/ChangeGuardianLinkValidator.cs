using AcademyPlatform.Modules.People.Persistence;
using FluentValidation;

namespace AcademyPlatform.Modules.People.Features.ChangeGuardianLink;

public sealed class ChangeGuardianLinkValidator : AbstractValidator<ChangeGuardianLinkRequest>
{
    public ChangeGuardianLinkValidator()
    {
        RuleFor(x => x.IsPrimary).NotEqual(false).WithMessage("Para cambiar de principal, marca a otro acudiente.");
        RuleFor(x => x.Relationship).Cascade(CascadeMode.Stop).IsInEnum()
            .NotEqual(Relationship.Self).WithMessage("El parentesco no puede cambiar a SELF.");
        RuleFor(x => x).Must(x => x is not { IsPrimary: null, Relationship: null, ReceivesNotifications: null })
            .OverridePropertyName("body").WithMessage("Envía al menos un dato para cambiar.");
    }
}
