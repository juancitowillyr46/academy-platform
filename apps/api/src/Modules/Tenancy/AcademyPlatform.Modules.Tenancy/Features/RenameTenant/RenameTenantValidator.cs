using AcademyPlatform.Shared.Infrastructure.Validation;
using FluentValidation;

namespace AcademyPlatform.Modules.Tenancy.Features.RenameTenant;

public sealed class RenameTenantValidator : AbstractValidator<RenameTenantRequest>
{
    public const int MaxLength = 100;

    public RenameTenantValidator()
    {
        RuleFor(x => x.Name).Cascade(CascadeMode.Stop)
            .Must(name => !string.IsNullOrWhiteSpace(name)).WithMessage("Escribe el nombre de la academia.")
            .Must(name => name.Trim().Length <= MaxLength).WithMessage($"Usa máximo {MaxLength} caracteres.")
            .WithoutControlCharacters();
    }
}
