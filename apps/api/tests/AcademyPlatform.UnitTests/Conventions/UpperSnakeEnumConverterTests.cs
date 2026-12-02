using AcademyPlatform.Shared.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AcademyPlatform.UnitTests.Conventions;

public enum SampleStatus
{
    Active,
    PastDue,
    NotApplicableYet,
}

public sealed class SampleRow
{
    public int Id { get; set; }

    public SampleStatus Status { get; set; }

    public SampleStatus? OptionalStatus { get; set; }
}

public sealed class SampleContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
        optionsBuilder.UseNpgsql("Host=localhost;Database=unused");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SampleRow>().HasKey(r => r.Id);
        modelBuilder.ApplyUpperSnakeEnums();
    }
}

public class UpperSnakeEnumConverterTests
{
    [Theory]
    [InlineData(SampleStatus.Active, "ACTIVE")]
    [InlineData(SampleStatus.PastDue, "PAST_DUE")]
    [InlineData(SampleStatus.NotApplicableYet, "NOT_APPLICABLE_YET")]
    public void Converts_both_ways(SampleStatus value, string code)
    {
        var converter = new UpperSnakeEnumConverter<SampleStatus>();

        Assert.Equal(code, converter.ConvertToProvider(value));
        Assert.Equal(value, converter.ConvertFromProvider(code));
    }

    [Fact]
    public void Unknown_value_gives_a_clear_error()
    {
        var converter = new UpperSnakeEnumConverter<SampleStatus>();

        var fromProvider = Assert.Throws<InvalidOperationException>(() => converter.ConvertFromProvider("GONE"));
        Assert.Contains("GONE", fromProvider.Message, StringComparison.Ordinal);
        Assert.Contains(nameof(SampleStatus), fromProvider.Message, StringComparison.Ordinal);

        var toProvider = Assert.Throws<InvalidOperationException>(() => converter.ConvertToProvider((SampleStatus)99));
        Assert.Contains(nameof(SampleStatus), toProvider.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ApplyUpperSnakeEnums_converts_required_and_optional_enums()
    {
        using var context = new SampleContext();
        var entity = context.Model.FindEntityType(typeof(SampleRow))!;

        foreach (string name in new[] { nameof(SampleRow.Status), nameof(SampleRow.OptionalStatus) })
        {
            var converter = entity.FindProperty(name)!.GetTypeMapping().Converter;
            Assert.NotNull(converter);
            Assert.Equal(typeof(string), converter.ProviderClrType);
            Assert.Equal("PAST_DUE", converter.ConvertToProvider(SampleStatus.PastDue));
            Assert.Equal(SampleStatus.PastDue, converter.ConvertFromProvider("PAST_DUE"));
        }

        var optional = entity.FindProperty(nameof(SampleRow.OptionalStatus))!.GetTypeMapping().Converter!;
        Assert.Null(optional.ConvertToProvider(null));
        Assert.Null(optional.ConvertFromProvider(null));
    }
}
