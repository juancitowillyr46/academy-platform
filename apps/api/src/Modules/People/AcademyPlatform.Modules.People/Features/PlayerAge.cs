namespace AcademyPlatform.Modules.People.Features;

/// <summary>Completed years on a date: the academy's today (HU-02.15). Born on 29 February: a year older on 1 March in common years, like PostgreSQL age().</summary>
internal static class PlayerAge
{
    public static int? On(DateOnly? birthDate, DateOnly today)
    {
        if (birthDate is not { } birth)
        {
            return null;
        }

        int age = today.Year - birth.Year;
        return birth > today.AddYears(-age) ? age - 1 : age;
    }
}
