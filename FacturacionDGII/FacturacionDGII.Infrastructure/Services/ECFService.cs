using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.Schema;
using System.Xml.Linq;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using FacturacionDGII.Core.Interfaces;
using FacturacionDGII.Core.Models;
using FacturacionDGII.Core.Models.ECF;
using FacturacionDGII.Infrastructure.Utils;

namespace FacturacionDGII.Infrastructure.Services
{
    public class ECFService : IECFService
    {
        private static readonly object _lock = new object();
        private static string? _cachedToken;
        private static DateTime _tokenExpiration;
        private readonly DgiiOptions _options;
        private readonly string _xsdDirectory;
        private readonly ILogger<ECFService>? _logger;

        public ECFService(IOptions<DgiiOptions> options, string? xsdDirectory = null, ILogger<ECFService>? logger = null)
        {
            _options = options.Value;
            _xsdDirectory = xsdDirectory ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "XSD");
            _logger = logger;
        }

        public string GenerateXml(EcfBase ecf)
        {
            ValidateRequiredReferenceData(ecf);

            var serializer = new XmlSerializer(ecf.GetType());
            var settings = new XmlWriterSettings
            {
                Indent = true,
                IndentChars = "  ",
                OmitXmlDeclaration = true,
                Encoding = new System.Text.UTF8Encoding(false)
            };

            using var stringWriter = new Utf8StringWriter();
            using var xmlWriter = XmlWriter.Create(stringWriter, settings);

            var namespaces = new XmlSerializerNamespaces();
            namespaces.Add("", "");
            serializer.Serialize(xmlWriter, ecf, namespaces);

            string xml = stringWriter.ToString();
            xml = RemoveEmptyElements(xml);
            xml = MoveFechaHoraFirmaToEnd(xml);
            return NormalizeXmlDeclaration(xml);
        }

