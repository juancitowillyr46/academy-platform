using AcademyPlatform.Modules.Tenancy.Domain;

namespace AcademyPlatform.UnitTests.Tenancy;

public class TaxIdCheckDigitTests
{
    // [Unit] HU-01.07, criterion 8.
    [Theory]
    [InlineData("800197268", '4')] // DIAN, a public NIT
    [InlineData("900000001", '2')]
    [InlineData("900000003", '7')]
    [InlineData("901234567", '7')]
    public void Check_digit_matches(string taxId, char expected) => Assert.Equal(expected, TaxIdCheckDigit.Compute(taxId));
}
