using FacturacionDGII.Api.Options;
using Microsoft.Extensions.Options;

namespace FacturacionDGII.Api.Middleware
{
    public sealed class ApiKeyProtectionMiddleware
    {
        public const string HeaderName = "X-Portal-Api-Key";
        private static int _missingConfigurationWarningLogged;

        private readonly RequestDelegate _next;
        private readonly ILogger<ApiKeyProtectionMiddleware> _logger;
        private readonly SecurityOptions _securityOptions;
        private readonly IHostEnvironment _environment;

        public ApiKeyProtectionMiddleware(
            RequestDelegate next,
            IOptions<SecurityOptions> securityOptions,
            IHostEnvironment environment,
            ILogger<ApiKeyProtectionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
            _securityOptions = securityOptions.Value;
            _environment = environment;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!ShouldProtect(context.Request))
            {
                await _next(context);
                return;
            }

            if (string.IsNullOrWhiteSpace(_securityOptions.ApiKey))
            {
                if (_environment.IsDevelopment())
                {
                    if (Interlocked.Exchange(ref _missingConfigurationWarningLogged, 1) == 0)
                    {
                        _logger.LogWarning(
                            "Security:ApiKey no esta configurado. En desarrollo las rutas /api permaneceran abiertas.");
                    }

                    await _next(context);
                    return;
                }

                _logger.LogError("Security:ApiKey no esta configurado. Se bloquea el acceso a /api fuera de desarrollo.");
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new
                {
                    error = "La API no esta disponible hasta configurar Security:ApiKey.",
                    header = HeaderName
                });
                return;
            }

            if (!context.Request.Headers.TryGetValue(HeaderName, out var providedKey) ||
                !string.Equals(providedKey.ToString(), _securityOptions.ApiKey, StringComparison.Ordinal))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new
                {
                    error = "API key requerida o invalida.",
                    header = HeaderName
                });
                return;
            }

            await _next(context);
        }

        private static bool ShouldProtect(HttpRequest request)
        {
            if (!request.Path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return !HttpMethods.IsOptions(request.Method);
        }
    }
}
