using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using ClosedXML.Excel;
using FacturacionDGII.Core.Interfaces;
using FacturacionDGII.Core.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using FacturacionDGII.Infrastructure.Data;

namespace FacturacionDGII.Infrastructure.Services
{
    public class RfceDocumentService : IRfceDocumentService
    {
        private readonly IECFService _ecfService;
        private readonly IDgiiXmlSigner _xmlSigner;
        private readonly ApplicationDbContext _context;
        private readonly IStorageService _storageService;
        private readonly ILogger<RfceDocumentService>? _logger;
        private readonly string _sourceXmlBasePath;
        private readonly string _rfceBasePath;

        public RfceDocumentService(
            IECFService ecfService,
            IDgiiXmlSigner xmlSigner,
            ApplicationDbContext context,
            IStorageService storageService,
            IOptions<DgiiOptions> options,
            ILogger<RfceDocumentService>? logger = null)
        {
            _ecfService = ecfService;
            _xmlSigner = xmlSigner;
            _context = context;
            _storageService = storageService;
            _logger = logger;
            _sourceXmlBasePath = Path.IsPathRooted(options.Value.StoragePath)
                ? options.Value.StoragePath
                : Path.Combine(Directory.GetCurrentDirectory(), options.Value.StoragePath);
            _rfceBasePath = Path.IsPathRooted(options.Value.RfceStoragePath)
                ? options.Value.RfceStoragePath
                : Path.Combine(Directory.GetCurrentDirectory(), options.Value.RfceStoragePath);
        }

        public async Task<int> GenerateFromExcelAsync(string excelPath)
        {
            if (!File.Exists(excelPath))
            {
                throw new FileNotFoundException("Excel file not found.", excelPath);
            }

            await ClearAsync();

            using var workbook = new XLWorkbook(excelPath);
            var worksheet = workbook.Worksheets.FirstOrDefault(ws =>
                ws.Name.Equals("RFCE", StringComparison.OrdinalIgnoreCase));

            if (worksheet == null)
            {
                _logger?.LogInformation("No RFCE worksheet found in uploaded Excel.");
                return 0;
            }

            var rows = worksheet.RowsUsed().ToList();
            if (rows.Count <= 1)
            {
                return 0;
            }

            var headerRow = rows.First();
            var colMap = BuildColumnMap(headerRow);
            var dataRows = rows.Skip(1);
            var generatedCount = 0;

            foreach (var row in dataRows)
            {
                if (!RowHasData(row, colMap))
                {
                    continue;
                }

                var values = ExtractRowValues(row, colMap);
                if (!IsEligibleRfceRow(values))
                {
                    continue;
                }

                string rnc = values.GetValueOrDefault("RNCEmisor") ?? "000000000";

                // Resolver empresaId por RNC
                var empresa = _context.Empresas.FirstOrDefault(e => e.Rnc == rnc && e.Activa);
                int? empresaId = empresa?.Id;

                string injectedSecurityCode = ResolveInjectedSecurityCode(values);
                string xml = BuildRfceXml(values, injectedSecurityCode);

                // Firmar con el certificado de la empresa si existe
                string signedXml = empresaId.HasValue
                    ? _xmlSigner.Sign(xml, empresaId.Value)
                    : _ecfService.SignXml(xml, validateXsd: false);
                var validation = _ecfService.ValidateAgainstXsd(signedXml, "RFCE32SIGNED");
                if (!validation.IsValid)
                {
                    _logger?.LogWarning(
                        "Skipping RFCE row {ENcf}. XML is not valid against XSD: {Errors}",
                        values.GetValueOrDefault("ENCF"),
                        string.Join(" | ", validation.Errors));
                    continue;
                }

                string encf = values.GetValueOrDefault("ENCF") ?? values.GetValueOrDefault("eNCF") ?? "RFCE";
                string fileName = $"{rnc}{encf}.xml";
                // Nueva estructura: StoredRFCEs/{RNC}/filename.xml
                await _storageService.SaveXmlAsync(
                    fileName,
                    signedXml,
                    rnc,
                    DocumentType.RFCE);

                generatedCount++;
            }

            return generatedCount;
        }

