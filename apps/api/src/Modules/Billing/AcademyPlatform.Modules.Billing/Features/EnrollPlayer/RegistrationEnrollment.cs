using AcademyPlatform.Modules.Billing.Contracts;
using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using FluentValidation;
using FluentValidation.Results;

namespace AcademyPlatform.Modules.Billing.Features.EnrollPlayer;

internal sealed class RegistrationEnrollment(AppDbContext db, EnrollPlayerHandler handler, IValidator<EnrollPlayerRequest> validator) : IEnrollPlayer
{
    private const short DefaultBillingDay = 5;

    public async Task<Result<Guid>> EnrollAsync(Guid playerId, EnrollmentChoice? choice, DateOnly joinedAt, DateOnly today, CancellationToken ct)
    {
        if (choice is null)
        {
            return await EnrollWithoutChargesFromAnyPastDateAsync(playerId, joinedAt, ct);
        }

        var request = new EnrollPlayerRequest(
            playerId, choice.PackageId, choice.ConceptIds?.Select(id => new ChosenConceptRequest(id)).ToList(), choice.BillingDay, choice.StartDate);
        ValidationResult validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            ValidationFailure first = validation.Errors[0];
            return EnrollmentErrors.Invalid(char.ToLowerInvariant(first.PropertyName[0]) + first.PropertyName[1..], first.ErrorMessage);
        }

        Result<Enrollment> enrolled = await handler.EnrollInCallerTransactionAsync(request, today, ct);
        return enrolled.IsSuccess ? enrolled.Value.Id : enrolled.Error;
    }

    private async Task<Guid> EnrollWithoutChargesFromAnyPastDateAsync(Guid playerId, DateOnly joinedAt, CancellationToken ct)
    {
        var enrollment = new Enrollment { Id = Guid.CreateVersion7(), PlayerId = playerId, BillingDay = DefaultBillingDay, StartDate = joinedAt };
        db.Add(enrollment);
        await db.SaveChangesAsync(ct);
        return enrollment.Id;
    }
}
