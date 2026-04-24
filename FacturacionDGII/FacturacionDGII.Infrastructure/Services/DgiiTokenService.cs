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
using Newtonsoft.Json;
using Microsoft.Extensions.DependencyInjection;

namespace FacturacionDGII.Infrastructure.Services
{
    /// <summary>
    /// Gestiona la obtención y caché del token de autenticación DGII.
    /// Utiliza IDgiiHttpClient (con Polly) en lugar de RestApi directo.
    /// El caché es por instancia (Scoped), eliminando el problema de campos static.
    /// </summary>
    public sealed class DgiiTokenService : ITokenService
    {
        private readonly DgiiOptions _options;
        private readonly IDgiiHttpClient _httpClient;
        private readonly ILogger<DgiiTokenService>? _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly ICertificatePasswordProtector _certificatePasswordProtector;

        // Caché de tokens por EmpresaId (null = default)
        private readonly System.Collections.Concurrent.ConcurrentDictionary<int?, (string Token, DateTime Expiration)> _tokenCache 
            = new System.Collections.Concurrent.ConcurrentDictionary<int?, (string, DateTime)>();
        
        private readonly System.Collections.Concurrent.ConcurrentDictionary<int?, SemaphoreSlim> _semaphores 
            = new System.Collections.Concurrent.ConcurrentDictionary<int?, SemaphoreSlim>();

        public DgiiTokenService(
            IOptions<DgiiOptions> options,
            IDgiiHttpClient httpClient,
            IServiceProvider serviceProvider,
            ICertificatePasswordProtector certificatePasswordProtector,
            ILogger<DgiiTokenService>? logger = null)
        {
            _options = options.Value;
            _httpClient = httpClient;
            _serviceProvider = serviceProvider;
            _certificatePasswordProtector = certificatePasswordProtector;
            _logger = logger;
        }

        /// <inheritdoc/>
        public async Task<string?> GetTokenAsync() => await GetTokenAsync(null);

        /// <inheritdoc/>
        public async Task<string?> GetTokenAsync(int empresaId) => await GetTokenAsync((int?)empresaId);

        private async Task<string?> GetTokenAsync(int? empresaId)
        {
            // 1. Verificar caché
            if (_tokenCache.TryGetValue(empresaId, out var cached) && DateTime.UtcNow < cached.Expiration)
            {
                return cached.Token;
            }

            // 2. Lock por empresa
            var semaphore = _semaphores.GetOrAdd(empresaId, _ => new SemaphoreSlim(1, 1));
            await semaphore.WaitAsync();
            try
            {
                // Re-check
                if (_tokenCache.TryGetValue(empresaId, out cached) && DateTime.UtcNow < cached.Expiration)
                    return cached.Token;

                // 3. Obtener config (DB o AppSettings)
                string? certPath = _options.CertificatePath;
                string? certPass = ResolveDefaultCertificatePassword();

                if (empresaId.HasValue)
                {
                    using var scope = _serviceProvider.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<FacturacionDGII.Infrastructure.Data.ApplicationDbContext>();
                    var empresa = await db.Empresas.FindAsync(empresaId.Value);
                    
                    if (empresa == null || !empresa.Activa)
                    {
                        _logger?.LogWarning("Empresa ID {Id} no encontrada o inactiva. No se puede obtener token.", empresaId);
                        return null;
                    }

                    certPath = empresa.CertificatePath;
                    certPass = _certificatePasswordProtector.Unprotect(empresa.CertificatePassword);
                }

                if (string.IsNullOrEmpty(certPath)) return null;

                // 4. Solicitar a DGII
                var token = await FetchTokenAsync(certPath, certPass);
                if (!string.IsNullOrEmpty(token))
                {
                    var expiration = DateTime.UtcNow.AddMinutes(50);
                    _tokenCache[empresaId] = (token, expiration);
                    _logger?.LogInformation("Token DGII renovado para Empresa: {EmpId}. Expira: {Expiration:HH:mm}", 
                        empresaId ?? 0, expiration);
                }
                return token;
            }
            finally
            {
                semaphore.Release();
            }
        }

        /// <inheritdoc/>
        public async Task<string?> GetTokenAsync(string certPath, string certPass)
        {
            _logger?.LogInformation("Obteniendo token con certificado explícito: {CertPath}", certPath);
            return await FetchTokenAsync(certPath, certPass);
        }

        /// <inheritdoc/>
        public void InvalidateCache(int? empresaId = null)
        {
            if (empresaId.HasValue)
                _tokenCache.TryRemove(empresaId, out _);
            else
                _tokenCache.Clear();
                
            _logger?.LogInformation("Caché de token DGII invalidado {Scope}.", empresaId.HasValue ? $"para empresa {empresaId}" : "globalmente");
        }

        private async Task<string?> FetchTokenAsync(string? certPath, string? certPass)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(certPath))
                    throw new InvalidOperationException("CertificatePath no configurado en DgiiOptions.");

                _logger?.LogDebug("Solicitando semilla a DGII: {Endpoint}", _options.Endpoints.Semilla);

                // 1. Obtener semilla vía IDgiiHttpClient (con reintentos Polly)
                string semillaXml = await _httpClient.GetStringAsync(
                    _options.Endpoints.Semilla,
                    bearerToken: null,
                    acceptJson: false);

                // 2. Firmar semilla con el certificado
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(semillaXml);

                using var cert = new X509Certificate2(certPath, certPass, X509KeyStorageFlags.MachineKeySet);
                _ = new XmlSigned(doc, cert);

                // 3. Validar semilla firmada y obtener token
                var response = await _httpClient.PostXmlContentAsync(
                    _options.Endpoints.ValidarSemilla,
                    doc.OuterXml,
                    bearerToken: null);

                if (!response.IsSuccess)
                {
                    _logger?.LogWarning("DGII rechazó validación de semilla. Código: {Status} Cuerpo: {Body}",
                        response.StatusCode, response.Body);
                    return null;
                }

                // 4. Extraer token del JSON de respuesta
                var tokenResult = JsonConvert.DeserializeObject<DgiiTokenResponse>(response.Body);
                string? token = tokenResult?.Token;

                if (string.IsNullOrWhiteSpace(token))
                {
                    _logger?.LogWarning("Respuesta de DGII sin campo 'token': {Body}", response.Body);
                    return null;
                }

                _logger?.LogDebug("Token obtenido correctamente.");
                return token;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error al obtener token DGII: {Message}", ex.Message);
                return null;
            }
        }

        private string? ResolveDefaultCertificatePassword()
        {
            if (!string.IsNullOrWhiteSpace(_options.CertificatePasswordEnvVar))
            {
                string? envPassword = Environment.GetEnvironmentVariable(_options.CertificatePasswordEnvVar);
                if (!string.IsNullOrWhiteSpace(envPassword))
                {
                    return envPassword;
                }
            }

            return _options.CertificatePassword;
        }
    }
}
