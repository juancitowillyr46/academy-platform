namespace AcademyPlatform.Shared.Contracts;

/// <summary>Columna sensible (hashes, referencias a credenciales): el interceptor de auditoría no la copia al antes/después de <c>audit_logs</c>.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class AuditIgnoreAttribute : Attribute;
