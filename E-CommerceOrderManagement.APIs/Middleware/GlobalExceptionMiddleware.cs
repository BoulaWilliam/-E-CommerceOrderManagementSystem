using System.Net;
using System.Text.Json;
using E_CommerceOrderManagement.APIs.Errors;

namespace E_CommerceOrderManagement.APIs.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        private static readonly JsonSerializerOptions JsonOptions =
            new(JsonSerializerDefaults.Web);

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
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "An unexpected error occurred while processing the request.");

                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(
            HttpContext context,
            Exception exception)
        {
            var statusCode = exception switch
            {
                KeyNotFoundException =>
                    (int)HttpStatusCode.NotFound,

                UnauthorizedAccessException =>
                    (int)HttpStatusCode.Unauthorized,

                InvalidOperationException =>
                    (int)HttpStatusCode.BadRequest,

                _ =>
                    (int)HttpStatusCode.InternalServerError
            };

            var message = statusCode == (int)HttpStatusCode.InternalServerError
                ? "An unexpected error occurred."
                : exception.Message;

            var response = new ApiErrorResponse(
                statusCode,
                message,
                context.TraceIdentifier
            );

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response, JsonOptions)
            );
        }
    }
}