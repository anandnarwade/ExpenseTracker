using FluentValidation;
using System.Net;
using System.Text.Json;
using ExpenseTracker.API;

namespace ExpenseTracker.API.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private readonly IHostEnvironment _env;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger,
            IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                context.Response.ContentType = "application/json";

                // ✅ FluentValidation error handling
                if (ex is ValidationException validationEx)
                {
                    _logger.LogWarning("Validation failed: {Errors}", validationEx.Errors);
                    var errors = validationEx.Errors.Select(e => e.ErrorMessage).ToList();

                    var response = ApiResponse<object>.FailResponse("Validation failed", errors);
                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    await context.Response.WriteAsJsonAsync(response);
                    return;
                }

                // ✅ Generic unhandled error
                _logger.LogError(ex, "Unhandled Exception: {Message}", ex.Message);
                var message = _env.IsDevelopment()
                    ? ex.ToString()
                    : "An unexpected error occurred.";

                var genericResponse = ApiResponse<string>.FailResponse(message);
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                await context.Response.WriteAsJsonAsync(genericResponse);
            }
        }
    }
}
