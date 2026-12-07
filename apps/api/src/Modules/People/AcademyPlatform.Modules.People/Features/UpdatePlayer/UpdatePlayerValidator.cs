using AcademyPlatform.Modules.Tenancy.Contracts;
using FluentValidation;

namespace AcademyPlatform.Modules.People.Features.UpdatePlayer;

public sealed class UpdatePlayerValidator : AbstractValidator<UpdatePlayerRequest>
{
    public UpdatePlayerValidator(IAcademyClock clock)
    {
        // At least one field (HU-02.19); without any, the error names the status, as before HU-02.19.
        RuleFor(x => x.Status).Cascade(CascadeMode.Stop)
            .NotNull().When(x => x.JoinedAt is null).WithMessage("Envía el estado o la fecha de ingreso.")
            .IsInEnum();
        RuleFor(x => x.JoinedAt)
            .MustAsync(async (date, ct) => date <= await clock.TodayAsync(ct)).WithMessage("La fecha de ingreso no puede ser futura.")
            .When(x => x.JoinedAt is not null);
    }
}
