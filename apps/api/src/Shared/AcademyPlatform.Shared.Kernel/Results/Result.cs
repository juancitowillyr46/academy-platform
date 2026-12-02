namespace AcademyPlatform.Shared.Kernel.Results;

/// <summary>Resultado de una regla de negocio sin valor: éxito o <see cref="Error"/>.</summary>
public readonly record struct Result
{
    private readonly Error? _error;

    private Result(Error? error) => _error = error;

    public bool IsSuccess => _error is null;

    public Error Error => _error ?? throw new InvalidOperationException("El resultado es exitoso y no tiene error.");

    public static Result Success() => new(null);

    public static Result Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new Result(error);
    }

    public static implicit operator Result(Error error) => Failure(error);
}
