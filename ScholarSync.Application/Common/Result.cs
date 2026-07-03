namespace ScholarSync.Application.Common;

public class Result
{
    public bool IsSuccess { get; protected init; }
    public string? ErrorMessage { get; protected init; }
    public string ErrorCode { get; protected init; } = string.Empty;

    public static Result Success() => new() { IsSuccess = true };

    public static Result Failure(string message, string errorCode = Errors.ErrorCodes.GeneralError)
        => new() { IsSuccess = false, ErrorMessage = message, ErrorCode = errorCode };
}

public class Result<T> : Result
{
    public T? Data { get; private init; }

    public static Result<T> Success(T data) => new() { IsSuccess = true, Data = data };

    public new static Result<T> Failure(string message, string errorCode = Errors.ErrorCodes.GeneralError)
        => new() { IsSuccess = false, ErrorMessage = message, ErrorCode = errorCode };
}
