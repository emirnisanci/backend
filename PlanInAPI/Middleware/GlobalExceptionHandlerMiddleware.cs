using System.Net;
using System.Text.Json;
using PlanIn.Core.Exceptions;

namespace PlanIn.API.Middleware
{
    /// <summary>
    /// Global exception handler middleware
    /// Catches all unhandled exceptions and returns standardized error responses
    /// </summary>
    public class GlobalExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

        public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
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
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            
            var response = new
            {
                success = false,
                message = string.Empty,
                errors = new List<string>(),
                timestamp = DateTime.UtcNow
            };

            switch (exception)
            {
                case NotFoundException notFoundEx:
                    context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                    response = new
                    {
                        success = false,
                        message = notFoundEx.Message,
                        errors = new List<string>(),
                        timestamp = DateTime.UtcNow
                    };
                    _logger.LogWarning(notFoundEx, "Not found: {Message}", notFoundEx.Message);
                    break;

                case ValidationException validationEx:
                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    response = new
                    {
                        success = false,
                        message = validationEx.Message,
                        errors = new List<string>(),
                        timestamp = DateTime.UtcNow
                    };
                    _logger.LogWarning(validationEx, "Validation error: {Message}", validationEx.Message);
                    break;

                case BusinessException businessEx:
                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    response = new
                    {
                        success = false,
                        message = businessEx.Message,
                        errors = new List<string>(),
                        timestamp = DateTime.UtcNow
                    };
                    _logger.LogWarning(businessEx, "Business error: {Message}", businessEx.Message);
                    break;

                case UnauthorizedException unauthorizedEx:
                    context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    response = new
                    {
                        success = false,
                        message = unauthorizedEx.Message,
                        errors = new List<string>(),
                        timestamp = DateTime.UtcNow
                    };
                    _logger.LogWarning(unauthorizedEx, "Unauthorized: {Message}", unauthorizedEx.Message);
                    break;

                case UnauthorizedAccessException unauthorizedAccessEx:
                    context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    response = new
                    {
                        success = false,
                        message = unauthorizedAccessEx.Message,
                        errors = new List<string>(),
                        timestamp = DateTime.UtcNow
                    };
                    _logger.LogWarning(unauthorizedAccessEx, "Unauthorized Access: {Message}", unauthorizedAccessEx.Message);
                    break;

                case ForbiddenException forbiddenEx:
                    context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                    response = new
                    {
                        success = false,
                        message = forbiddenEx.Message,
                        errors = new List<string>(),
                        timestamp = DateTime.UtcNow
                    };
                    _logger.LogWarning(forbiddenEx, "Forbidden: {Message}", forbiddenEx.Message);
                    break;

                case ArgumentException argEx:
                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    response = new
                    {
                        success = false,
                        message = argEx.Message,
                        errors = new List<string>(),
                        timestamp = DateTime.UtcNow
                    };
                    _logger.LogWarning(argEx, "Argument Error: {Message}", argEx.Message);
                    break;

                case InvalidOperationException invalidOpEx:
                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    response = new
                    {
                        success = false,
                        message = invalidOpEx.Message,
                        errors = new List<string>(),
                        timestamp = DateTime.UtcNow
                    };
                    _logger.LogWarning(invalidOpEx, "Invalid Operation: {Message}", invalidOpEx.Message);
                    break;

                default:
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    response = new
                    {
                        success = false,
                        message = "Bir hata oluştu. Lütfen daha sonra tekrar deneyin.",
                        errors = new List<string>(),
                        timestamp = DateTime.UtcNow
                    };
                    _logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);
                    break;
            }

            var jsonResponse = JsonSerializer.Serialize(response);
            await context.Response.WriteAsync(jsonResponse);
        }
    }
}
