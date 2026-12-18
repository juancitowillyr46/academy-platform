using AcademyPlatform.Shared.Contracts;

namespace AcademyPlatform.Modules.Tenancy.Domain;

internal static class InvitationEmail
{
    public const int ValidDays = 7;

    public static EmailMessage Build(string to, string tenantName, string acceptUrl, InvitationToken token)
    {
        string name = SafeForEmailHeader(tenantName);
        string link = $"{acceptUrl.TrimEnd('/')}/{token.Value}";
        return new EmailMessage(to, $"Invitación a {name}", $"""
            Hola:

            Te invitaron a unirte a {name}. Abre este enlace para aceptar:

            {link}

            El enlace vence en {ValidDays} días. Si no esperabas este correo, ignóralo.
            """);
    }

    private static string SafeForEmailHeader(string text) => string.Concat(text.Select(c => char.IsControl(c) ? ' ' : c));
}
