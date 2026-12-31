using RaizesNordeste.Domain.Errors;

namespace RaizesNordeste.Domain.Results;

public sealed class Result
{
    public bool IsSuccess => Error is null;
    public bool IsFailure => !IsSuccess;

    public Error? Error { get; }

    private Result(Error? error)
    {
        Error = error;
    }

    public static Result Success()
    {
        return new Result(null);
    }

    public static Result Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new Result(error);
    }
}

public sealed class Result<T>
{
    private readonly T? _value;

    public bool IsSuccess => Error is null;
    public bool IsFailure => !IsSuccess;

    public Error? Error { get; }

    public T Value => IsSuccess ? _value! : throw new InvalidOperationException("Cannot access the value of a failed result.");

    private Result(T? value, Error? error)
    {
        if (error is null && value is null)
            throw new ArgumentNullException(nameof(value));

        _value = value;
        Error = error;
    }

    public static Result<T> Success(T value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return new Result<T>(value, null);
    }

    public static Result<T> Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        return new Result<T>(default, error);
    }
}