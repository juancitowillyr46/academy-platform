using AcademyPlatform.Modules.Tenancy.Domain;
using AcademyPlatform.Shared.Infrastructure.Validation;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace AcademyPlatform.Modules.Tenancy.Features.CreateTenant;

public sealed class CreateTenantValidator : AbstractValidator<CreateTenantRequest>
{
    public CreateTenantValidator(IOptions<SlugOptions> slugs)
    {
        ArgumentNullException.ThrowIfNull(slugs);
        string[] reserved = slugs.Value.Reserved;
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100).WithoutControlCharacters();
        RuleFor(x => x.Name)
            .Must(name => SlugGenerator.Candidates(name, reserved).Any())
            .WithMessage("El nombre debe tener al menos una letra o un número.")
            .When(x => x.Slug is null && !string.IsNullOrEmpty(x.Name));
        RuleFor(x => x.Slug)
            .Matches("^[a-z0-9]+(-[a-z0-9]+)*\\z").WithMessage("Usa minúsculas, números y guiones.")
            .MaximumLength(SlugGenerator.MaxLength)
            .Must(slug => !reserved.Contains(slug)).WithMessage("Ese slug está reservado.")
            .When(x => x.Slug is not null);
        RuleFor(x => x.BusinessType).NotNull().IsInEnum();
        RuleFor(x => x.OwnerEmail).NotEmpty().EmailAddress().MaximumLength(254);
    }
}
