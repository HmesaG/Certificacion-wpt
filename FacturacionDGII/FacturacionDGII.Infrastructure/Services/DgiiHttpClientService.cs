using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using FacturacionDGII.Core.Interfaces;

namespace FacturacionDGII.Infrastructure.Services
{
    /// <summary>
    /// Implementación del cliente HTTP hacia la DGII usando IHttpClientFactory.
    /// La resiliencia (reintentos + circuit breaker) se configura en Program.cs
    /// mediante las políticas de Polly registradas en el named client "DgiiClient".
    /// Esta clase no contiene lógica de reintento: Polly la aplica de forma transparente.
    /// </summary>
    public sealed class DgiiHttpClientService : IDgiiHttpClient
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<DgiiHttpClientService>? _logger;

        private const string ClientName = "DgiiClient";

        public DgiiHttpClientService(
            IHttpClientFactory httpClientFactory,
            ILogger<DgiiHttpClientService>? logger = null)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        /// <inheritdoc/>
        public async Task<string> GetStringAsync(string url, string? bearerToken = null, bool acceptJson = false)
        {
            var client = _httpClientFactory.CreateClient(ClientName);
            using var request = new HttpRequestMessage(HttpMethod.Get, url);

            request.Headers.Accept.Clear();
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(
                acceptJson ? "application/json" : "application/xml"));

            if (!string.IsNullOrWhiteSpace(bearerToken))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);

            _logger?.LogDebug("GET {Url} (json={AcceptJson})", url, acceptJson);

            using var response = await client.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                _logger?.LogWarning("GET {Url} respondió {StatusCode}: {Body}", url, (int)response.StatusCode, body);

            return body;
        }

        /// <inheritdoc/>
        public async Task<DgiiHttpResponse> PostXmlFileAsync(string url, string filePath, string? bearerToken = null)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Archivo XML no encontrado: {filePath}");

            _logger?.LogDebug("POST (file) → {Url} [{File}]", url, Path.GetFileName(filePath));

            var client = _httpClientFactory.CreateClient(ClientName);
            using var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            if (!string.IsNullOrWhiteSpace(bearerToken))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);

            await using var fileStream = File.OpenRead(filePath);
            var streamContent = new StreamContent(fileStream);
            streamContent.Headers.ContentType = new MediaTypeHeaderValue("application/xml");

            using var formData = new MultipartFormDataContent();
            formData.Add(streamContent, "xml", Path.GetFileName(filePath));
            request.Content = formData;

            using var response = await client.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();

            LogResponse(url, (int)response.StatusCode, response.IsSuccessStatusCode, body);
            return new DgiiHttpResponse(response.IsSuccessStatusCode, (int)response.StatusCode, body);
        }

        /// <inheritdoc/>
        public async Task<DgiiHttpResponse> PostXmlContentAsync(string url, string xmlContent, string? bearerToken = null)
        {
            _logger?.LogDebug("POST (content) → {Url}", url);

            var client = _httpClientFactory.CreateClient(ClientName);
            using var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            if (!string.IsNullOrWhiteSpace(bearerToken))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);

            var xmlBytes = Encoding.UTF8.GetBytes(xmlContent);
            var byteContent = new ByteArrayContent(xmlBytes);
            byteContent.Headers.ContentType = new MediaTypeHeaderValue("application/xml");

            using var formData = new MultipartFormDataContent();
            formData.Add(byteContent, "xml", "request.xml");
            request.Content = formData;

            using var response = await client.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();

            LogResponse(url, (int)response.StatusCode, response.IsSuccessStatusCode, body);
            return new DgiiHttpResponse(response.IsSuccessStatusCode, (int)response.StatusCode, body);
        }

        private void LogResponse(string url, int statusCode, bool isSuccess, string body)
        {
            if (isSuccess)
                _logger?.LogDebug("POST {Url} → {StatusCode}", url, statusCode);
            else
                _logger?.LogWarning("POST {Url} → {StatusCode}: {Body}", url, statusCode, body);
        }
    }
}
