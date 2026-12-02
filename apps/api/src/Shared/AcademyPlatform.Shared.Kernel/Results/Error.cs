namespace AcademyPlatform.Shared.Kernel.Results;

/// <summary>Error de negocio esperado. <paramref name="Code"/> es UPPER_SNAKE y <paramref name="Status"/> el código HTTP.</summary>
public sealed record Error(string Code, string Title, string Detail, int Status);
