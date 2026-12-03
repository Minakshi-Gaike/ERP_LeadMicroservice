
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;

namespace LeadManagement.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException)
            when (context.RequestAborted.IsCancellationRequested)
        {
            // Client disconnected or cancelled the request.
            _logger.LogInformation(
                "Request cancelled by client. TraceId: {TraceId}",
                context.TraceIdentifier);
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Unhandled exception. TraceId: {TraceId}",
                context.TraceIdentifier);

            if (context.Response.HasStarted)
            {
                throw;
            }

            var (statusCode, message) = GetErrorDetails(exception);

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var response = new
            {
                statusCode,
                message,
                traceId = context.TraceIdentifier
            };

            await context.Response.WriteAsJsonAsync(response);
        }
    }

    private static (int StatusCode, string Message) GetErrorDetails(
        Exception exception)
    {
        switch (exception)
        {
            // 400 - Bad Request
            case BadHttpRequestException:
                return (400, "Invalid request.");

            case ValidationException:
                return (400, exception.Message);

            case ArgumentException:
                return (400, exception.Message);

            case JsonException:
                return (400, "Invalid JSON request body.");

            case FormatException:
                return (400, "Invalid request format.");

            // 401 - Unauthorized
            // Normally handled by Authentication middleware.
            // Do not map every exception to 401.

            // 403 - Forbidden
            case UnauthorizedAccessException:
                return (403, "You are not authorized to perform this action.");

            // 404 - Not Found
            case KeyNotFoundException:
                return (404, exception.Message);

            // 409 - Conflict
            case InvalidOperationException:
                if (exception.Message.Contains(
                    "already exists",
                    StringComparison.OrdinalIgnoreCase) ||
                    exception.Message.Contains(
                    "duplicate",
                    StringComparison.OrdinalIgnoreCase))
                {
                    return (409, exception.Message);
                }

                return (500, "An unexpected error occurred.");

            // SQL Server exceptions
            case SqlException sqlException:
                return GetSqlErrorDetails(sqlException);

            // 504 - Gateway Timeout
            case TimeoutException:
                return (504, "The operation timed out.");

            default:
                return (500, "An unexpected server error occurred.");
        }
    }

    private static (int StatusCode, string Message) GetSqlErrorDetails(
        SqlException exception)
    {
        // Unique constraint / unique index violation
        if (exception.Number == 2601 ||
            exception.Number == 2627)
        {
            return (409, "Duplicate record already exists.");
        }

        // Foreign key constraint violation
        if (exception.Number == 547)
        {
            return (409, "The requested operation conflicts with existing data.");
        }

        // SQL command timeout
        if (exception.Number == -2)
        {
            return (504, "Database operation timed out.");
        }

        // Stored procedure custom error: THROW / RAISERROR
        if (exception.Number == 50000)
        {
            string sqlMessage = exception.Message;

            if (sqlMessage.Contains(
                "already exists",
                StringComparison.OrdinalIgnoreCase) ||
                sqlMessage.Contains(
                "duplicate",
                StringComparison.OrdinalIgnoreCase))
            {
                return (409, sqlMessage);
            }

            if (sqlMessage.Contains(
                "not found",
                StringComparison.OrdinalIgnoreCase))
            {
                return (404, sqlMessage);
            }

            // Other business-rule errors raised by stored procedure
            return (400, sqlMessage);
        }

        // Unknown SQL errors should remain server errors.
        return (500, "A database error occurred.");
    }
}
