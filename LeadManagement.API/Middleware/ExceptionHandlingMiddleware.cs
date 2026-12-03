
using System.Net;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace LeadManagement.API.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        private static readonly JsonSerializerOptions JsonOptions =
            new(JsonSerializerDefaults.Web);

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
                _logger.LogInformation(
                    "Request cancelled. Path: {Path}",
                    context.Request.Path);
            }
            catch (BadHttpRequestException ex)
            {
                _logger.LogWarning(ex, "Invalid HTTP request.");

                await HandleExceptionAsync(
                    context, HttpStatusCode.BadRequest,
                    "Invalid HTTP request.");
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid request data.");

                await HandleExceptionAsync(
                    context, HttpStatusCode.BadRequest, ex.Message);
            }
            catch (SqlException ex) when (
                ex.Number == 2601 || ex.Number == 2627)
            {
                _logger.LogWarning(ex, "Duplicate database record.");

                await HandleExceptionAsync(
                    context, HttpStatusCode.Conflict,
                    "A record with the same unique value already exists.");
            }
            catch (SqlException ex) when (ex.Number == 50000)
            {
                _logger.LogWarning(ex, "SQL business validation error.");

                var message = ex.Message;

                var statusCode =
                    message.Contains("already exists",
                        StringComparison.OrdinalIgnoreCase)
                        ? HttpStatusCode.Conflict
                    : message.Contains("not found",
                        StringComparison.OrdinalIgnoreCase)
                        ? HttpStatusCode.NotFound
                    : HttpStatusCode.BadRequest;

                await HandleExceptionAsync(
                    context, statusCode, message);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Resource not found.");

                await HandleExceptionAsync(
                    context, HttpStatusCode.NotFound, ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Business operation conflict.");

                await HandleExceptionAsync(
                    context, HttpStatusCode.Conflict, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception.");

                await HandleExceptionAsync(
                    context,
                    HttpStatusCode.InternalServerError,
                    "An unexpected error occurred. Please try again later.");
            }
        }

        private static async Task HandleExceptionAsync(
            HttpContext context,
            HttpStatusCode statusCode,
            string message)
        {
            if (context.Response.HasStarted)
                return;

            context.Response.Clear();
            context.Response.StatusCode = (int)statusCode;
            context.Response.ContentType = "application/json";

            var response = new
            {
                statusCode = (int)statusCode,
                message,
                traceId = context.TraceIdentifier
            };

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response, JsonOptions));
        }
    }
}
