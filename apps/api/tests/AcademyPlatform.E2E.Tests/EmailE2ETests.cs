using System.Net.Http.Json;
using System.Text.Json;
using AcademyPlatform.Providers.Email;
using AcademyPlatform.Shared.Contracts;
using Microsoft.Extensions.Options;

namespace AcademyPlatform.E2E.Tests;

/// <summary>Requires local Supabase running (Mailpit: SMTP 54325, API 54324).</summary>
[Trait("Category", "E2E")]
public sealed class EmailE2ETests
{
    // [E2E] HU-01.03, criterion 9.
    [Fact]
    public async Task Email_reaches_mailpit()
    {
        string to = $"{Guid.NewGuid():N}@e2e.test";

        await Sender(54325).SendAsync(new EmailMessage(to, "Invitación", "Únete aquí"), CancellationToken.None);

        using var mailpit = new HttpClient { BaseAddress = new Uri("http://127.0.0.1:54324") };
        JsonElement found = await mailpit.GetFromJsonAsync<JsonElement>($"/api/v1/search?query=to:{to}");
        JsonElement message = Assert.Single(found.GetProperty("messages").EnumerateArray());
        Assert.Equal("Invitación", message.GetProperty("Subject").GetString());
        JsonElement full = await mailpit.GetFromJsonAsync<JsonElement>($"/api/v1/message/{message.GetProperty("ID").GetString()}");
        Assert.Contains("Únete aquí", full.GetProperty("Text").GetString(), StringComparison.Ordinal);
    }

    // HU-01.03, criterion 6: the adapter turns a connection error into the port's exception.
    [Fact]
    public async Task Unreachable_server_is_a_delivery_failure() =>
        await Assert.ThrowsAsync<EmailDeliveryException>(() => Sender(1).SendAsync(new EmailMessage("a@e2e.test", "x", "x"), CancellationToken.None));

    private static SmtpEmailSender Sender(int port) =>
        new(Options.Create(new EmailOptions { Host = "127.0.0.1", Port = port, Security = EmailSecurity.None, From = "no-reply@academy.test" }));
}
