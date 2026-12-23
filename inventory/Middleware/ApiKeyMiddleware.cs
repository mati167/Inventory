using System.Security.Cryptography;
using System.Text;

namespace Inventory.Api.Middleware
{
    public class ApiKeyMiddleware
    {
        public const string HeaderName = "X-API-Key";

        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<ApiKeyMiddleware> _logger;

        public ApiKeyMiddleware(
            RequestDelegate next,
            IConfiguration configuration,
            IWebHostEnvironment environment,
            ILogger<ApiKeyMiddleware> logger)
        {
            _next = next;
            _configuration = configuration;
            _environment = environment;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Permitir preflight de CORS
            if (HttpMethods.IsOptions(context.Request.Method))
            {
                await _next(context);
                return;
            }

            // Permitir acceso a Swagger únicamente en Desarrollo
            if (_environment.IsDevelopment() &&
                context.Request.Path.StartsWithSegments("/swagger", StringComparison.OrdinalIgnoreCase))
            {
                await _next(context);
                return;
            }

            var expectedApiKey = Environment.GetEnvironmentVariable("API_KEY")
                ?? _configuration["Security:ApiKey"];

            if (string.IsNullOrWhiteSpace(expectedApiKey))
            {
                _logger.LogError("API_KEY (o Security:ApiKey) no está configurada en el servidor.");
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new { message = "Error de configuración de seguridad del servidor." });
                return;
            }

            if (!context.Request.Headers.TryGetValue(HeaderName, out var extractedApiKey) ||
                string.IsNullOrWhiteSpace(extractedApiKey))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new { message = "API Key faltante." });
                return;
            }

            var expectedBytes = Encoding.UTF8.GetBytes(expectedApiKey);
            var providedBytes = Encoding.UTF8.GetBytes(extractedApiKey.ToString());

            if (!CryptographicOperations.FixedTimeEquals(expectedBytes, providedBytes))
            {
                _logger.LogWarning("Intento de acceso con API Key inválida a {Path}", context.Request.Path);
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsJsonAsync(new { message = "API Key inválida." });
                return;
            }

            await _next(context);
        }
    }
}
