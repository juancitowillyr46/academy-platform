namespace AcademyPlatform.Shared.Kernel.Results;

/// <summary><c>Field</c>: the request field (camelCase) of a rule that needs stored data; it goes to <c>errors</c>.</summary>
public sealed record Error(string Code, string Title, string Detail, int Status, string? Field = null);
