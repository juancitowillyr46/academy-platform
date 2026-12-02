namespace AcademyPlatform.Shared.Kernel.Results;

/// <summary>Resultado de una regla de negocio con valor: éxito con <typeparamref name="T"/> o <see cref="Error"/>.</summary>
public readonly record struct Result<T>
{
    private readonly T? _value;
    private readonly Error? _error;

    private Result(T? value, Error? error)
    {
        _value = value;
        _error = error;
    }

    public bool IsSuccess => _error is null;

    public T Value => _error is null ? _value! : throw new InvalidOperationException("El resultado es un error y no tiene valor.");

    public Error Error => _error ?? throw new InvalidOperationException("El resultado es exitoso y no tiene error.");

    public static Result<T> Success(T value) => new(value, null);

    public static Result<T> Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new Result<T>(default, error);
    }

    public static implicit operator Result<T>(T value) => Success(value);

    public static implicit operator Result<T>(Error error) => Failure(error);
}
