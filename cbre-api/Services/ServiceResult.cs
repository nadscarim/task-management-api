namespace cbre_api.Services;

public enum ServiceErrorType
{
    None,
    ValidationFailed,
    Unauthorized,
    NotFound,
    Conflict,
    Validation
}

public class ServiceResult<T>
{
    public bool Succeeded { get; }
    public T? Data { get; }
    public IEnumerable<string> Errors { get; }
    public ServiceErrorType ErrorType { get; }

    private ServiceResult(bool succeeded, T? data, IEnumerable<string> errors, ServiceErrorType errorType)
    {
        Succeeded = succeeded;
        Data = data;
        Errors = errors;
        ErrorType = errorType;
    }

    public static ServiceResult<T> Success(T data) =>
        new(true, data, Array.Empty<string>(), ServiceErrorType.None);

    public static ServiceResult<T> Fail(ServiceErrorType errorType, params string[] errors) =>
        new(false, default, errors, errorType);
}