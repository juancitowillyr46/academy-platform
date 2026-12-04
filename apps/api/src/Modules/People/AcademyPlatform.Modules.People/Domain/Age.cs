namespace AcademyPlatform.Modules.People.Domain;

public static class Age
{
    private const int Adulthood = 18;

    public static bool IsAdult(DateOnly birthDate, DateOnly today) => birthDate.AddYears(Adulthood) <= today;
}
