using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.People.Features.CheckPlayerDocument;

public sealed class CheckPlayerDocumentHandler(AppDbContext db)
{
    public async Task<Result<CheckPlayerDocumentResponse>> Handle(CheckPlayerDocumentRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        DocumentType type = PersonQueries.TypeByCode[request.DocumentType!];
        string number = PersonQueries.NormalizeDocument(request.DocumentNumber!.Trim());
        List<DocumentType?> typesWithThatNumber = await db.Set<Person>().AsNoTracking()
            .Where(p => p.Id != request.ExceptPlayerId && p.DocumentNumber == number
                && db.Set<Player>().Any(player => player.PersonId == p.Id))
            .OrderBy(p => p.DocumentType)
            .Select(p => p.DocumentType)
            .ToListAsync(ct);
        bool inUse = typesWithThatNumber.Contains(type);
        return new CheckPlayerDocumentResponse(inUse, inUse ? null : typesWithThatNumber.FirstOrDefault());
    }
}
