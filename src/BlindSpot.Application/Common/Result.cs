namespace BlindSpot.Application.Common;

public sealed class Result<T>
{
    private readonly T? _value;

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public Error Error { get; }

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException(
            "A failed result does not contain a value.");

    private Result(
        bool isSuccess,
        T? value,
        Error error)
    {
        IsSuccess = isSuccess;
        _value = value;
        Error = error;
    }

    public static Result<T> Success(T value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return new Result<T>(
            true,
            value,
            Error.None);
    }

    public static Result<T> Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);

        if (error == Error.None)
        {
            throw new ArgumentException(
                "A failure must contain an error.",
                nameof(error));
        }

        return new Result<T>(
            false,
            default,
            error);
    }
}
