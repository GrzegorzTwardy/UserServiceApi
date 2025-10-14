namespace NoMusicAppApi.Controllers;

public class ApiResponse<T>
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }

    public ApiResponse(bool isSuccess, string msg, T? data)
    {
        IsSuccess = isSuccess;
        Message = msg;
        Data = data;
    }

    public static ApiResponse<T> Success(T data, string msg)
    {
        return new(true, msg, data);
    }

    public static ApiResponse<T> Failure(string msg)
    {
        return new(false, msg, default);
    }
}
