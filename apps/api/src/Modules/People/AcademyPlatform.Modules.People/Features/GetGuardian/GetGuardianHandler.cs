using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Shared.Contracts;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.People.Features.GetGuardian;

public sealed class GetGuardianHandler(AppDbContext db, ITenantContext tenant)
{
    private static readonly Error NotFound = new("RESOURCE_NOT_FOUND", "No encontrado", "El acudiente no existe.", StatusCodes.Status404NotFound);

    public async Task<Result<GetGuardianResponse>> Handle(Guid guardianId, CancellationToken ct)
    {
        // The Tenant and SoftDelete filters leave out another academy's guardian and a deleted one (404).
        bool showPrivate = PrivateData.IsVisible(tenant);
        var guardian = await db.Set<Guardian>().Where(g => g.PersonId == guardianId)
            .Join(db.Set<Person>(), g => g.PersonId, n => n.Id, (g, n) => new
            {
                FullName = n.FirstName + " " + n.LastName,
                n.FirstName,
                n.LastName,
                DocumentType = showPrivate ? n.DocumentType : null,
                DocumentNumber = showPrivate ? n.DocumentNumber : null,
                Phone = showPrivate ? n.Phone : null,
                Email = showPrivate ? n.Email : null,
            })
            .SingleOrDefaultAsync(ct);
        if (guardian is null)
        {
            return NotFound;
        }

        List<GuardianPlayer> players = await db.Set<GuardianLink>().Where(l => l.GuardianId == guardianId)
            .Join(db.Set<Person>(), l => l.PlayerId, p => p.Id, (l, p) => new { Link = l, Person = p })
            .OrderBy(x => SearchText.Normalize(x.Person.LastName)).ThenBy(x => SearchText.Normalize(x.Person.FirstName)).ThenBy(x => x.Person.Id)
            .Select(x => new GuardianPlayer(x.Person.Id, x.Person.FirstName + " " + x.Person.LastName, x.Link.Relationship, x.Link.IsPrimary, x.Link.ReceivesNotifications))
            .ToListAsync(ct);

        return new GetGuardianResponse(guardianId, guardian.FullName, guardian.FirstName, guardian.LastName, guardian.DocumentType, guardian.DocumentNumber, guardian.Phone, guardian.Email, players);
    }
}
