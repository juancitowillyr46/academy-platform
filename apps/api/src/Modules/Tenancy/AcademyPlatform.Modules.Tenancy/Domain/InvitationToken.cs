using System.Buffers.Text;
using System.Security.Cryptography;
using System.Text;

namespace AcademyPlatform.Modules.Tenancy.Domain;

/// <summary>Invitation secret: the value goes only in the email; the database stores the hash (SHA-256 of the text, lowercase hex).</summary>
internal sealed record InvitationToken(string Value, string Hash)
{
    public static InvitationToken Create()
    {
        string value = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));
        return new InvitationToken(value, HashOf(value));
    }

    public static string HashOf(string value) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(value)));

    public override string ToString() => TextWithoutSecret();

    private static string TextWithoutSecret() => nameof(InvitationToken);
}
