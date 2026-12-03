using System.ComponentModel.DataAnnotations;

namespace AcademyPlatform.Providers.Email;

public enum EmailSecurity { StartTls, SslOnConnect, None }

/// <summary><c>Email</c> section (SMTP). The password goes in User Secrets or environment variables.</summary>
public sealed class EmailOptions
{
    public const string SectionName = "Email";

    [Required]
    public string Host { get; set; } = string.Empty;

    [Range(1, 65535)]
    public int Port { get; set; }

    /// <summary><c>None</c> is for local Mailpit only.</summary>
    public EmailSecurity Security { get; set; } = EmailSecurity.StartTls;

    public string? User { get; set; }

    public string? Password { get; set; }

    [Required, EmailAddress]
    public string From { get; set; } = string.Empty;
}
