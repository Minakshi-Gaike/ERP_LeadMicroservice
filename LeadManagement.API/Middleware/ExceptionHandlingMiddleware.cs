using System.Net;
using System.Text.Json;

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
                // Client disconnected. Do not generate another response.
                _logger.LogInformation(
                    "Request was cancelled by the client. Path: {Path}",
                    context.Request.Path);
            }
            catch (BadHttpRequestException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Invalid HTTP request. Path: {Path}",
                    context.Request.Path);

                await HandleExceptionAsync(
                    context,
                    HttpStatusCode.BadRequest,
                    "Invalid HTTP request.");
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Invalid request data. Path: {Path}",
                    context.Request.Path);

                await HandleExceptionAsync(
                    context,
                    HttpStatusCode.BadRequest,
                    ex.Message);
            }
            catch (SqlException ex) when (
                ex.Number == 2601 || ex.Number == 2627)
            {
                _logger.LogWarning(
                    ex,
                    "Duplicate database record. Path: {Path}",
                    context.Request.Path);

<<<<<<< Updated upstream
            // =====================================================
            // 404 - NOT FOUND
            // =====================================================
=======
                await HandleExceptionAsync(
                    context,
                    HttpStatusCode.Conflict,
                    "A record with the same unique value already exists.");
            }
            catch (SqlException ex) when (ex.Number == 50000)
            {
                _logger.LogWarning(
                    ex,
                    "SQL business validation error. Path: {Path}",
                    context.Request.Path);

                await HandleExceptionAsync(
                    context,
                    HttpStatusCode.BadRequest,
                    "The requested operation could not be completed.");
            }
>>>>>>> Stashed changes
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Requested resource not found. Path: {Path}",
                    context.Request.Path);

                await HandleExceptionAsync(
                    context,
                    HttpStatusCode.NotFound,
                    ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(
                    ex,
                    "Business operation conflict. Path: {Path}",
                    context.Request.Path);

                await HandleExceptionAsync(
                    context,
                    HttpStatusCode.Conflict,
                    ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unhandled exception. Path: {Path}",
                    context.Request.Path);

                await HandleExceptionAsync(
                    context,
                    HttpStatusCode.InternalServerError,
<<<<<<< Updated upstream
                    ex.Message);
=======
                    "An unexpected error occurred. Please try again later.");
>>>>>>> Stashed changes
            }
        }

        private static async Task HandleExceptionAsync(
            HttpContext context,
            HttpStatusCode statusCode,
            string message)
        {
<<<<<<< Updated upstream
            context.Response.ContentType =
                "application/json";

            context.Response.StatusCode =
                (int)statusCode;
=======
            if (context.Response.HasStarted)
            {
                throw new InvalidOperationException(
                    "The response has already started.");
            }

            context.Response.Clear();
            context.Response.StatusCode = (int)statusCode;
            context.Response.ContentType = "application/json";
>>>>>>> Stashed changes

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