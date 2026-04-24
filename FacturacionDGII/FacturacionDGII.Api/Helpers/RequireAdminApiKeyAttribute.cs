using FacturacionDGII.Api.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;

namespace FacturacionDGII.Api.Helpers
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
    public sealed class RequireAdminApiKeyAttribute : Attribute, IAsyncAuthorizationFilter
    {
        public const string HeaderName = "X-Portal-Admin-Key";

        public Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var options = context.HttpContext.RequestServices
                .GetRequiredService<IOptions<SecurityOptions>>()
                .Value;

            string expectedKey = string.IsNullOrWhiteSpace(options.AdminApiKey)
                ? options.ApiKey
                : options.AdminApiKey;

            if (string.IsNullOrWhiteSpace(expectedKey))
            {
                context.Result = new ObjectResult(new
                {
                    error = "La clave administrativa no esta configurada.",
                    header = HeaderName
                })
                {
                    StatusCode = StatusCodes.Status503ServiceUnavailable
                };

                return Task.CompletedTask;
            }

            if (!context.HttpContext.Request.Headers.TryGetValue(HeaderName, out var providedKey) ||
                !string.Equals(providedKey.ToString(), expectedKey, StringComparison.Ordinal))
            {
                context.Result = new ObjectResult(new
                {
                    error = "Clave administrativa requerida o invalida.",
                    header = HeaderName
                })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
            }

            return Task.CompletedTask;
        }
    }
}
