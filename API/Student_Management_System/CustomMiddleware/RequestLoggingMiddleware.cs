
namespace Student_Management_System.CustomMiddleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            _logger.LogInformation("Incoming request: {method} {url}", context.Request.Method, context.Request.Path);
            await _next(context);
            stopwatch.Stop();
            _logger.LogInformation("Outgoing response: {statusCode} in {elapsedMilliseconds}ms", context.Response.StatusCode, stopwatch.ElapsedMilliseconds);
        }
    }
}
