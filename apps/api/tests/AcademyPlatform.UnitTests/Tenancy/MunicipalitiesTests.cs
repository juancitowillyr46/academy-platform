using System.Text.RegularExpressions;
using AcademyPlatform.Modules.Tenancy.Domain;
using AcademyPlatform.Modules.Tenancy.Features.SaveLegalProfile;
using AcademyPlatform.Modules.Tenancy.Persistence;

namespace AcademyPlatform.UnitTests.Tenancy;

/// <summary>HU-05.08, criterion 7: the names of the DANE codes, and what depends on them.</summary>
public sealed partial class MunicipalitiesTests
{
    [GeneratedRegex("""^\s*\["(?<code>\d{5})", "(?<name>[^"]+)",""", RegexOptions.Multiline)]
    private static partial Regex MobileRow();

    [Fact]
    public void The_list_is_the_one_of_the_mobile_app()
    {
        string mobile = File.ReadAllText(Path.Combine(RepositoryRoot(), "packages/domain/src/municipalities/divipola.ts"));

        Assert.Equal(
            MobileRow().Matches(mobile).Select(m => (m.Groups["code"].Value, (string?)m.Groups["name"].Value)),
            Municipalities.Codes.Order(StringComparer.Ordinal).Select(code => (code, Municipalities.NameOf(code))));
        Assert.Equal("Pereira", Municipalities.NameOf("66001"));
    }

    [Theory]
    [InlineData("66001", true)]
    [InlineData("99999", false)]
    public void The_legal_profile_needs_a_code_that_exists(string cityCode, bool valid)
    {
        var request = new SaveLegalProfileRequest("Club Uno", TaxIdType.Nit, "900000001", "2", TaxRegime.NotVatResponsible, "Cra 1", cityCode, null, "a@club.test");

        Assert.Equal(valid, new SaveLegalProfileValidator().Validate(request).IsValid);
    }

    [Theory]
    [InlineData(TaxIdType.Nit, "901234567", "7", "NIT 901.234.567-7")]
    [InlineData(TaxIdType.Cc, "10203040", null, "CC 10.203.040")]
    public void The_tax_id_is_written_with_dots(TaxIdType type, string number, string? checkDigit, string expected) =>
        Assert.Equal(expected, TaxIdText.Of(type, number, checkDigit));

    private static string RepositoryRoot()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "pnpm-workspace.yaml")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("The repository root was not found.");
    }
}
