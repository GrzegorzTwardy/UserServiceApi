namespace NoMusicAppApi.Services;

public class ServiceResult<T>
{
    public bool IsSuccess { get; } = true;
    public string? ErrorMessage { get; } = "An error has occured.";
    public T? Data { get; }

    public ServiceResult(bool isSuccess, string? errorMsg, T? data)
    {
        IsSuccess = isSuccess;
        ErrorMessage = errorMsg;
        Data = data;
    }

    public static ServiceResult<T> Success(T data)
    {
        return new(true, null, data);
    }

    public static ServiceResult<T> Failure(string errorMsg)
    {
        return new(false, errorMsg, default); // default <= 0 if int, null if str, false if bool, etc.
    }
}
