namespace AcademyPlatform.Shared.Kernel.Results;

/// <summary>Result of a business rule without a value: success or <see cref="Error"/>.</summary>
public readonly record struct Result
{
    private readonly Error? _error;

    private Result(Error? error) => _error = error;

    public bool IsSuccess => _error is null;

    public Error Error => _error ?? throw new InvalidOperationException("The result is a success and has no error.");

    public static Result Success() => new(null);

    public static Result Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new Result(error);
    }

    public static implicit operator Result(Error error) => Failure(error);
}