        private static void NormalizeCalculatedTotals(EcfBase ecf)
        {
            var encabezadoProperty = ecf.GetType().GetProperty("Encabezado", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            var encabezado = encabezadoProperty?.GetValue(ecf);
            var totalesProperty = encabezado?.GetType().GetProperty("Totales", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            var totales = totalesProperty?.GetValue(encabezado);
            if (totales == null)
            {
                return;
            }

            NormalizeIvaTotal(totales, "MontoGravadoI1", "ITBIS1", "TotalITBIS1");
            NormalizeIvaTotal(totales, "MontoGravadoI2", "ITBIS2", "TotalITBIS2");
            NormalizeIvaTotal(totales, "MontoGravadoI3", "ITBIS3", "TotalITBIS3");

            decimal totalItbis;
            if (ecf is Ecf41)
            {
                totalItbis = ComputeTruncatedIvaTotal(totales);
            }
            else
            {
                totalItbis = SumDecimalProperties(totales, "TotalITBIS1", "TotalITBIS2", "TotalITBIS3");
            }
            if (ecf is Ecf31 || ecf is Ecf33)
            {
                if (totalItbis > 0m)
                {
                    SetStringPropertyIfMissing(totales, "TotalITBIS", FormatDecimal(totalItbis));
                }
            }
            else if (ecf is Ecf34)
            {
                if (HasAnyDecimalValue(totales,
                    "MontoGravadoI1",
                    "MontoGravadoI2",
                    "MontoGravadoI3",
                    "ITBIS1",
                    "ITBIS2",
                    "ITBIS3",
                    "TotalITBIS",
                    "TotalITBIS1",
                    "TotalITBIS2",
                    "TotalITBIS3"))
                {
                    SetStringPropertyIfMissing(totales, "TotalITBIS", FormatDecimal(totalItbis));
                }
            }
            else
            {
                SetStringPropertyIfMissing(totales, "TotalITBIS", FormatDecimal(totalItbis));
            }

        }

        private static decimal ComputeTruncatedIvaTotal(object totales)
        {
            decimal total = 0m;
            total += ComputeIvaProduct(totales, "MontoGravadoI1", "ITBIS1");
            total += ComputeIvaProduct(totales, "MontoGravadoI2", "ITBIS2");
            total += ComputeIvaProduct(totales, "MontoGravadoI3", "ITBIS3");
            return Math.Truncate(total * 100m) / 100m;
        }

        private static decimal ComputeIvaProduct(object totales, string baseProperty, string rateProperty)
        {
            var baseValue = GetDecimalProperty(totales, baseProperty);
            var rateValue = GetDecimalProperty(totales, rateProperty);
            if (!baseValue.HasValue || !rateValue.HasValue)
            {
                return 0m;
            }

            var normalizedRate = rateValue.Value > 1m ? rateValue.Value / 100m : rateValue.Value;
            return baseValue.Value * normalizedRate;
        }

        private static void NormalizeIvaTotal(object totales, string baseProperty, string rateProperty, string totalProperty)
        {
            if (GetDecimalProperty(totales, totalProperty).HasValue)
            {
                return;
            }

            var baseValue = GetDecimalProperty(totales, baseProperty);
            var rateValue = GetDecimalProperty(totales, rateProperty);
            if (!baseValue.HasValue || !rateValue.HasValue)
            {
                return;
            }

            var normalizedRate = rateValue.Value > 1m ? rateValue.Value / 100m : rateValue.Value;
            var total = Math.Round(baseValue.Value * normalizedRate, 2, MidpointRounding.AwayFromZero);
            SetStringPropertyIfPresent(totales, totalProperty, FormatDecimal(total));
        }

        private static decimal? GetDecimalProperty(object target, string propertyName)
        {
            var property = target.GetType().GetProperty(propertyName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            var rawValue = property?.GetValue(target)?.ToString();
            if (string.IsNullOrWhiteSpace(rawValue))
            {
                return null;
            }

            if (decimal.TryParse(rawValue, NumberStyles.Any, CultureInfo.InvariantCulture, out var value) ||
                decimal.TryParse(rawValue, NumberStyles.Any, CultureInfo.CurrentCulture, out value))
            {
                return value;
            }

            return null;
        }

        private static decimal SumDecimalProperties(object target, params string[] propertyNames)
        {
            decimal sum = 0m;
            foreach (var propertyName in propertyNames)
            {
                var value = GetDecimalProperty(target, propertyName);
                if (value.HasValue)
                {
                    sum += value.Value;
                }
            }

            return Math.Round(sum, 2, MidpointRounding.AwayFromZero);
        }

        private static bool HasAnyDecimalValue(object target, params string[] propertyNames)
        {
            foreach (var propertyName in propertyNames)
            {
                if (GetDecimalProperty(target, propertyName).HasValue)
                {
                    return true;
                }
            }

            return false;
        }

        private static void SetStringPropertyIfPresent(object target, string propertyName, string? value)
        {
            if (target == null || string.IsNullOrWhiteSpace(value))
            {
                return;
            }

            var property = target.GetType().GetProperty(propertyName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (property == null || !property.CanWrite || property.PropertyType != typeof(string))
            {
                return;
            }

            property.SetValue(target, value);
        }

        private static void SetStringPropertyIfMissing(object target, string propertyName, string? value)
        {
            if (target == null || string.IsNullOrWhiteSpace(value))
            {
                return;
            }

            var property = target.GetType().GetProperty(propertyName, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
            if (property == null || !property.CanWrite || property.PropertyType != typeof(string))
            {
                return;
            }

            var currentValue = property.GetValue(target)?.ToString();
            if (!string.IsNullOrWhiteSpace(currentValue))
            {
                return;
            }

            property.SetValue(target, value);
        }

        private static string FormatDecimal(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

        private static void ValidateRequiredReferenceData(EcfBase ecf)
        {
            if (ecf is Ecf33 ecf33)
            {
                ValidateReferenceBlock(
                    ecf33.InformacionReferencia,
                    "e-CF 33",
                    new[] { "NCFModificado", "FechaNCFModificado", "CodigoModificacion" });
            }

            if (ecf is Ecf34 ecf34)
            {
                ValidateReferenceBlock(
                    ecf34.InformacionReferencia,
                    "e-CF 34",
                    new[] { "NCFModificado", "FechaNCFModificado", "CodigoModificacion" });
            }
        }

        private static void ValidateReferenceBlock(object? reference, string ecfLabel, string[] requiredProperties)
        {
            if (reference == null)
            {
                throw new InvalidOperationException($"{ecfLabel} requiere la sección InformacionReferencia completa.");
            }

            var missing = requiredProperties
                .Where(propertyName =>
                {
                    var property = reference.GetType().GetProperty(propertyName);
                    var value = property?.GetValue(reference)?.ToString();
                    return string.IsNullOrWhiteSpace(value);
                })
                .ToList();

            if (missing.Count > 0)
            {
                throw new InvalidOperationException(
                    $"{ecfLabel} requiere completar: {string.Join(", ", missing)} en InformacionReferencia.");
            }
        }

        public string GenerateRfceXml(string ecfXml)
        {
            var source = XDocument.Parse(ecfXml, LoadOptions.PreserveWhitespace);
            var root = source.Root ?? throw new InvalidOperationException("XML source is empty.");
            var encabezado = root.Element("Encabezado") ?? throw new InvalidOperationException("XML source missing Encabezado.");
            var idDoc = encabezado.Element("IdDoc") ?? throw new InvalidOperationException("XML source missing IdDoc.");
            var emisor = encabezado.Element("Emisor") ?? throw new InvalidOperationException("XML source missing Emisor.");
            var comprador = encabezado.Element("Comprador");
            var totales = encabezado.Element("Totales") ?? throw new InvalidOperationException("XML source missing Totales.");

            string eNcf = GetElementValue(idDoc, "eNCF") ?? string.Empty;
            string rncEmisor = GetElementValue(emisor, "RNCEmisor") ?? string.Empty;
            string fechaEmision = GetElementValue(emisor, "FechaEmision") ?? string.Empty;
            string codigoSeguridad = CreateRfceSecurityCodeFromSource(source, $"{rncEmisor}|{eNcf}|{fechaEmision}");

            var rfce = new XElement("RFCE",
                new XElement("Encabezado",
                    new XElement("Version", GetElementValue(encabezado, "Version") ?? "1.0"),
                    new XElement("IdDoc",
                        new XElement("TipoeCF", GetElementValue(idDoc, "TipoeCF") ?? "32"),
                        new XElement("eNCF", eNcf),
                        MaybeElement("TipoIngresos", GetElementValue(idDoc, "TipoIngresos")),
                        MaybeElement("TipoPago", GetElementValue(idDoc, "TipoPago")),
                        BuildTablaFormasPago(idDoc.Element("TablaFormasPago"))
                    ),
                    new XElement("Emisor",
                        MaybeElement("RNCEmisor", rncEmisor),
                        MaybeElement("RazonSocialEmisor", GetElementValue(emisor, "RazonSocialEmisor")),
                        MaybeElement("FechaEmision", fechaEmision)
                    ),
                    new XElement("Comprador",
                        MaybeElement("RNCComprador", GetElementValue(comprador, "RNCComprador")),
                        MaybeElement("IdentificadorExtranjero", GetElementValue(comprador, "IdentificadorExtranjero")),
                        MaybeElement("RazonSocialComprador", GetElementValue(comprador, "RazonSocialComprador"))
                    ),
                    new XElement("Totales",
                        MaybeElement("MontoGravadoTotal", GetElementValue(totales, "MontoGravadoTotal")),
                        MaybeElement("MontoGravadoI1", GetElementValue(totales, "MontoGravadoI1")),
                        MaybeElement("MontoGravadoI2", GetElementValue(totales, "MontoGravadoI2")),
                        MaybeElement("MontoGravadoI3", GetElementValue(totales, "MontoGravadoI3")),
                        MaybeElement("MontoExento", GetElementValue(totales, "MontoExento")),
                        MaybeElement("TotalITBIS", GetElementValue(totales, "TotalITBIS")),
                        MaybeElement("TotalITBIS1", GetElementValue(totales, "TotalITBIS1")),
                        MaybeElement("TotalITBIS2", GetElementValue(totales, "TotalITBIS2")),
                        MaybeElement("TotalITBIS3", GetElementValue(totales, "TotalITBIS3")),
                        MaybeElement("MontoImpuestoAdicional", GetElementValue(totales, "MontoImpuestoAdicional")),
                        BuildImpuestosAdicionales(totales.Element("ImpuestosAdicionales")),
                        MaybeElement("MontoTotal", GetElementValue(totales, "MontoTotal")),
                        MaybeElement("MontoNoFacturable", GetElementValue(totales, "MontoNoFacturable")),
                        MaybeElement("MontoPeriodo", GetElementValue(totales, "MontoPeriodo"))
                    ),
                    new XElement("CodigoSeguridadeCF", codigoSeguridad)
                )
            );

            var unsignedXml = NormalizeXmlDeclaration(rfce.ToString());
            return SignXml(unsignedXml, validateXsd: false);
        }

        private static string RemoveEmptyElements(string xml)
        {
            var doc = XDocument.Parse(xml, LoadOptions.PreserveWhitespace);
            if (doc.Root == null)
            {
                return xml;
            }

            RemoveEmptyElementsRecursive(doc.Root);
            return doc.ToString();
        }

        private static void RemoveEmptyElementsRecursive(XElement element)
        {
            foreach (var child in element.Elements().ToList())
            {
                RemoveEmptyElementsRecursive(child);
            }

            if (!element.HasElements)
            {
                var value = element.Value?.Trim();
                if (string.IsNullOrEmpty(value))
                {
                    element.Remove();
                }
            }
        }

        private static string MoveFechaHoraFirmaToEnd(string xml)
        {
            var doc = XDocument.Parse(xml, LoadOptions.PreserveWhitespace);
            var root = doc.Root;

            if (root == null)
            {
                return xml;
            }

            var fechaHoraFirma = root.Element("FechaHoraFirma");
            if (fechaHoraFirma == null)
            {
                return xml;
            }

            fechaHoraFirma.Remove();
            root.Add(fechaHoraFirma);

            return doc.ToString();
        }

        private static string CreateRfceSecurityCodeFromSource(XDocument source, string fallbackSeed)
        {
            XNamespace ds = "http://www.w3.org/2000/09/xmldsig#";
            string? signatureValue = source.Root?
                .Descendants(ds + "SignatureValue")
                .Select(node => node.Value?.Trim())
                .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value));

            if (!string.IsNullOrWhiteSpace(signatureValue))
            {
                // Just take first 6 characters of the signature
                return signatureValue.Length >= 6 ? signatureValue[..6] : signatureValue;
            }

            return CreateSecurityCode(fallbackSeed);
        }

        private static string NormalizeXmlDeclaration(string xml)
        {
            if (string.IsNullOrWhiteSpace(xml))
            {
                return xml;
            }

            var normalized = xml.TrimStart();
            normalized = normalized.Replace("<?xml version=\"1.0\" encoding=\"utf-8\"?>", "<?xml version=\"1.0\"?>", StringComparison.OrdinalIgnoreCase);
            normalized = normalized.Replace("<?xml version=\"1.0\" encoding=\"utf-16\"?>", "<?xml version=\"1.0\"?>", StringComparison.OrdinalIgnoreCase);

            if (!normalized.StartsWith("<?xml", StringComparison.OrdinalIgnoreCase))
            {
                normalized = "<?xml version=\"1.0\"?>" + Environment.NewLine + normalized;
            }

            return normalized;
        }

        public async Task<string> GetToken()
        {
            lock (_lock)
            {
                if (!string.IsNullOrEmpty(_cachedToken) && DateTime.UtcNow < _tokenExpiration)
                {
                    return _cachedToken;
                }
            }

            var token = await GetToken(_options.CertificatePath, _options.CertificatePassword);
            lock (_lock)
            {
                if (!string.IsNullOrEmpty(token))
                {
                    _cachedToken = token;
                    _tokenExpiration = DateTime.UtcNow.AddMinutes(50);
                }
            }
            return token!;
        }

        public async Task<string> GetToken(string certPath, string certPass)
        {
            try
            {
                _logger?.LogInformation("Obteniendo token de DGII...");

                // Get seed from DGII
                RestApi authApi = new RestApi(_options.Endpoints.Semilla);
                await authApi.GetRequest(null, null);
                string semillaXml = authApi.response;
                _logger?.LogDebug("Seed obtenida de DGII");

                // Sign the seed XML
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(semillaXml);
                X509Certificate2 cert = new X509Certificate2(certPath, certPass, X509KeyStorageFlags.MachineKeySet);
                _ = new XmlSigned(doc, cert);
                _logger?.LogDebug("Seed firmada con certificado");

                // Send signed seed to get token (send as string, not file)
                RestApi valApi = new RestApi(_options.Endpoints.ValidarSemilla);
                string token = await valApi.PostRequest(doc.OuterXml, null, null);
                _logger?.LogInformation("Token obtenido exitosamente");

                return token;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error obteniendo token: {Message}", ex.Message);
                return null;
            }
        }

        public async Task<SendResponse> SignAndSend(string xmlContent, string fileName)
        {
            return await SignAndSendInternal(xmlContent, fileName, _options.Endpoints.Recepcion);
        }

        public async Task<SendResponse> SignAndSendResumenConsumo(string xmlContent, string fileName)
        {
            var endpoint = !string.IsNullOrWhiteSpace(_options.Endpoints.RecepcionResumenConsumo)
                ? _options.Endpoints.RecepcionResumenConsumo
                : _options.Endpoints.Recepcion;

            return await SignAndSendInternal(xmlContent, fileName, endpoint);
        }

        public async Task<SendResponse> SendSignedAprobacionComercial(string signedXmlContent, string fileName)
        {
            string tempFile = null;
            try
            {
                string token = await GetToken();
                tempFile = Path.Combine(Path.GetTempPath(), fileName);
                await File.WriteAllTextAsync(tempFile, NormalizeXmlDeclaration(signedXmlContent), new UTF8Encoding(false));

                RestApi sendApi = new RestApi(_options.Endpoints.AprobacionComercial);
                string result = await sendApi.PostRequest(tempFile, token, null);
                string rawResponse = sendApi.response;

                dynamic? json = string.IsNullOrWhiteSpace(rawResponse) ? null : JsonConvert.DeserializeObject(rawResponse);
                string? code = json?.codigo?.ToString();
                string? state = json?.estado?.ToString();
                string? trackId = json?.trackId?.ToString();
                bool isSuccess = string.Equals(code, "1", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(code, "01", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(state, "Aceptado", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(state, "OK", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(state, "Recibido", StringComparison.OrdinalIgnoreCase)
                    || (!string.IsNullOrWhiteSpace(state) && state.Contains("Aprobada", StringComparison.OrdinalIgnoreCase));

                return new SendResponse
                {
                    IsSuccess = isSuccess,
                    TrackId = trackId,
                    SignedXml = signedXmlContent,
                    ErrorMessage = isSuccess ? null : (!string.IsNullOrWhiteSpace(rawResponse) ? rawResponse : result),
                    RawResponse = rawResponse
                };
            }
            catch (Exception ex)
            {
                return new SendResponse
                {
                    IsSuccess = false,
                    TrackId = null,
                    SignedXml = signedXmlContent,
                    ErrorMessage = ex.Message,
                    RawResponse = null
                };
            }
            finally
            {
                if (!string.IsNullOrEmpty(tempFile) && File.Exists(tempFile))
                {
                    File.Delete(tempFile);
                }
            }
        }

        private async Task<SendResponse> SignAndSendInternal(string xmlContent, string fileName, string endpoint)
        {
            string tempFile = null;
            try
            {
                var isResumenEndpoint = endpoint.Contains("recepcionfc", StringComparison.OrdinalIgnoreCase);
                string token = await GetToken();

                // Sign XML
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(xmlContent);
                X509Certificate2 cert = new X509Certificate2(_options.CertificatePath, _options.CertificatePassword, X509KeyStorageFlags.MachineKeySet);
                _ = new XmlSigned(doc, cert);

                // Save signed XML to temp file
                tempFile = Path.Combine(Path.GetTempPath(), fileName);

                // Save with proper UTF-8 encoding and XML declaration
                var xmlSettings = new XmlWriterSettings
                {
                    Indent = true,
                    IndentChars = "  ",
                    OmitXmlDeclaration = false,
                    Encoding = new System.Text.UTF8Encoding(false)
                };

                using (var sw = new StreamWriter(tempFile, false, new System.Text.UTF8Encoding(false)))
                {
                    using (var xw = XmlWriter.Create(sw, xmlSettings))
                    {
                        doc.Save(xw);
                    }
                }

                var signedContent = NormalizeXmlDeclaration(await File.ReadAllTextAsync(tempFile));
                await File.WriteAllTextAsync(tempFile, signedContent, new UTF8Encoding(false));

                // Send to DGII
                RestApi sendApi = new RestApi(endpoint);
                string trackId = await sendApi.PostRequest(tempFile, token, null);

                if (isResumenEndpoint)
                {
                    var rawResponse = sendApi.response;
                    dynamic? json = string.IsNullOrWhiteSpace(rawResponse) ? null : JsonConvert.DeserializeObject(rawResponse);
                    var codigo = json?.codigo?.ToString();
                    var estado = json?.estado?.ToString();
                    var isSuccess = string.Equals(codigo, "1", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(estado, "Aceptado", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(estado, "Recibido", StringComparison.OrdinalIgnoreCase);

                    return new SendResponse
                    {
                        IsSuccess = isSuccess,
                        TrackId = null,
                        SignedXml = signedContent,
                        ErrorMessage = isSuccess ? null : (rawResponse ?? trackId),
                        RawResponse = rawResponse
                    };
                }

                if (string.IsNullOrWhiteSpace(trackId)
                    || trackId.StartsWith("Error:", StringComparison.OrdinalIgnoreCase)
                    || trackId.StartsWith("TrackId not found", StringComparison.OrdinalIgnoreCase))
                {
                    return new SendResponse
                    {
                        IsSuccess = false,
                        TrackId = null,
                        SignedXml = signedContent,
                        ErrorMessage = trackId,
                        RawResponse = sendApi.response
                    };
                }

                return new SendResponse
                {
                    IsSuccess = true,
                    TrackId = trackId,
                    SignedXml = signedContent,
                    ErrorMessage = null,
                    RawResponse = sendApi.response
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error signing/sending: {ex.Message}");
                return new SendResponse
                {
                    IsSuccess = false,
                    TrackId = null,
                    SignedXml = null,
                    ErrorMessage = ex.Message,
                    RawResponse = null
                };
            }
            finally
            {
                if (!string.IsNullOrEmpty(tempFile) && File.Exists(tempFile))
                {
                    File.Delete(tempFile);
                }
            }
        }

        public async Task<string> CheckStatus(string token, string trackId)
        {
            try
            {
                RestApi statusApi = new RestApi(_options.Endpoints.ConsultaResultado);
                await statusApi.GetRequest(token, trackId);
                return statusApi.response;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking status: {ex.Message}");
                return null;
            }
        }

        public string SignXml(string xmlContent, bool validateXsd = false)
        {
            try
            {
                _logger?.LogInformation("Iniciando firma de XML...");

                // NO validar XSD antes de firmar - el XML sin firmar siempre fallará
                // La validación XSD se hace después de firmar si es necesario

                XmlDocument doc = new XmlDocument();
                doc.LoadXml(xmlContent);
                X509Certificate2 cert = new X509Certificate2(_options.CertificatePath, _options.CertificatePassword, X509KeyStorageFlags.MachineKeySet);
                _ = new XmlSigned(doc, cert);
                _logger?.LogInformation("XML firmado exitosamente");

                // Return properly formatted XML with declaration
                var settings = new XmlWriterSettings
                {
                    Indent = true,
                    OmitXmlDeclaration = false,
                    Encoding = new System.Text.UTF8Encoding(false)
                };

                using var stringWriter = new Utf8StringWriter();
                using var xmlWriter = XmlWriter.Create(stringWriter, settings);
                doc.Save(xmlWriter);
                return NormalizeXmlDeclaration(stringWriter.ToString());
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error firmando XML: {Message}", ex.Message);
                Console.WriteLine($"Error signing XML: {ex.Message}");
                throw; // Re-lanzar para que el caller sepa que falló
            }
        }

        /// <summary>
        /// Valida un XML contra el esquema XSD oficial de la DGII
        /// </summary>
        public XsdValidationResult ValidateAgainstXsd(string xmlContent, string ecfType)
        {
            var result = new XsdValidationResult { IsValid = true };
            _logger?.LogDebug("Validando XML contra XSD para eCF-{ECFType}", ecfType);

            try
            {
                // Obtener path del XSD según tipo de eCF
                string xsdPath = GetXsdPath(ecfType);

                if (!File.Exists(xsdPath))
                {
                    _logger?.LogWarning("XSD no encontrado: {XsdPath}", xsdPath);
                    result.IsValid = false;
                    result.Errors.Add($"XSD no encontrado para eCF-{ecfType}: {xsdPath}");
                    return result;
                }

                // Cargar esquema XSD
                var schemas = new XmlSchemaSet();
                schemas.Add("", xsdPath);

                // Configurar validación
                var settings = new XmlReaderSettings
                {
                    ValidationType = ValidationType.Schema,
                    Schemas = schemas
                };

                settings.ValidationEventHandler += (sender, e) =>
                {
                    result.IsValid = false;
                    _logger?.LogError("Error de validación XSD: {Message}", e.Message);
                    result.Errors.Add($"{e.Severity}: {e.Message}");
                };

                // Validar XML
                using (var reader = XmlReader.Create(new StringReader(xmlContent), settings))
                {
                    while (reader.Read()) { }
                }

                if (result.IsValid)
                {
                    _logger?.LogInformation("XML válido según esquema eCF-{ECFType}", ecfType);
                    result.Message = $"XML válido según esquema eCF-{ecfType}";
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Excepción validando XSD: {Message}", ex.Message);
                result.IsValid = false;
                result.Errors.Add($"Error validando XSD: {ex.Message}");
            }

            return result;
        }

        /// <summary>
        /// Obtiene la ruta del archivo XSD según el tipo de eCF
        /// </summary>
        private string GetXsdPath(string ecfType)
        {
            string xsdFileName = ecfType switch
            {
                "31" => "e-CF 31 v.1.0.xsd",
                "32" => "e-CF 32 v.1.0.xsd",
                "33" => "e-CF 33 v.1.0.xsd",
                "34" => "e-CF 34 v.1.0.xsd",
                "41" => "e-CF 41 v.1.0.xsd",
                "43" => "e-CF 43 v.1.0.xsd",
                "44" => "e-CF 44 v.1.0.xsd",
                "45" => "e-CF 45 v.1.0.xsd",
                "46" => "e-CF 46 v.1.0.xsd",
                "47" => "e-CF 47 v.1.0.xsd",
                "ACECF" => "ACECF v.1.0.xsd",
                "RFCE32" => "RFCE 32 v.1.0.xsd",
                "RFCE" => "RFCE 32 v.1.0.xsd",
                "RFCE32SIGNED" => "RFCE 32 firmado v.1.0.xsd",
                "RFCE_SIGNED" => "RFCE 32 firmado v.1.0.xsd",
                _ => $"e-CF {ecfType} v.1.0.xsd"
            };

            return Path.Combine(_xsdDirectory, xsdFileName);
        }

        private sealed class Utf8StringWriter : StringWriter
        {
            public override Encoding Encoding => new UTF8Encoding(false);
        }

        /// <summary>
        /// Extrae el tipo de eCF del contenido XML
        /// </summary>
        public string GetEcfTypeFromXml(string xmlContent)
        {
            try
            {
                var doc = new XmlDocument();
                doc.LoadXml(xmlContent);

                // Buscar TipoeCF en el XML
                var tipoeCFNode = doc.SelectSingleNode("//TipoeCF");
                if (tipoeCFNode != null && !string.IsNullOrEmpty(tipoeCFNode.InnerText))
                {
                    return tipoeCFNode.InnerText;
                }

                // Si no encuentra, intentar con eNCF (segundo dígito)
                var encfNode = doc.SelectSingleNode("//eNCF");
                if (encfNode != null && encfNode.InnerText.Length >= 3)
                {
                    return encfNode.InnerText.Substring(1, 2);
                }

                return "31"; // Default
            }
            catch
            {
                return "31";
            }
        }

        private static XElement? BuildTablaFormasPago(XElement? tablaFormasPago)
        {
            if (tablaFormasPago == null)
            {
                return null;
            }

            var formas = tablaFormasPago.Elements("FormaDePago")
                .Select(forma => new XElement("FormaDePago",
                    MaybeElement("FormaPago", GetElementValue(forma, "FormaPago")),
                    MaybeElement("MontoPago", GetElementValue(forma, "MontoPago"))))
                .Where(x => x.HasElements)
                .ToList();

            return formas.Any() ? new XElement("TablaFormasPago", formas) : null;
        }

        private static XElement? BuildImpuestosAdicionales(XElement? impuestosAdicionales)
        {
            if (impuestosAdicionales == null)
            {
                return null;
            }

            var items = impuestosAdicionales.Elements("ImpuestoAdicional")
                .Select(impuesto => new XElement("ImpuestoAdicional",
                    MaybeElement("TipoImpuesto", GetElementValue(impuesto, "TipoImpuesto")),
                    MaybeElement("MontoImpuestoSelectivoConsumoEspecifico", GetElementValue(impuesto, "MontoImpuestoSelectivoConsumoEspecifico")),
                    MaybeElement("MontoImpuestoSelectivoConsumoAdvalorem", GetElementValue(impuesto, "MontoImpuestoSelectivoConsumoAdvalorem")),
                    MaybeElement("OtrosImpuestosAdicionales", GetElementValue(impuesto, "OtrosImpuestosAdicionales"))))
                .Where(x => x.HasElements)
                .ToList();

            return items.Any() ? new XElement("ImpuestosAdicionales", items) : null;
        }

        private static string? GetElementValue(XElement? parent, string name)
        {
            var value = parent?.Element(name)?.Value?.Trim();
            return string.IsNullOrWhiteSpace(value) ? null : value;
        }

        private static XElement? MaybeElement(string name, string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            return new XElement(name, value);
        }

        private static string CreateSecurityCode(string seed)
        {
            using var sha = SHA256.Create();
            var hash = sha.ComputeHash(Encoding.UTF8.GetBytes(seed));
            var base64 = Convert.ToBase64String(hash);
            var normalized = new string(base64.Where(char.IsLetterOrDigit).ToArray());
            return normalized.Length >= 6 ? normalized[..6] : BitConverter.ToString(hash).Replace("-", string.Empty)[..6];
        }
    }
}
