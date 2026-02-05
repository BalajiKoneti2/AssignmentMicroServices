using Microsoft.AspNetCore.Mvc;

namespace Product.Webapi
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                _logger.LogInformation("Processing request {Method} {Path} TraceId: {TraceId}",
                     context.Request.Method,
                     context.Request.Path,
                     context.TraceIdentifier);
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            _logger.LogError(exception,
                "Unhandled exception occurred. TraceId: {TraceId}",
                context.TraceIdentifier);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = exception switch
            {
                ArgumentException => StatusCodes.Status400BadRequest,
                UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
                KeyNotFoundException => StatusCodes.Status404NotFound,
                _ => StatusCodes.Status500InternalServerError
            };

            var problemDetails = new ProblemDetails
            {
                Status = context.Response.StatusCode,
                Title = exception.Message,
                Detail = exception.StackTrace,
                Instance = context.Request.Path,
                Extensions =
                {
                    { "traceId", context.TraceIdentifier }
                }
            };

            await context.Response.WriteAsJsonAsync(problemDetails);
        }
    }
}
