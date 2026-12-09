using FluentValidation;

namespace AcademyPlatform.Modules.Billing.Features.ChangeConcept;

public sealed class ChangeConceptValidator : AbstractValidator<ChangeConceptRequest>
{
    public ChangeConceptValidator()
    {
        RuleFor(x => x.Name).ConceptName().When(x => x.Name is not null);
        RuleFor(x => x.Category).IsInEnum();
        RuleFor(x => x.BillingPeriod).IsInEnum();
        RuleFor(x => x.DefaultPrice).Price().When(x => x.DefaultPrice is not null);
        RuleFor(x => x).Must(x => x is not { Name: null, Category: null, BillingPeriod: null, DefaultPrice: null, IsActive: null })
            .OverridePropertyName("body").WithMessage("Envía al menos un dato para cambiar.");
    }
}
