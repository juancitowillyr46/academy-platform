using AcademyPlatform.Modules.Billing.Domain;
using AcademyPlatform.Modules.Billing.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.Billing.Features;

internal static class EnrollmentWriter
{
    private const int MaxDaysAhead = 60;

    public static bool IsEmpty(this IChargeChoice choice) => choice.PackageId is null && choice.Items is not { Count: > 0 };

    /// <summary>From the first day of the month until 60 days ahead, in the academy's time zone.</summary>
    public static Error? CheckStartDate(DateOnly startDate, DateOnly today) =>
        startDate < new DateOnly(today.Year, today.Month, 1) || startDate > today.AddDays(MaxDaysAhead)
            ? EnrollmentErrors.Invalid("startDate", "La fecha va desde el día 1 de este mes hasta 60 días después de hoy.")
            : null;

    /// <summary>Adds the items and charges of the choice to the enrollment, or returns why it cannot. Nothing is saved.</summary>
    public static async Task<Error?> AddChargesAsync(this AppDbContext db, Enrollment enrollment, IChargeChoice choice, Guid guardianId, DateOnly today, CancellationToken ct)
    {
        List<PlanLine> lines;
        string? packageName = null;
        if (choice.PackageId is { } packageId)
        {
            EnrollmentPackage? package = await db.Set<EnrollmentPackage>().SingleOrDefaultAsync(p => p.Id == packageId, ct);
            if (package is null)
            {
                return EnrollmentErrors.PackageNotFound;
            }

            if (!await db.Set<EnrollmentPackage>().AvailableOn(db, today).AnyAsync(p => p.Id == packageId, ct))
            {
                return EnrollmentErrors.PackageNotAvailable;
            }

            packageName = package.Name;
            var rows = await (
                from item in db.Set<PackageItem>()
                join concept in db.Set<BillingConcept>() on item.ConceptId equals concept.Id
                where item.PackageId == packageId
                orderby SearchText.Normalize(concept.Name), concept.Id
                select new { item, concept }).ToListAsync(ct);
            lines = [.. rows.Select(r => new PlanLine(
                r.concept.Id, r.concept.Name, r.concept.BillingPeriod, r.concept.DefaultPrice, r.item.Price, r.item.PromoMonths, r.item.Quantity))];
        }
        else
        {
            Guid[] ids = [.. choice.Items!.Select(i => i.ConceptId!.Value)]; // the validator requires it
            Dictionary<Guid, BillingConcept> concepts = await db.Set<BillingConcept>()
                .Where(c => ids.Contains(c.Id) && c.IsActive)
                .ToDictionaryAsync(c => c.Id, ct);
            int missing = Array.FindIndex(ids, id => !concepts.ContainsKey(id));
            if (missing >= 0)
            {
                return EnrollmentErrors.Invalid($"items[{missing}].conceptId", "El concepto no existe o está desactivado.");
            }

            lines = [.. ids.Select(id => concepts[id]).Select(c => new PlanLine(c.Id, c.Name, c.BillingPeriod, c.DefaultPrice, null, null, 1))];
        }

        if (EnrollmentPlan.Build(lines, enrollment.StartDate, today, packageName) is not { } plan)
        {
            return EnrollmentErrors.Invalid(choice.PackageId is null ? "items" : "packageId", "El valor de un cobro es demasiado grande.");
        }

        foreach (PlannedCharge planned in plan)
        {
            Guid? itemId = null;
            if (planned.Recurring is { } terms)
            {
                itemId = Guid.CreateVersion7();
                db.Add(new EnrollmentItem
                {
                    Id = itemId.Value,
                    EnrollmentId = enrollment.Id,
                    ConceptId = planned.ConceptId,
                    Price = terms.Price,
                    RegularPrice = terms.RegularPrice,
                    PromoUntilPeriod = terms.PromoUntilPeriod,
                    DiscountReason = terms.DiscountReason,
                    StartPeriod = terms.StartPeriod,
                });
            }

            db.Add(new Charge
            {
                Id = Guid.CreateVersion7(),
                EnrollmentId = enrollment.Id,
                EnrollmentItemId = itemId,
                PlayerId = enrollment.PlayerId,
                ConceptId = planned.ConceptId,
                ResponsibleGuardianId = guardianId,
                Description = planned.Description,
                Period = planned.Period,
                Amount = planned.Amount,
                DueDate = planned.DueDate,
                Status = planned.Amount == 0 ? ChargeStatus.Paid : ChargeStatus.Pending,
            });
        }

        return null;
    }
}
