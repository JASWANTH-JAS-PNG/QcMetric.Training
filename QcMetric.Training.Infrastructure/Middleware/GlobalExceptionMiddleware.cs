using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Infrastructure.Middleware;

/// <summary>
/// Global exception handling middleware
/// Catches all unhandled exceptions and returns standardized ValueDataResponse
/// </summary>
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IWebHostEnvironment _environment;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger,
        IWebHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, 
                "An unhandled exception occurred while processing the request. " +
                "Path: {Path}, Method: {Method}, TraceId: {TraceId}, " +
                "ExceptionType: {ExceptionType}, Message: {Message}",
                context.Request.Path,
                context.Request.Method,
                context.TraceIdentifier,
                ex.GetType().FullName,
                ex.Message);

            // Check if response has already been started by QcMetric or another middleware
            if (context.Response.HasStarted)
            {
                _logger.LogWarning(
                    "Cannot handle exception - response has already started. " +
                    "This means another middleware (possibly QcMetric.Authentication) handled it first.");
                throw; // Re-throw to let it propagate
            }

            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        
        var statusCode = HttpStatusCode.InternalServerError;
        var errorType = "InternalServerError";
        var message = "An unexpected error occurred while processing your request.";
        var details = exception.Message;

        // Map exception types to appropriate HTTP status codes
        switch (exception)
        {
            case ArgumentNullException or ArgumentException:
                statusCode = HttpStatusCode.BadRequest;
                errorType = "BadRequest";
                message = "Invalid request data.";
                break;

            case UnauthorizedAccessException:
                statusCode = HttpStatusCode.Unauthorized;
                errorType = "Unauthorized";
                message = "You are not authorized to perform this action.";
                break;

            case KeyNotFoundException:
                statusCode = HttpStatusCode.NotFound;
                errorType = "NotFound";
                message = "The requested resource was not found.";
                break;

            case InvalidOperationException when exception.Message.Contains("Tenant context"):
                statusCode = HttpStatusCode.BadRequest;
                errorType = "TenantContextError";
                message = "Tenant context is invalid or missing.";
                break;

            case InvalidOperationException when exception.Message.Contains("Database"):
                statusCode = HttpStatusCode.InternalServerError;
                errorType = "DatabaseError";
                message = "A database error occurred.";
                break;

            case InvalidOperationException:
                statusCode = HttpStatusCode.BadRequest;
                errorType = "InvalidOperation";
                message = exception.Message;
                break;

            case TimeoutException:
                statusCode = HttpStatusCode.RequestTimeout;
                errorType = "Timeout";
                message = "The request timed out.";
                break;
        }

        context.Response.StatusCode = (int)statusCode;

        // Use custom ValueDataResponse for consistent API responses
        var response = new ValueDataResponse<object?>
        {
            Result = _environment.IsDevelopment() 
                ? new { exception.Message, exception.StackTrace, InnerException = exception.InnerException?.Message }
                : null,
            IsSuccess = false,
            AffectedRecords = 0,
            EndUserMessage = message,
            ValidationErrors = new List<ValidationItem>
            {
                new ValidationItem("ErrorType", errorType),
                new ValidationItem("ExceptionMessage", exception.Message),
                new ValidationItem("TraceId", context.TraceIdentifier)
            }
        };

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = _environment.IsDevelopment(),
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, jsonOptions));
    }
}

/// <summary>
/// Extension method to register the middleware
/// </summary>
public static class GlobalExceptionMiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalExceptionMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<GlobalExceptionMiddleware>();
    }
}
