using System.Globalization;

namespace AcademyPlatform.Modules.Billing.Domain;

/// <summary>Values, dates and phones as the app writes them. Fixed formats: the culture data of each system writes «p. m.» differently.</summary>
public static class ReceiptText
{
    private const string DayFormat = "dd/MM/yyyy";
    private const string ColombianPrefix = "+57";
    private const int ColombianPhoneLength = 13;

    private static readonly NumberFormatInfo Pesos = new() { NumberGroupSeparator = ".", NumberDecimalSeparator = "," };

    public static string Money(decimal amount) =>
        "$ " + amount.ToString(decimal.IsInteger(amount) ? "N0" : "N2", Pesos);

    public static string Day(DateTimeOffset instant, TimeZoneInfo zone) =>
        TimeZoneInfo.ConvertTime(instant, zone).ToString(DayFormat, CultureInfo.InvariantCulture);

    /// <summary>The chosen day with the time of another instant: a receipt shows when the payment was registered.</summary>
    public static string DayWithTime(DateOnly day, DateTimeOffset instant, TimeZoneInfo zone)
    {
        DateTimeOffset local = TimeZoneInfo.ConvertTime(instant, zone);
        string time = local.ToString("h:mm", CultureInfo.InvariantCulture);
        return $"{day.ToString(DayFormat, CultureInfo.InvariantCulture)}, {time} {(local.Hour < 12 ? "a. m." : "p. m.")}";
    }

    public static string Phone(string phone)
    {
        ArgumentNullException.ThrowIfNull(phone);
        return phone.StartsWith(ColombianPrefix, StringComparison.Ordinal) && phone.Length == ColombianPhoneLength
            ? $"{phone[3..6]} {phone[6..9]} {phone[9..]}"
            : phone;
    }
}