        public async Task<IReadOnlyList<RfceDocumentInfo>> ListAsync()
        {
            var results = new List<RfceDocumentInfo>();

            // Busca en la carpeta RFCEs de cada empresa
            var rncFolders = Directory.Exists(_rfceBasePath)
                ? Directory.GetDirectories(_rfceBasePath)
                : Array.Empty<string>();

            var sequence = 1;
            foreach (var rncFolder in rncFolders)
            {
                var files = Directory.EnumerateFiles(rncFolder, "*.xml", SearchOption.TopDirectoryOnly)
                    .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                foreach (var filePath in files)
                {
                    try
                    {
                        var xml = await File.ReadAllTextAsync(filePath);
                        var doc = XDocument.Parse(xml);
                        var encabezado = doc.Root?.Element("Encabezado");
                        var idDoc = encabezado?.Element("IdDoc");
                        var emisor = encabezado?.Element("Emisor");
                        var totales = encabezado?.Element("Totales");
                        var fileInfo = new FileInfo(filePath);
                        var rncEmisor = CleanValue(emisor?.Element("RNCEmisor")?.Value) ?? string.Empty;

                        results.Add(new RfceDocumentInfo
                        {
                            Sequence = sequence,
                            ENcf = CleanValue(idDoc?.Element("eNCF")?.Value) ?? string.Empty,
                            TipoEcf = CleanValue(idDoc?.Element("TipoeCF")?.Value) ?? "32",
                            RncEmisor = rncEmisor,
                            RazonSocialEmisor = CleanValue(emisor?.Element("RazonSocialEmisor")?.Value),
                            FechaEmision = CleanValue(emisor?.Element("FechaEmision")?.Value),
                            MontoTotal = ParseDecimal(CleanValue(totales?.Element("MontoTotal")?.Value)),
                            FileName = fileInfo.Name,
                            FilePath = fileInfo.FullName,
                            CreatedAt = fileInfo.CreationTime,
                            EmpresaId = GetEmpresaIdByRnc(rncEmisor)
                        });
                        sequence++;
                    }
                    catch (Exception ex)
                    {
                        _logger?.LogWarning(ex, "Skipping unreadable RFCE file {FilePath}", filePath);
                    }
                }
            }

            return results.OrderBy(r => r.Sequence).ToList();
        }

        public async Task<RfceDocumentInfo?> GetByEncfAsync(string encf)
        {
            var normalized = NormalizeEncf(encf);
            var docs = await ListAsync();
            return docs.FirstOrDefault(doc => NormalizeEncf(doc.ENcf) == normalized);
        }

        public async Task<string?> GetXmlContentAsync(string encf)
        {
            var doc = await GetByEncfAsync(encf);
            if (doc == null || string.IsNullOrWhiteSpace(doc.FilePath) || !File.Exists(doc.FilePath))
            {
                return null;
            }

            return await File.ReadAllTextAsync(doc.FilePath);
        }

        public Task<int> ClearAsync()
        {
            if (!Directory.Exists(_rfceBasePath))
            {
                return Task.FromResult(0);
            }

            var deletedCount = 0;
            foreach (var filePath in Directory.EnumerateFiles(_rfceBasePath, "*.xml", SearchOption.AllDirectories))
            {
                try
                {
                    File.Delete(filePath);
                    deletedCount++;
                }
                catch (Exception ex)
                {
                    _logger?.LogWarning(ex, "No se pudo borrar RFCE {FilePath}", filePath);
                }
            }

            return Task.FromResult(deletedCount);
        }

        public async Task<string> GenerateRfceFromEcfXmlAsync(string signedEcfXml)
        {
            var doc = XDocument.Parse(signedEcfXml);
            Dictionary<string, string?> values = ExtractValuesFromEcfXml(doc);
            string securityCode = ExtractSecurityCodeFromEcfXml(doc);
            
            return BuildRfceXml(values, securityCode);
        }

