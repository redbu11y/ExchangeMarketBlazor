namespace ExchangeMarket.Web.Client.Services;

public record ApiError(int Status, string Message);

public class ApiResult
{
    public ApiError? Error { get; set; }
    public bool IsSuccess => Error is null;
    public static ApiResult Success() => new();
    public static ApiResult Failure(ApiError error) => new() { Error = error };
}

public class ApiResult<T>: ApiResult
{
    public T? Value { get; init; }
    public static ApiResult<T> Success(T value) => new() { Value = value };
    public new static ApiResult<T> Failure(ApiError error) => new() { Error = error };
}