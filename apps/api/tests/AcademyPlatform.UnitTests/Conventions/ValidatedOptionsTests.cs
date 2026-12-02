using System.ComponentModel.DataAnnotations;
using AcademyPlatform.Shared.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace AcademyPlatform.UnitTests.Conventions;

public sealed class SampleOptions
{
    [Required]
    public string? ConnectionString { get; set; }
}

public class ValidatedOptionsTests
{
    [Fact]
    public async Task Startup_fails_naming_the_missing_section()
    {
        HostApplicationBuilder builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
        builder.Services.AddValidatedOptions<SampleOptions>("Database");
        using IHost host = builder.Build();

        var error = await Assert.ThrowsAsync<OptionsValidationException>(() => host.StartAsync());

        Assert.Contains("'Database'", error.Message, StringComparison.Ordinal);
        Assert.Contains("ConnectionString", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Startup_succeeds_when_the_section_is_present()
    {
        HostApplicationBuilder builder = Host.CreateEmptyApplicationBuilder(new HostApplicationBuilderSettings());
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["Database:ConnectionString"] = "Host=x" });
        builder.Services.AddValidatedOptions<SampleOptions>("Database");
        using IHost host = builder.Build();

        await host.StartAsync();

        Assert.Equal("Host=x", host.Services.GetRequiredService<IOptions<SampleOptions>>().Value.ConnectionString);
        await host.StopAsync();
    }
}
