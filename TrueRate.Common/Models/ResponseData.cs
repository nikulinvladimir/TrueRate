namespace TrueRate.Common.Models;
public record ResponseData<T>(
    bool Success,
    string? Message,
    T? Data)
{
    public static ResponseData<T> Ok(T data, string? message = null)
        => new(true, message, data);

    public static ResponseData<T> Fail(
        string message)
        => new(false, message, default);
}
