using FluentValidation;

namespace AcademyPlatform.Modules.Tenancy.Features.ChangeMemberStatus;

public sealed class ChangeMemberStatusValidator : AbstractValidator<ChangeMemberStatusRequest>
{
    public ChangeMemberStatusValidator() => RuleFor(x => x.Status).Cascade(CascadeMode.Stop).NotNull().IsInEnum();
}