        public async Task<(int signed, int generated)> ProcessSimulationFilesAsync(string sourceDir, string signsDir, string rfceDir, string paso4Dir)
        {
            if (!Directory.Exists(sourceDir)) throw new DirectoryNotFoundException($"Source directory not found: {sourceDir}");
            if (!Directory.Exists(signsDir)) Directory.CreateDirectory(signsDir);
            if (!Directory.Exists(rfceDir)) Directory.CreateDirectory(rfceDir);
            
            // Cleanup target RFCE dir to avoid stale files
            foreach (var f in Directory.GetFiles(rfceDir, "*.xml")) File.Delete(f);

            var files = Directory.GetFiles(sourceDir, "*.xml");
            int signedCount = 0;
            int rfceCount = 0;

            foreach (var file in files)
            {
                string rawContent = await File.ReadAllTextAsync(file);
                
                // 1. Sign ECF
                string signedEcfXml = _ecfService.SignXml(rawContent);
                string signedPath = Path.Combine(signsDir, Path.GetFileName(file));
                await File.WriteAllTextAsync(signedPath, signedEcfXml, System.Text.Encoding.UTF8);
                signedCount++;

                // 2. Extract info for RFCE decision
                var doc = XDocument.Parse(signedEcfXml);
                var tipoeCf = CleanValue(doc.Root?.Element("Encabezado")?.Element("IdDoc")?.Element("TipoeCF")?.Value);
                var encf = CleanValue(doc.Root?.Element("Encabezado")?.Element("IdDoc")?.Element("eNCF")?.Value);
                var montoTotalStr = CleanValue(doc.Root?.Element("Encabezado")?.Element("Totales")?.Element("MontoTotal")?.Value);
                decimal.TryParse(montoTotalStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal montoTotal);

                bool isEligible = tipoeCf == "32" && montoTotal < 250000;

                if (isEligible)
                {
                    // 3. Generate and Save RFCE
                    string rfceXml = await GenerateRfceFromEcfXmlAsync(signedEcfXml);
                    string rfceFileName = Path.GetFileName(file).Replace(".xml", "_RFCE.xml");
                    string rfcePath = Path.Combine(rfceDir, rfceFileName);
                    await File.WriteAllTextAsync(rfcePath, rfceXml, System.Text.Encoding.UTF8);
                    rfceCount++;

                    // 4. Replication to Paso4 if requested
                    if (!string.IsNullOrEmpty(paso4Dir) && Directory.Exists(paso4Dir) && !string.IsNullOrEmpty(encf))
                    {
                        string ncfFolder = Path.Combine(paso4Dir, encf);
                        if (Directory.Exists(ncfFolder))
                        {
                            File.Copy(rfcePath, Path.Combine(ncfFolder, rfceFileName), true);
                        }
                    }
                }

                // 5. Always replicate signed ECF to Paso4 if requested
                if (!string.IsNullOrEmpty(paso4Dir) && Directory.Exists(paso4Dir) && !string.IsNullOrEmpty(encf))
                {
                    string ncfFolder = Path.Combine(paso4Dir, encf);
                    if (Directory.Exists(ncfFolder))
                    {
                        File.Copy(signedPath, Path.Combine(ncfFolder, Path.GetFileName(file)), true);
                    }
                }
            }

            return (signedCount, rfceCount);
        }

        private static Dictionary<string, string?> ExtractValuesFromEcfXml(XDocument doc)
        {
            var values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            var header = doc.Root?.Element("Encabezado");
            var idDoc = header?.Element("IdDoc");
            var emisor = header?.Element("Emisor");
            var comprador = header?.Element("Comprador");
            var totales = header?.Element("Totales");

            values["Version"] = doc.Root?.Attribute("version")?.Value ?? "1.0";
            values["TipoeCF"] = idDoc?.Element("TipoeCF")?.Value;
            values["ENCF"] = idDoc?.Element("eNCF")?.Value;
            values["TipoIngresos"] = idDoc?.Element("TipoIngresos")?.Value;
            values["TipoPago"] = idDoc?.Element("TipoPago")?.Value;

            values["RNCEmisor"] = emisor?.Element("RNCEmisor")?.Value;
            values["RazonSocialEmisor"] = emisor?.Element("RazonSocialEmisor")?.Value;
            values["FechaEmision"] = emisor?.Element("FechaEmision")?.Value;

            values["RNCComprador"] = comprador?.Element("RNCComprador")?.Value;
            values["IdentificadorExtranjero"] = comprador?.Element("IdentificadorExtranjero")?.Value;
            values["RazonSocialComprador"] = comprador?.Element("RazonSocialComprador")?.Value;

            values["MontoGravadoTotal"] = totales?.Element("MontoGravadoTotal")?.Value;
            values["MontoGravadoI1"] = totales?.Element("MontoGravadoI1")?.Value;
            values["MontoGravadoI2"] = totales?.Element("MontoGravadoI2")?.Value;
            values["MontoGravadoI3"] = totales?.Element("MontoGravadoI3")?.Value;
            values["MontoExento"] = totales?.Element("MontoExento")?.Value;
            values["TotalITBIS"] = totales?.Element("TotalITBIS")?.Value;
            values["TotalITBIS1"] = totales?.Element("TotalITBIS1")?.Value;
            values["TotalITBIS2"] = totales?.Element("TotalITBIS2")?.Value;
            values["TotalITBIS3"] = totales?.Element("TotalITBIS3")?.Value;
            values["MontoImpuestoAdicional"] = totales?.Element("MontoImpuestoAdicional")?.Value;
            values["MontoTotal"] = totales?.Element("MontoTotal")?.Value;
            values["MontoNoFacturable"] = totales?.Element("MontoNoFacturable")?.Value;
            values["MontoPeriodo"] = totales?.Element("MontoPeriodo")?.Value;

            // Note: TablaFormasPago and ImpuestosAdicionales extraction would be more complex
            // but for simple splitting, these are often enough. 
            // If needed, we could traverse the XML structure more deeply.

            return values;
        }

