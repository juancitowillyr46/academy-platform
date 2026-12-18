using AcademyPlatform.Shared.Infrastructure.Validation;
using FluentValidation;

namespace AcademyPlatform.Modules.Tenancy.Features.JoinWithInvitation;

public sealed class JoinWithInvitationValidator : AbstractValidator<JoinWithInvitationRequest>
{
    private const int SupabaseBcryptMaxLength = 72;

    public JoinWithInvitationValidator()
    {
        RuleFor(x => x.FullName).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(100).WithoutControlCharacters();
        RuleFor(x => x.Phone).Matches("^\\+[0-9]{8,15}\\z").WithMessage("El celular empieza con + y tiene de 8 a 15 dígitos.")
            .When(x => x.Phone is not null);

        RuleFor(x => x.Password).Cascade(CascadeMode.Stop).NotEmpty()
            .Length(8, SupabaseBcryptMaxLength).WithMessage("La contraseña tiene de 8 a 72 caracteres.");
    }
}
