using AcademyPlatform.Modules.Tenancy.Persistence;
using FluentValidation;

namespace AcademyPlatform.Modules.Tenancy.Features.InviteMember;

public sealed class InviteMemberValidator : AbstractValidator<InviteMemberRequest>
{
    private const string OnlyVisibleAsciiSafeForEmailHeaders = "^[!-~]+\\z";

    public InviteMemberValidator()
    {
        RuleFor(x => x.Email).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(254).EmailAddress()
            .Matches(OnlyVisibleAsciiSafeForEmailHeaders).WithMessage("El correo no es válido.");
        RuleFor(x => x.Role).Cascade(CascadeMode.Stop).NotNull().IsInEnum()
            .NotEqual(InvitationRole.Owner).WithMessage("No se puede invitar con el rol OWNER.");
    }
}
