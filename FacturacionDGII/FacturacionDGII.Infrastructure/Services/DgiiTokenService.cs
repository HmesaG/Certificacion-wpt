using System;
using System.Threading;
using System.Threading.Tasks;
using System.Security.Cryptography.X509Certificates;
using System.Xml;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using FacturacionDGII.Core.Interfaces;
using FacturacionDGII.Core.Models;
using FacturacionDGII.Infrastructure.Utils;

namespace FacturacionDGII.Infrastructure.Services
{
    /// <summary>
    /// Gestiona la obtención y caché del token de autenticación DGII.
    /// El caché es por instancia (transient/scoped), eliminando el problema
    /// del campo static que bloqueaba el soporte multi-empresa.
    /// </summary>
    public sealed class DgiiTokenService : ITokenService
    {
        private readonly DgiiOptions _options;
        private readonly ILogger<DgiiTokenService>? _logger;

        private string? _cachedToken;
        private DateTime _tokenExpiration = DateTime.MinValue;
        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

        public DgiiTokenService(IOptions<DgiiOptions> options, ILogger<DgiiTokenService>? logger = null)
        {
            _options = options.Value;
            _logger = logger;
        }

        /// <inheritdoc/>
        public async Task<string?> GetTokenAsync()
        {
            // Return cached token if still valid
            if (!string.IsNullOrEmpty(_cachedToken) && DateTime.UtcNow < _tokenExpiration)
            {
                _logger?.LogDebug("Token reutilizado desde caché (expira: {Expiration:HH:mm})", _tokenExpiration);
                return _cachedToken;
            }

            await _semaphore.WaitAsync();
            try
            {
                // Double-check inside lock
                if (!string.IsNullOrEmpty(_cachedToken) && DateTime.UtcNow < _tokenExpiration)
                    return _cachedToken;

                var token = await FetchTokenAsync(_options.CertificatePath, _options.CertificatePassword);
                if (!string.IsNullOrEmpty(token))
                {
                    _cachedToken = token;
                    _tokenExpiration = DateTime.UtcNow.AddMinutes(50);
                    _logger?.LogInformation("Token DGII renovado. Expira: {Expiration:HH:mm}", _tokenExpiration);
                }
                return _cachedToken;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        /// <inheritdoc/>
        public async Task<string?> GetTokenAsync(string certPath, string certPass)
        {
            _logger?.LogInformation("Obteniendo token con certificado explícito: {CertPath}", certPath);
            return await FetchTokenAsync(certPath, certPass);
        }

        /// <inheritdoc/>
        public void InvalidateCache()
        {
            _cachedToken = null;
            _tokenExpiration = DateTime.MinValue;
            _logger?.LogInformation("Caché de token DGII invalidado manualmente.");
        }

        private async Task<string?> FetchTokenAsync(string? certPath, string? certPass)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(certPath))
                    throw new InvalidOperationException("CertificatePath no configurado en DgiiOptions.");

                _logger?.LogDebug("Solicitando semilla a DGII: {Endpoint}", _options.Endpoints.Semilla);
                RestApi authApi = new RestApi(_options.Endpoints.Semilla);
                await authApi.GetRequest(null, null);
                string semillaXml = authApi.response;

                XmlDocument doc = new XmlDocument();
                doc.LoadXml(semillaXml);

                using var cert = new X509Certificate2(certPath, certPass, X509KeyStorageFlags.MachineKeySet);
                _ = new XmlSigned(doc, cert);

                RestApi valApi = new RestApi(_options.Endpoints.ValidarSemilla);
                string token = await valApi.PostRequest(doc.OuterXml, null, null);

                _logger?.LogDebug("Token obtenido correctamente.");
                return token;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error al obtener token DGII: {Message}", ex.Message);
                return null;
            }
        }
    }
}
