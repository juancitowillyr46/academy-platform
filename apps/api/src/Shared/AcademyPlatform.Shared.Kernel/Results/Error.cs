namespace AcademyPlatform.Shared.Kernel.Results;

/// <summary>Expected business error. <c>Code</c> is UPPER_SNAKE and <c>Status</c> the HTTP status code. <c>Field</c> (camelCase, optional) names the request field of a rule that needs stored data (HU-02.19); it goes to <c>errors</c>.</summary>
public sealed record Error(string Code, string Title, string Detail, int Status, string? Field = null);