        private string ExtractSecurityCodeFromEcfXml(XDocument doc)
        {
            XNamespace ds = "http://www.w3.org/2000/09/xmldsig#";
            string? sigValue = doc.Root?
                .Descendants(ds + "SignatureValue")
                .Select(n => CleanValue(n.Value))
                .FirstOrDefault(v => !string.IsNullOrEmpty(v));

            if (!string.IsNullOrEmpty(sigValue))
            {
                return sigValue.Length >= 6 ? sigValue[..6] : sigValue;
            }

            // Fallback to synthetic
            var idDoc = doc.Root?.Element("Encabezado")?.Element("IdDoc");
            var emisor = doc.Root?.Element("Encabezado")?.Element("Emisor");
            string seed = $"{emisor?.Element("RNCEmisor")?.Value}|{idDoc?.Element("eNCF")?.Value}|{emisor?.Element("FechaEmision")?.Value}";
            return CreateSecurityCode(seed);
        }

        private static Dictionary<string, int> BuildColumnMap(IXLRow headerRow)
        {
            var colMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var cell in headerRow.CellsUsed())
            {
                string header = cell.GetString().Trim();
                if (!string.IsNullOrWhiteSpace(header) && !colMap.ContainsKey(header))
                {
                    colMap[header] = cell.Address.ColumnNumber;
                }
            }

            return colMap;
        }

        private static bool RowHasData(IXLRow row, Dictionary<string, int> colMap)
        {
            return colMap.Values.Any(column => !string.IsNullOrWhiteSpace(CleanValue(row.Cell(column).GetString())));
        }

        private static Dictionary<string, string?> ExtractRowValues(IXLRow row, Dictionary<string, int> colMap)
        {
            var values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            foreach (var entry in colMap)
            {
                values[entry.Key] = CleanValue(row.Cell(entry.Value).GetString());
            }

            return values;
        }

        private static bool IsEligibleRfceRow(IReadOnlyDictionary<string, string?> values)
        {
            string tipoEcf = values.GetValueOrDefault("TipoeCF") ?? values.GetValueOrDefault("TipoEcf") ?? string.Empty;
            string encf = values.GetValueOrDefault("ENCF") ?? values.GetValueOrDefault("eNCF") ?? string.Empty;
            decimal? montoTotal = ParseDecimal(values.GetValueOrDefault("MontoTotal"));

            // Si es 32 y monto total < 250,000, es candidata a RFCE (Consumo minorista)
            return string.Equals(tipoEcf.Trim(), "32", StringComparison.OrdinalIgnoreCase)
                && !string.IsNullOrWhiteSpace(encf)
                && montoTotal.HasValue
                && montoTotal.Value < 250000m;
        }

        private string ResolveInjectedSecurityCode(IReadOnlyDictionary<string, string?> values)
        {
            string? sourceValue = TryGetSecurityCodeFromStoredEcf(values);
            if (!string.IsNullOrWhiteSpace(sourceValue))
            {
                return sourceValue;
            }

            return values.GetValueOrDefault("CodigoSeguridadeCF") ??
                CreateSecurityCode($"{values.GetValueOrDefault("RNCEmisor")}|{values.GetValueOrDefault("ENCF")}|{values.GetValueOrDefault("FechaEmision")}");
        }

        private string? TryGetSecurityCodeFromStoredEcf(IReadOnlyDictionary<string, string?> values)
        {
            string encf = CleanValue(values.GetValueOrDefault("ENCF") ?? values.GetValueOrDefault("eNCF")) ?? string.Empty;
            if (string.IsNullOrWhiteSpace(encf) || !Directory.Exists(_sourceXmlBasePath))
            {
                return null;
            }

            string? filePath = ResolveStoredEcfPath(values, encf);
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                _logger?.LogInformation("No stored ECF XML found for RFCE {ENcf}. Falling back to existing security code logic.", encf);
                return null;
            }

