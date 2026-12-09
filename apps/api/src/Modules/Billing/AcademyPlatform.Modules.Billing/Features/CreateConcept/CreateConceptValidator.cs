using FluentValidation;

namespace AcademyPlatform.Modules.Billing.Features.CreateConcept;

public sealed class CreateConceptValidator : AbstractValidator<CreateConceptRequest>
{
    public CreateConceptValidator()
    {
        RuleFor(x => x.Name).ConceptName();
        RuleFor(x => x.Category).Cascade(CascadeMode.Stop).NotNull().IsInEnum();
        RuleFor(x => x.BillingPeriod).Cascade(CascadeMode.Stop).NotNull().IsInEnum();
        RuleFor(x => x.DefaultPrice).Price();
    }
}
