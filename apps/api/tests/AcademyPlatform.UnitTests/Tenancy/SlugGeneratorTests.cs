using AcademyPlatform.Modules.Tenancy.Domain;

namespace AcademyPlatform.UnitTests.Tenancy;

// [Unit] HU-01.01, criterion 5.
public class SlugGeneratorTests
{
    [Fact]
    public void Generates_the_slug_and_the_next_one_when_taken() =>
        Assert.Equal(
            ["academia-los-pumas-fc", "academia-los-pumas-fc-2", "academia-los-pumas-fc-3"],
            SlugGenerator.Candidates("Academia Los Pumas F.C.", []).Take(3));

    [Fact]
    public void Skips_reserved_slugs() =>
        Assert.Equal("admin-2", SlugGenerator.Candidates("Admin", ["admin"]).First());

    [Fact]
    public void Removes_accents_and_joins_hyphens() =>
        Assert.Equal("ninos-de-bogota", SlugGenerator.Candidates("  Niños -- de / Bogotá! ", []).First());

    [Fact]
    public void Keeps_40_characters_with_the_suffix_and_cuts_at_a_hyphen()
    {
        string[] slugs = [.. SlugGenerator.Candidates("Escuela Deportiva Nacional de Futbol Infantil", []).Take(2)];

        Assert.Equal(["escuela-deportiva-nacional-de-futbol", "escuela-deportiva-nacional-de-futbol-2"], slugs);
        Assert.All(SlugGenerator.Candidates(new string('a', 90), []).Take(12), s => Assert.True(s.Length <= 40));
    }

    [Fact]
    public void Name_without_letters_or_numbers_has_no_candidates() =>
        Assert.Empty(SlugGenerator.Candidates("¡¡ . !!", []));
}
