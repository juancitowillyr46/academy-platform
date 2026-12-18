using AcademyPlatform.Modules.Billing.Domain;
using AcademyPlatform.Modules.Billing.Features;

namespace AcademyPlatform.UnitTests.Billing;

/// <summary>HU-05.08, criterion 7: the receipt writes values, dates, numbers and amounts in words like the app.</summary>
public sealed class ReceiptTextTests
{
    private static readonly TimeZoneInfo Bogota = TimeZoneInfo.FindSystemTimeZoneById("America/Bogota");

    [Fact]
    public void Values_are_written_like_the_app()
    {
        DateTimeOffset evening = new(2026, 12, 6, 0, 10, 0, TimeSpan.Zero);

        Assert.Equal("$ 100.000", ReceiptText.Money(100000m));
        Assert.Equal("$ 0", ReceiptText.Money(0m));
        Assert.Equal("05/12/2026, 7:10 p. m.", ReceiptText.DayWithTime(new DateOnly(2026, 12, 5), evening, Bogota));
        Assert.Equal("05/12/2026", ReceiptText.Day(evening, Bogota));
        Assert.Equal("RC-000124", PaymentResponse.ReceiptCodeOf(124));
        Assert.Equal("310 123 4567", ReceiptText.Phone("+573101234567"));
        Assert.Equal("+14155550100", ReceiptText.Phone("+14155550100"));
    }

    [Theory]
    [InlineData(100000, "CIEN MIL PESOS M/CTE")]
    [InlineData(1250500, "UN MILLÓN DOSCIENTOS CINCUENTA MIL QUINIENTOS PESOS M/CTE")]
    [InlineData(1, "UN PESO M/CTE")]
    [InlineData(1000, "MIL PESOS M/CTE")]
    [InlineData(21031, "VEINTIÚN MIL TREINTA Y UN PESOS M/CTE")]
    [InlineData(2000000, "DOS MILLONES DE PESOS M/CTE")]
    [InlineData(999999999, "NOVECIENTOS NOVENTA Y NUEVE MILLONES NOVECIENTOS NOVENTA Y NUEVE MIL NOVECIENTOS NOVENTA Y NUEVE PESOS M/CTE")]
    public void The_amount_is_written_in_words(int amount, string expected) =>
        Assert.Equal(expected, AmountInWords.Of(amount));
}
