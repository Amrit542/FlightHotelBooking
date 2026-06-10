using System.Net;
using FluentValidation;
using FlightHotelBooking.Application.Common;
using FlightHotelBooking.Application.Common.Exceptions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FlightHotelBooking.Api.Middleware;

public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger,
    IHostEnvironment environment)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        logger.LogError(exception, "Request failed with {ExceptionType}.", exception.GetType().Name);

        var (statusCode, response) = exception switch
        {
            ValidationException validationException => (
                HttpStatusCode.BadRequest,
                ApiResponse<object>.Fail("Validation failed.", validationException.Errors
                    .GroupBy(error => error.PropertyName)
                    .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray()))),
            NotFoundException => (HttpStatusCode.NotFound, ApiResponse<object>.Fail(exception.Message)),
            InvalidOperationException => (HttpStatusCode.Conflict, ApiResponse<object>.Fail(exception.Message)),
            SqlException => (
                HttpStatusCode.ServiceUnavailable,
                ApiResponse<object>.Fail(CreateErrorMessage(exception, "Database connection failed. Check SQL Server LocalDB and the BookingDatabase connection string."))),
            DbUpdateException => (
                HttpStatusCode.InternalServerError,
                ApiResponse<object>.Fail(CreateErrorMessage(exception, "Database update failed."))),
            _ => (
                HttpStatusCode.InternalServerError,
                ApiResponse<object>.Fail(CreateErrorMessage(exception, "An unexpected error occurred.")))
        };

        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(response);
    }

    private string CreateErrorMessage(Exception exception, string productionMessage)
        => environment.IsDevelopment()
            ? $"{productionMessage} {exception.GetType().Name}: {exception.Message}"
            : productionMessage;
}
