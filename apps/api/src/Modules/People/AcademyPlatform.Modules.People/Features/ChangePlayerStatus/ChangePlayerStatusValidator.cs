using FluentValidation;

namespace AcademyPlatform.Modules.People.Features.ChangePlayerStatus;

public sealed class ChangePlayerStatusValidator : AbstractValidator<ChangePlayerStatusRequest>
{
    public ChangePlayerStatusValidator() => RuleFor(x => x.Status).Cascade(CascadeMode.Stop).NotNull().IsInEnum();
}
