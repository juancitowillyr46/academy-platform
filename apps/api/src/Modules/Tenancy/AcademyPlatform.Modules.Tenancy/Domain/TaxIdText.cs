using System.Text.RegularExpressions;
using AcademyPlatform.Modules.Tenancy.Persistence;
using AcademyPlatform.Shared.Infrastructure.Persistence;

namespace AcademyPlatform.Modules.Tenancy.Domain;

public static partial class TaxIdText
{
    [GeneratedRegex(@"(?<=\d)(?=(\d{3})+$)")]
    private static partial Regex ThousandsGap();

    public static string Of(TaxIdType type, string number, string? checkDigit)
    {
        string text = $"{UpperSnake.ToCode(type.ToString())} {ThousandsGap().Replace(number, ".")}";
        return checkDigit is null ? text : $"{text}-{checkDigit}";
    }
}
