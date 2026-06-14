namespace HU_M6.Application.Common;

public class Result
{
    public bool IsSuccess { get; protected set; }
    public string Message { get; protected set; } = string.Empty;

    public static Result Success(string message = "Operation completed.")
        => new() { IsSuccess = true, Message = message };

    public static Result Fail(string message)
        => new() { IsSuccess = false, Message = message };
}

public class Result<T> : Result
{
    public T? Data { get; private set; }

    public static Result<T> Success(T data, string message = "Operation completed.")
        => new() { IsSuccess = true, Message = message, Data = data };

    public static new Result<T> Fail(string message)
        => new() { IsSuccess = false, Message = message };
}
