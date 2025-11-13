using System.Net;

namespace AttendanceEngine.Services.Services.Common;

public class ServiceResult<T>
{
    public bool Success { get; init; }
    public string? Error { get; init; }
    public T? Data { get; init; }
    public HttpStatusCode StatusCode { get; init; }
    
    public static ServiceResult<T> Ok(T data) =>
        new()
        {
            Success = true,
            Data = data,
            StatusCode = HttpStatusCode.OK
        };

    public static ServiceResult<T> Created(T data) =>
        new()
        {
            Success = true,
            Data = data,
            StatusCode = HttpStatusCode.Created
        };

    public static ServiceResult<T> NoContent() =>
        new()
        {
            Success = true,
            Data = default,
            StatusCode = HttpStatusCode.NoContent
        };
    
    public static ServiceResult<T> Fail(string error, HttpStatusCode statusCode) =>
        new()
        {
            Success = false,
            Error = error,
            StatusCode = statusCode
        };

    public static ServiceResult<T> NotFound(string error = "Not found.") =>
        Fail(error, HttpStatusCode.NotFound);

    public static ServiceResult<T> ValidationError(string error) =>
        Fail(error, HttpStatusCode.BadRequest);

    public static ServiceResult<T> Conflict(string error) =>
        Fail(error, HttpStatusCode.Conflict);

    public static ServiceResult<T> Unauthorized(string error = "Unauthorized.") =>
        Fail(error, HttpStatusCode.Unauthorized);

    public static ServiceResult<T> Forbidden(string error = "Forbidden.") =>
        Fail(error, HttpStatusCode.Forbidden);

    public static ServiceResult<T> Internal(string error = "An error occurred.") =>
        Fail(error, HttpStatusCode.InternalServerError);
}