namespace FlightHotelBooking.Application.Common;

public sealed record ApiResponse<T>(bool Success, T? Data, string? Message, IReadOnlyDictionary<string, string[]>? Errors = null)
{
    public static ApiResponse<T> Ok(T data, string? message = null) => new(true, data, message);

    public static ApiResponse<T> Fail(string message, IReadOnlyDictionary<string, string[]>? errors = null) => new(false, default, message, errors);
}
