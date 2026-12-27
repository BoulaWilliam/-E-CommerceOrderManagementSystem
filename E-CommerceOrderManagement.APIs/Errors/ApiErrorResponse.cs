namespace E_CommerceOrderManagement.APIs.Errors
{
    public class ApiErrorResponse
    {
        public int StatusCode { get; set; }

        public string Message { get; set; } = string.Empty;

        public string? TraceId { get; set; }

        public ApiErrorResponse(
            int statusCode,
            string message,
            string? traceId = null)
        {
            StatusCode = statusCode;
            Message = message;
            TraceId = traceId;
        }
    }
}