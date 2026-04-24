using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using FacturacionDGII.Core.Interfaces;
using FacturacionDGII.Core.Models;
using FacturacionDGII.Infrastructure.Utils;
using Microsoft.Extensions.DependencyInjection;

namespace FacturacionDGII.Infrastructure.Services
{
    /// <summary>
    /// Firma documentos XML con el certificado digital DGII (.p12) usando RSA-SHA256.
    /// Implementa el perfil de firma enveloped exigido por la DGII.
    /// </summary>
    public sealed class DgiiXmlSignerService : IDgiiXmlSigner
    {
        private readonly DgiiOptions _options;
        private readonly ILogger<DgiiXmlSignerService>? _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly ICertificatePasswordProtector _certificatePasswordProtector;

        public DgiiXmlSignerService(
            IOptions<DgiiOptions> options, 
            IServiceProvider serviceProvider,
            ICertificatePasswordProtector certificatePasswordProtector,
            ILogger<DgiiXmlSignerService>? logger = null)
        {
            _options = options.Value;
            _serviceProvider = serviceProvider;
            _certificatePasswordProtector = certificatePasswordProtector;
            _logger = logger;
        }

        /// <inheritdoc/>
        public string Sign(string xmlContent)
        {
            if (string.IsNullOrWhiteSpace(_options.CertificatePath))
                throw new InvalidOperationException("CertificatePath no configurado en DgiiOptions.");

            return Sign(xmlContent, _options.CertificatePath, ResolveDefaultCertificatePassword());
        }

        /// <inheritdoc/>
        public string Sign(string xmlContent, int empresaId)
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<FacturacionDGII.Infrastructure.Data.ApplicationDbContext>();
            var empresa = db.Empresas.Find(empresaId);
            
            if (empresa == null || string.IsNullOrEmpty(empresa.CertificatePath))
            {
                _logger?.LogWarning("No se encontró certificado para Empresa ID {Id}. Usando default.", empresaId);
                return Sign(xmlContent);
            }

            return Sign(xmlContent, empresa.CertificatePath, _certificatePasswordProtector.Unprotect(empresa.CertificatePassword) ?? string.Empty);
        }

        /// <inheritdoc/>
        public string Sign(string xmlContent, string certPath, string certPass)
        {
            try
            {
                _logger?.LogInformation("Firmando XML con certificado: {CertPath}", certPath);

                var doc = new XmlDocument();
                doc.LoadXml(xmlContent);

                using var cert = new X509Certificate2(certPath, certPass, X509KeyStorageFlags.MachineKeySet);
                _ = new XmlSigned(doc, cert);

                var settings = new XmlWriterSettings
                {
                    Indent = true,
                    OmitXmlDeclaration = false,
                    Encoding = new UTF8Encoding(false)
                };

                using var sw = new Utf8StringWriter();
                using var xw = XmlWriter.Create(sw, settings);
                doc.Save(xw);

                string signed = NormalizeXmlDeclaration(sw.ToString());
                _logger?.LogInformation("XML firmado correctamente.");
                return signed;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error firmando XML: {Message}", ex.Message);
                throw;
            }
        }

        private string ResolveDefaultCertificatePassword()
        {
            if (!string.IsNullOrWhiteSpace(_options.CertificatePasswordEnvVar))
            {
                var envPassword = Environment.GetEnvironmentVariable(_options.CertificatePasswordEnvVar);
                if (!string.IsNullOrWhiteSpace(envPassword))
                {
                    return envPassword;
                }
            }

            return _options.CertificatePassword;
        }

        private static string NormalizeXmlDeclaration(string xml)
        {
            if (xml.StartsWith("<?xml", StringComparison.OrdinalIgnoreCase))
            {
                int idx = xml.IndexOf("?>", StringComparison.Ordinal);
                if (idx >= 0)
                    xml = "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + xml[(idx + 2)..];
            }
            return xml;
        }

        private sealed class Utf8StringWriter : StringWriter
        {
            public override Encoding Encoding => new UTF8Encoding(false);
        }
    }
}
