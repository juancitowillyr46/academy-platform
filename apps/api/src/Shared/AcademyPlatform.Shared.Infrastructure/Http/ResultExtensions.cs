using AcademyPlatform.Shared.Kernel.Results;
using Microsoft.AspNetCore.Http;

namespace AcademyPlatform.Shared.Infrastructure.Http;

public static class ResultExtensions
{
    /// <summary>The only place that turns an <see cref="Error"/> into Problem Details.</summary>
    public static IResult ToProblem(this Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return new ProblemResult(error.Status, error.Code, error.Title, error.Detail, error.Field is null ? null : new Dictionary<string, string[]> { [error.Field] = [error.Detail] });
    }

    public static IResult ToOk<T>(this Result<T> result) =>
        result.IsSuccess ? Results.Ok(result.Value) : result.Error.ToProblem();

    public static IResult ToCreated<T>(this Result<T> result, Func<T, string> location)
    {
        ArgumentNullException.ThrowIfNull(location);
        return result.IsSuccess ? Results.Created(location(result.Value), result.Value) : result.Error.ToProblem();
    }

    public static IResult ToNoContent(this Result result) =>
        result.IsSuccess ? Results.NoContent() : result.Error.ToProblem();
}
