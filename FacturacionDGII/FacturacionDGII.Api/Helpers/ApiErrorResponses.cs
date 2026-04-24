using Microsoft.AspNetCore.Mvc;

namespace FacturacionDGII.Api.Helpers
{
    internal static class ApiErrorResponses
    {
        public static IActionResult BadRequest(ControllerBase controller, string message)
            => controller.BadRequest(new { error = message, traceId = controller.HttpContext.TraceIdentifier });

        public static IActionResult StatusCode(ControllerBase controller, int statusCode, string message)
            => controller.StatusCode(statusCode, new { error = message, traceId = controller.HttpContext.TraceIdentifier });

        public static object ErrorPayload(ControllerBase controller, string message)
            => new { error = message, traceId = controller.HttpContext.TraceIdentifier };
    }
}
