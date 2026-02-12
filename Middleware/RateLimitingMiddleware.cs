using System.Collections.Concurrent;

namespace AllHwASP.Net.Middleware
{
    public class RateLimitingMiddleware
    {
        private readonly RequestDelegate _next;

        private static readonly ConcurrentDictionary<string, List<DateTime>> _requests = new();

        private const int LIMIT = 10;
        private static readonly TimeSpan TIME_WINDOW = TimeSpan.FromMinutes(1);

        public RateLimitingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            var now = DateTime.UtcNow;

            var requests = _requests.GetOrAdd(ip, _ => new List<DateTime>());

            lock (requests)
            {
                requests.RemoveAll(r => r < now - TIME_WINDOW);

                if (requests.Count >= LIMIT)
                {
                    context.Response.StatusCode = 429;
                    context.Response.ContentType = "application/json";

                    context.Response.Headers["Retry-After"] = "60";

                    context.Response.WriteAsync("""
                    {
                        "error": "Too many requests",
                        "message": "You exceeded 10 requests per minute"
                    }
                    """);

                    return;
                }

                requests.Add(now);
            }

            await _next(context);
        }
    }
}
