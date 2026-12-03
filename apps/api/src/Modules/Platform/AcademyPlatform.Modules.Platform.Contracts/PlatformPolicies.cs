namespace AcademyPlatform.Modules.Platform.Contracts;

/// <summary>Políticas de autorización que otros módulos aplican a sus endpoints de plataforma.</summary>
public static class PlatformPolicies
{
    /// <summary>El usuario está en <c>platform_admins</c>; si no, 403 <c>INSUFFICIENT_ROLE</c> (401 sin sesión), antes de leer el cuerpo.</summary>
    public const string PlatformAdmin = "PlatformAdmin";
}
