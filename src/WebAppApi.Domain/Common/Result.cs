namespace WebAppApi.Domain.Common;

public sealed class Result<T>
{
    public T? Data { get; }

    public string Message { get; }

    public bool IsSuccess { get; }

    private Result(T? data, string message, bool isSuccess)
    {
        Data = data;
        Message = message;
        IsSuccess = isSuccess;
    }

    public static Result<T> Success(T? data, string message = "Operation completed successfully")
        => new(data, message, true);

    public static Result<T> Failure(string message, T? data = default)
        => new(data, message, false);
}

public sealed class Result
{
    public string Message { get; }

    public bool IsSuccess { get; }

    private Result(string message, bool isSuccess)
    {
        Message = message;
        IsSuccess = isSuccess;
    }

    public static Result Success(string message = "Operation completed successfully")
        => new(message, true);

    public static Result Failure(string message)
        => new(message, false);
}
