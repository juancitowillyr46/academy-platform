namespace AcademyPlatform.Modules.People.Persistence;

/// <summary>Finding people by document, which is saved in upper case.</summary>
internal static class PersonQueries
{
    public static IQueryable<Person> WithDocument(this IQueryable<Person> people, DocumentType? type, string number)
    {
        string normalized = NormalizeDocument(number);
        return people.Where(p => p.DocumentType == type && p.DocumentNumber == normalized);
    }

    public static string NormalizeDocument(string number) => number.ToUpperInvariant();
}
