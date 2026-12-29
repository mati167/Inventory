using Inventory.Core.Entities.DTOs.Book;
using Inventory.Core.Interfaces.Gateway;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.RegularExpressions;

namespace Inventory.Infrastructure.Gateway
{
    public class OpenLibraryGateway : IOpenLibraryGateway
    {
        private static readonly HashSet<string> AllowedSizes = new(StringComparer.OrdinalIgnoreCase) { "S", "M", "L" };

        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<OpenLibraryGateway> _logger;

        public OpenLibraryGateway(HttpClient httpClient, IConfiguration configuration, ILogger<OpenLibraryGateway> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<BookCoverResponse?> GetCoverByIsbnAsync(string isbn, string size = "S")
        {
            var normalizedIsbn = Regex.Replace(isbn ?? string.Empty, @"[^0-9Xx]", string.Empty).ToUpperInvariant();
            if (string.IsNullOrEmpty(normalizedIsbn))
            {
                return null;
            }

            var normalizedSize = (size ?? "S").Trim().ToUpperInvariant();
            if (!AllowedSizes.Contains(normalizedSize))
            {
                throw new ArgumentException("El tamaño de portada debe ser S, M o L.", nameof(size));
            }

            var baseUrl = Environment.GetEnvironmentVariable("OPENLIBRARY_COVERS_BASE_URL")
                ?? _configuration["ExternalApis:OpenLibraryCovers:BaseUrl"];

            var query = Environment.GetEnvironmentVariable("OPENLIBRARY_COVERS_QUERY")
                ?? _configuration["ExternalApis:OpenLibraryCovers:DefaultFalseQuery"]
                ?? string.Empty;

            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                _logger.LogError("BaseUrl de OpenLibraryCovers no está configurada.");
                throw new InvalidOperationException("OpenLibraryCovers API configuration is missing");
            }

            var normalizedBase = baseUrl.TrimEnd('/') + "/";
            var url = $"{normalizedBase}{normalizedIsbn}-{normalizedSize}.jpg{query}";

            _logger.LogTrace("Consultando portada en Open Library: {Url}", url);

            var response = await _httpClient.GetAsync(url);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                _logger.LogInformation("No se encontró portada en Open Library para ISBN {Isbn} ({Size})", normalizedIsbn, normalizedSize);
                return null;
            }

            response.EnsureSuccessStatusCode();

            var bytes = await response.Content.ReadAsByteArrayAsync();
            var contentType = response.Content.Headers.ContentType?.MediaType ?? "image/jpeg";

            return new BookCoverResponse
            {
                Content = bytes,
                ContentType = contentType
            };
        }
    }
}
