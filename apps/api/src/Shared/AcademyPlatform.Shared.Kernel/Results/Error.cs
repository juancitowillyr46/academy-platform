namespace AcademyPlatform.Shared.Kernel.Results;

/// <summary>Expected business error. <paramref name="Code"/> is UPPER_SNAKE and <paramref name="Status"/> the HTTP status code.</summary>
public sealed record Error(string Code, string Title, string Detail, int Status);
