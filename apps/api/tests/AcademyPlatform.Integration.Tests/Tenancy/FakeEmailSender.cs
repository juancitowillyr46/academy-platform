using AcademyPlatform.Shared.Contracts;

namespace AcademyPlatform.Integration.Tests.Tenancy;

/// <summary>Records the emails instead of sending them; it can fail or be slow.</summary>
internal sealed class FakeEmailSender : IEmailSender
{
    private readonly List<EmailMessage> _sent = [];

    public bool Fails { get; set; }

    public TimeSpan Delay { get; set; }

    public IReadOnlyList<EmailMessage> Sent => _sent;

    public async Task SendAsync(EmailMessage message, CancellationToken ct)
    {
        if (Fails)
        {
            throw new EmailDeliveryException("Fake failure.");
        }

        lock (_sent)
        {
            _sent.Add(message);
        }

        await Task.Delay(Delay, ct);
    }
}
