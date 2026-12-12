using FluentValidation;

namespace AcademyPlatform.Modules.Billing.Features.ChangePackage;

public sealed class ChangePackageValidator : AbstractValidator<ChangePackageRequest>
{
    public ChangePackageValidator() =>
        When(x => !x.OnlyActivation, () =>
        {
            RuleFor(x => x.Name).ConceptName();
            RuleFor(x => x.Description).Description();
            RuleFor(x => x.ValidTo).GreaterThanOrEqualTo(x => x.ValidFrom).When(x => x.ValidFrom is not null && x.ValidTo is not null)
                .WithMessage("La fecha final no puede ser anterior a la inicial.");
            RuleFor(x => x.Items).Items();
            RuleForEach(x => x.Items).SetValidator(new PackageItemValidator());
        });
}
