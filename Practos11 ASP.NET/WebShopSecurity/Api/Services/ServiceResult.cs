namespace WebShopApi.Services;

public enum ServiceErrorKind
{
    Unauthorized,
    NotFound,
    Validation,
    Conflict
}

public sealed record ServiceError(ServiceErrorKind Kind, string Message);

public sealed record ServiceResult<T>(T? Value, ServiceError? Error)
{
    public bool IsSuccess => Error is null;

    public static ServiceResult<T> Success(T value) => new(value, null);

    public static ServiceResult<T> Failure(ServiceError error) => new(default, error);
}

public sealed record PageResult<T>(IReadOnlyList<T> Items, int TotalCount);
