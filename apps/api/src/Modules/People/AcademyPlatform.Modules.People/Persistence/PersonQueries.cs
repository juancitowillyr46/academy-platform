using AcademyPlatform.Shared.Infrastructure.Persistence;
using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;

namespace AcademyPlatform.Modules.People.Persistence;

/// <summary>A player in the charge of a guardian.</summary>
internal sealed record PlayerInCharge(Guid GuardianId, string FirstName, Relationship Relationship);

/// <summary>Reusable queries over people and their roles.</summary>
internal static class PersonQueries
{
    public static IQueryable<Person> WithDocument(this IQueryable<Person> people, DocumentType? type, string number)
    {
        string normalized = NormalizeDocument(number);
        return people.Where(p => p.DocumentType == type && p.DocumentNumber == normalized);
    }

    /// <summary>Other live guardians with this phone, under both tables' tenant and soft delete filters.</summary>
    public static IQueryable<Person> WithGuardianPhone(this IQueryable<Person> people, IQueryable<Guardian> guardians, string phone, Guid exceptPersonId) =>
        people.Where(p => p.Id != exceptPersonId && p.Phone == phone && guardians.Any(g => g.PersonId == p.Id));

    public static readonly Error GuardianPhoneTaken = new("GUARDIAN_PHONE_ALREADY_EXISTS", "Celular repetido", "Ese celular ya es de otro acudiente.", StatusCodes.Status409Conflict, "phone");

    public static string NormalizeDocument(string number) => number.ToUpperInvariant();

    /// <summary>The error of a document query without its two parts.</summary>
    public static readonly Error InvalidDocument = new("VALIDATION_ERROR", "Datos inválidos", "documentType y documentNumber van juntos, con un tipo conocido.", StatusCodes.Status400BadRequest, "documentType");

    /// <summary>Document types by the code the API receives.</summary>
    public static readonly IReadOnlyDictionary<string, DocumentType> TypeByCode =
        Enum.GetValues<DocumentType>().ToDictionary(t => UpperSnake.ToCode(t.ToString()), StringComparer.Ordinal);

    /// <summary>The players in the charge of these guardians, oldest first, with the tenant and soft delete filters of both tables.</summary>
    public static IQueryable<PlayerInCharge> PlayersInCharge(this IQueryable<GuardianLink> links, IQueryable<Person> people, Guid[] guardianIds) =>
        links.Where(l => guardianIds.Contains(l.GuardianId))
            .Join(people, l => l.PlayerId, p => p.Id, (l, p) => new { Link = l, Player = p })
            .OrderBy(x => x.Player.BirthDate).ThenBy(x => x.Player.FirstName).ThenBy(x => x.Player.Id)
            .Select(x => new PlayerInCharge(x.Link.GuardianId, x.Player.FirstName, x.Link.Relationship));
}
