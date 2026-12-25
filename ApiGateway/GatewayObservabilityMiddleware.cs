using System.Diagnostics;
using System.Security.Claims;

namespace ApiGateway
{
    /// <summary>
    /// Middleware bảo mật & giám sát cho API Gateway:
    /// - Gán X-Correlation-Id để truy vết request
    /// - Ghi đè ClientId theo IP thật cho Ocelot Rate Limiting
    /// - Bổ sung Security Headers (chống XSS, clickjacking, MIME sniffing)
    /// - Ghi Structured Log (bỏ qua các file tĩnh Swagger UI)
    /// </summary>
    public class GatewayObservabilityMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GatewayObservabilityMiddleware> _logger;

        public GatewayObservabilityMiddleware(
            RequestDelegate next,
            ILogger<GatewayObservabilityMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value ?? string.Empty;
            var isSwaggerRequest =
                path.StartsWith("/swagger", StringComparison.OrdinalIgnoreCase);

            var stopwatch = Stopwatch.StartNew();

            // 1. Correlation ID để truy vết request qua Gateway -> API
            var correlationId = context.Request.Headers["X-Correlation-Id"].FirstOrDefault();
            if (string.IsNullOrWhiteSpace(correlationId))
            {
                correlationId = Guid.NewGuid().ToString("N");
                context.Request.Headers["X-Correlation-Id"] = correlationId;
            }

            // 2. Luôn ghi đè ClientId bằng IP thật để Ocelot Rate Limit không bị giả mạo
            var clientIp = context.Connection.RemoteIpAddress;
            if (clientIp?.IsIPv4MappedToIPv6 == true)
                clientIp = clientIp.MapToIPv4();
            var ipText = clientIp?.ToString() ?? "unknown";
            context.Request.Headers["ClientId"] = ipText;

            // 3. Bổ sung Security Headers và X-Correlation-Id vào response
            context.Response.OnStarting(() =>
            {
                context.Response.Headers["X-Correlation-Id"] = correlationId;
                context.Response.Headers["X-Content-Type-Options"] = "nosniff";
                context.Response.Headers["X-Frame-Options"] = "DENY";
                context.Response.Headers["X-XSS-Protection"] = "1; mode=block";
                context.Response.Headers["Referrer-Policy"] = "no-referrer";
                return Task.CompletedTask;
            });

            try
            {
                await _next(context);
            }
            finally
            {
                stopwatch.Stop();

                if (!isSwaggerRequest)
                {
                    var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous";
                    var roles = string.Join(",", context.User.Claims
                        .Where(c => c.Type == ClaimTypes.Role || c.Type.Equals("role", StringComparison.OrdinalIgnoreCase))
                        .Select(c => c.Value)
                        .Distinct(StringComparer.OrdinalIgnoreCase));

                    _logger.LogInformation(
                        "GatewayRequest CorrelationId={CorrelationId} Method={Method} Path={Path} ClientIp={ClientIp} UserId={UserId} Roles={Roles} StatusCode={StatusCode} ElapsedMs={ElapsedMs}",
                        correlationId,
                        context.Request.Method,
                        path,
                        ipText,
                        userId,
                        string.IsNullOrEmpty(roles) ? "none" : roles,
                        context.Response.StatusCode,
                        stopwatch.ElapsedMilliseconds);
                }
            }
        }
    }
}
