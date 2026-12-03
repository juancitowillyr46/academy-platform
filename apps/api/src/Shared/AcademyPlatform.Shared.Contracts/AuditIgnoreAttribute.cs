namespace AcademyPlatform.Shared.Contracts;

/// <summary>Sensitive column (hashes, credential references): the audit interceptor does not copy it to the before/after of <c>audit_logs</c>.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class AuditIgnoreAttribute : Attribute;
