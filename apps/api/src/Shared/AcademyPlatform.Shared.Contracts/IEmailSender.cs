namespace AcademyPlatform.Shared.Contracts;

/// <summary>Email port: modules do not know the provider.</summary>
public interface IEmailSender
{
    /// <exception cref="EmailDeliveryException">The email could not be handed to the mail server.</exception>
    public Task SendAsync(EmailMessage message, CancellationToken ct);
}
