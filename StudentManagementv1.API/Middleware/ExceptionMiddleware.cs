using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using StudentManagementv1.Application.Exceptions;
using System.Net;
using System.Text.Json;

namespace StudentManagementv1.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger)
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
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Request failed | Method: {Method} | Path: {Path}",
                    context.Request.Method,
                    context.Request.Path);

                if (context.Response.HasStarted)
                {
                    throw;
                }

                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(
            HttpContext context,
            Exception exception)
        {
            context.Response.Clear();
            context.Response.ContentType = "application/json";

            var (statusCode, message) = exception switch
            {
                BadRequestException ex =>
                    ((int)HttpStatusCode.BadRequest, ex.Message),

                ArgumentException =>
                    ((int)HttpStatusCode.BadRequest,
                     "The information provided is invalid. Please check and try again."),

                NotFoundException ex =>
                    ((int)HttpStatusCode.NotFound, ex.Message),

                ConflictException ex =>
                    ((int)HttpStatusCode.Conflict, ex.Message),

                UnauthorizedAccessException =>
                    ((int)HttpStatusCode.Unauthorized,
                     "You are not authorized to perform this action."),

                _ =>
                    ((int)HttpStatusCode.InternalServerError,
                     "Something went wrong. Please try again later.")
            };

            context.Response.StatusCode = statusCode;

            var response = new
            {
                statusCode,
                message
            };

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response));
        }
    }
}

