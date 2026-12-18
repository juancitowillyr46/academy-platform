using System.Data.Common;
using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.People.Features.RevokeConsent;

public sealed class RevokeConsentHandler(AppDbContext db)
{
    private const string AlreadyRevokedByGuardDataConsentTrigger = "AP004";

    private static readonly Error NotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El recurso solicitado no existe.", StatusCodes.Status404NotFound);

    public async Task<Result<RevokeConsentResponse>> Handle(Guid consentId, CancellationToken ct)
    {
        DataConsent? consent = await FindAsync(consentId, ct);
        if (consent is null)
        {
            return NotFound;
        }

        if (consent.RevokedAt is null)
        {
            consent.RevokedAt = DateTimeOffset.UtcNow;
            try
            {
                await db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (ex is DbUpdateConcurrencyException || ex.InnerException is DbException { SqlState: AlreadyRevokedByGuardDataConsentTrigger })
            {
                consent = await RevokedByAnotherRequestAsync(consentId, ct);
            }
        }

        return new RevokeConsentResponse(consent.Id, consent.RevokedAt!.Value);
    }

    private async Task<DataConsent> RevokedByAnotherRequestAsync(Guid id, CancellationToken ct)
    {
        db.ChangeTracker.Clear();
        return (await FindAsync(id, ct))!;
    }

    private Task<DataConsent?> FindAsync(Guid id, CancellationToken ct) => db.Set<DataConsent>().SingleOrDefaultAsync(c => c.Id == id, ct);
}