            try
            {
                var source = XDocument.Load(filePath, System.Xml.Linq.LoadOptions.PreserveWhitespace);
                XNamespace ds = "http://www.w3.org/2000/09/xmldsig#";
                string? signatureValue = source.Root?
                    .Descendants(ds + "SignatureValue")
                    .Select(node => CleanValue(node.Value))
                    .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value));

                if (string.IsNullOrWhiteSpace(signatureValue))
                {
                    _logger?.LogInformation("Stored ECF XML {FilePath} has no SignatureValue for RFCE {ENcf}.", filePath, encf);
                    return null;
                }

                return signatureValue.Length >= 6 ? signatureValue[..6] : signatureValue;
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "Could not extract SignatureValue from stored ECF XML {FilePath} for RFCE {ENcf}.", filePath, encf);
                return null;
            }
        }

        private string? ResolveStoredEcfPath(IReadOnlyDictionary<string, string?> values, string encf)
        {
            string? rnc = CleanValue(values.GetValueOrDefault("RNCEmisor"));
            if (!string.IsNullOrWhiteSpace(rnc))
            {
                // Nueva estructura: Empresas/{RNC}/ECFs/Signed/
                string signedPath = Path.Combine(_sourceXmlBasePath, rnc, "ECFs", "Signed", $"{rnc}{encf}.xml");
                if (File.Exists(signedPath))
                {
                    return signedPath;
                }

                // Estructura intermedia: Empresas/{RNC}/ECFs/
                string generatedPath = Path.Combine(_sourceXmlBasePath, rnc, "ECFs", "Generated", $"{rnc}{encf}.xml");
                if (File.Exists(generatedPath))
                {
                    return generatedPath;
                }

                // Fallback a estructura plana legacy
                string exactPath = Path.Combine(_sourceXmlBasePath, $"{rnc}{encf}.xml");
                if (File.Exists(exactPath))
                {
                    return exactPath;
                }
            }

            // Search recursively for the file
            return Directory.EnumerateFiles(_sourceXmlBasePath, $"*{encf}.xml", SearchOption.AllDirectories)
                .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
                .FirstOrDefault();
        }

        private static string BuildRfceXml(IReadOnlyDictionary<string, string?> values, string codigoSeguridadeCF)
        {
            var root = new XElement("RFCE",
                new XElement("Encabezado",
                    new XElement("Version", values.GetValueOrDefault("Version") ?? "1.0"),
                    new XElement("IdDoc",
                        new XElement("TipoeCF", values.GetValueOrDefault("TipoeCF") ?? values.GetValueOrDefault("TipoEcf") ?? "32"),
                        new XElement("eNCF", values.GetValueOrDefault("ENCF") ?? string.Empty),
                        new XElement("TipoIngresos", values.GetValueOrDefault("TipoIngresos") ?? "01"),
                        new XElement("TipoPago", values.GetValueOrDefault("TipoPago") ?? "1"),
                        BuildTablaFormasPago(values)
                    ),
                    new XElement("Emisor",
                        MaybeElement("RNCEmisor", values.GetValueOrDefault("RNCEmisor")),
                        MaybeElement("RazonSocialEmisor", values.GetValueOrDefault("RazonSocialEmisor")),
                        MaybeElement("FechaEmision", values.GetValueOrDefault("FechaEmision"))
                    ),
                    new XElement("Comprador",
                        MaybeElement("RNCComprador", values.GetValueOrDefault("RNCComprador")),
                        MaybeElement("IdentificadorExtranjero", values.GetValueOrDefault("IdentificadorExtranjero")),
                        MaybeElement("RazonSocialComprador", values.GetValueOrDefault("RazonSocialComprador"))
                    ),
                    new XElement("Totales",
                        MaybeElement("MontoGravadoTotal", values.GetValueOrDefault("MontoGravadoTotal")),
                        MaybeElement("MontoGravadoI1", values.GetValueOrDefault("MontoGravadoI1")),
                        MaybeElement("MontoGravadoI2", values.GetValueOrDefault("MontoGravadoI2")),
                        MaybeElement("MontoGravadoI3", values.GetValueOrDefault("MontoGravadoI3")),
                        MaybeElement("MontoExento", values.GetValueOrDefault("MontoExento")),
                        MaybeElement("TotalITBIS", values.GetValueOrDefault("TotalITBIS")),
                        MaybeElement("TotalITBIS1", values.GetValueOrDefault("TotalITBIS1")),
                        MaybeElement("TotalITBIS2", values.GetValueOrDefault("TotalITBIS2")),
                        MaybeElement("TotalITBIS3", values.GetValueOrDefault("TotalITBIS3")),
                        MaybeElement("MontoImpuestoAdicional", values.GetValueOrDefault("MontoImpuestoAdicional")),
                        BuildImpuestosAdicionales(values),
                        new XElement("MontoTotal", values.GetValueOrDefault("MontoTotal") ?? "0.00"),
                        MaybeElement("MontoNoFacturable", values.GetValueOrDefault("MontoNoFacturable")),
                        MaybeElement("MontoPeriodo", values.GetValueOrDefault("MontoPeriodo"))
                    ),
                    new XElement(
                        "CodigoSeguridadeCF",
                        codigoSeguridadeCF)
                )
            );

            return "<?xml version=\"1.0\"?>\n" + root.ToString();
        }

        private static XElement? BuildTablaFormasPago(IReadOnlyDictionary<string, string?> values)
        {
            var items = new List<XElement>();
            for (var i = 1; i <= 7; i++)
            {
                var forma = values.GetValueOrDefault($"FormaPago[{i}]");
                var monto = values.GetValueOrDefault($"MontoPago[{i}]");
                var item = new XElement("FormaDePago",
                    MaybeElement("FormaPago", forma),
                    MaybeElement("MontoPago", monto));
                if (item.HasElements)
                {
                    items.Add(item);
                }
            }

            return items.Count > 0 ? new XElement("TablaFormasPago", items) : null;
        }

        private static XElement? BuildImpuestosAdicionales(IReadOnlyDictionary<string, string?> values)
        {
            var items = new List<XElement>();
            for (var i = 1; i <= 20; i++)
            {
                var item = new XElement("ImpuestoAdicional",
                    MaybeElement("TipoImpuesto", values.GetValueOrDefault($"TipoImpuesto[{i}]")),
                    MaybeElement("MontoImpuestoSelectivoConsumoEspecifico", values.GetValueOrDefault($"MontoImpuestoSelectivoConsumoEspecifico[{i}]")),
                    MaybeElement("MontoImpuestoSelectivoConsumoAdvalorem", values.GetValueOrDefault($"MontoImpuestoSelectivoConsumoAdvalorem[{i}]")),
                    MaybeElement("OtrosImpuestosAdicionales", values.GetValueOrDefault($"OtrosImpuestosAdicionales[{i}]")));

                if (item.HasElements)
                {
                    items.Add(item);
                }
            }

            return items.Count > 0 ? new XElement("ImpuestosAdicionales", items) : null;
        }

        private static XElement? MaybeElement(string name, string? value)
        {
            var cleaned = CleanValue(value);
            return string.IsNullOrWhiteSpace(cleaned) ? null : new XElement(name, cleaned);
        }

        private static string? CleanValue(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            string normalized = value.Trim();
            if (string.Equals(normalized, "#e", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(normalized, "nan", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            return normalized;
        }

        private static decimal? ParseDecimal(string? value)
        {
            var cleaned = CleanValue(value);
            if (cleaned == null)
            {
                return null;
            }

            if (decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out var invariantValue))
            {
                return invariantValue;
            }

            if (decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.CurrentCulture, out var currentValue))
            {
                return currentValue;
            }

            return null;
        }

        private int? GetEmpresaIdByRnc(string? rnc)
        {
            if (string.IsNullOrWhiteSpace(rnc)) return null;
            return _context.Empresas.FirstOrDefault(e => e.Rnc == rnc)?.Id;
        }

        private static string NormalizeEncf(string? encf)
        {
            return (encf ?? string.Empty).Trim().ToUpperInvariant();
        }

        private static string CreateSecurityCode(string seed)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            var hash = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(seed));
            var base64 = Convert.ToBase64String(hash);
            var normalized = new string(base64.Where(char.IsLetterOrDigit).ToArray());
            return normalized.Length >= 6 ? normalized[..6] : BitConverter.ToString(hash).Replace("-", string.Empty)[..6];
        }
    }
}
