using AcademyPlatform.Modules.People.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.Modules.People.Features;

/// <summary>The text search shared by the player and guardian searches (HU-02.08, HU-02.14).</summary>
internal static class PersonSearch
{
    public const int MaxLength = 100;

    /// <summary>Over 100 characters or with control characters (PostgreSQL rejects NUL in text).</summary>
    public static bool IsInvalid(string? search) => search is not null && (search.Length > MaxLength || search.Any(char.IsControl));

    /// <summary>Every word in the full name, in any order; or the complete document, only for the roles that see it.</summary>
    public static IQueryable<Person> Matching(this IQueryable<Person> people, string? search, bool byDocument)
    {
        string[] words = search?.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries) ?? [];
        if (words.Length == 0)
        {
            return people;
        }

        IQueryable<Person> byName = people;
        foreach (string pattern in words.Select(SearchText.ContainsPattern))
        {
            byName = byName.Where(n => EF.Functions.Like(SearchText.Normalize(n.FirstName + " " + n.LastName), SearchText.Normalize(pattern), "\\"));
        }

        if (!byDocument)
        {
            return byName;
        }

        string document = PersonQueries.NormalizeDocument(search!.Trim());
        IQueryable<Guid> nameIds = byName.Select(n => n.Id);
        return people.Where(n => n.DocumentNumber == document || nameIds.Contains(n.Id));
    }
}
