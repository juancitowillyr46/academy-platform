using System.Net.Sockets;
using AcademyPlatform.Shared.Contracts;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace AcademyPlatform.Providers.Email;

/// <summary>SMTP adapter: Mailpit locally, any SMTP provider elsewhere.</summary>
public sealed class SmtpEmailSender(IOptions<EmailOptions> options) : IEmailSender
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    public async Task SendAsync(EmailMessage message, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(message);
        EmailOptions settings = options.Value;
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(Timeout);
        try
        {
            using MimeMessage mime = Build(message, settings.From);
            using var client = new SmtpClient();
            await client.ConnectAsync(settings.Host, settings.Port, SocketOptions(settings.Security), timeout.Token);
            if (!string.IsNullOrEmpty(settings.User))
            {
                await client.AuthenticateAsync(settings.User, settings.Password ?? string.Empty, timeout.Token);
            }

            await client.SendAsync(mime, timeout.Token);
        }
        catch (OperationCanceledException ex) when (!ct.IsCancellationRequested)
        {
            throw new EmailDeliveryException("The mail server took too long.", ex);
        }
        catch (Exception ex) when (ex is SocketException or IOException or TimeoutException or CommandException or ProtocolException
            or AuthenticationException or SslHandshakeException or NotSupportedException or ParseException)
        {
            throw new EmailDeliveryException("The email could not be sent.", ex);
        }
    }

    private static MimeMessage Build(EmailMessage message, string from)
    {
        var mime = new MimeMessage { Subject = message.Subject, Body = new TextPart("plain") { Text = message.Text } };
        mime.From.Add(MailboxAddress.Parse(from));
        mime.To.Add(MailboxAddress.Parse(message.To));
        return mime;
    }

    private static SecureSocketOptions SocketOptions(EmailSecurity security) => security switch
    {
        EmailSecurity.None => SecureSocketOptions.None,
        EmailSecurity.SslOnConnect => SecureSocketOptions.SslOnConnect,
        _ => SecureSocketOptions.StartTls,
    };
}
