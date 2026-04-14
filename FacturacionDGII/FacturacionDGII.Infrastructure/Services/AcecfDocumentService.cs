using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using ClosedXML.Excel;
using FacturacionDGII.Core.Interfaces;
using FacturacionDGII.Core.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FacturacionDGII.Infrastructure.Services
{
    public class AcecfDocumentService : IAcecfDocumentService
    {
        private static readonly string[] RequiredHeaders =
        {
            "Version",
            "RNCEmisor",
            "eNCF",
            "FechaEmision",
            "MontoTotal",
            "RNCComprador",
            "Estado",
            "DetalleMotivoRechazo",
            "FechaHoraAprobacionComercial"
        };

        private readonly IECFService _ecfService;
        private readonly ILogger<AcecfDocumentService>? _logger;
        private readonly string _basePath;
        private readonly string _unsignedPath;
        private readonly string _signedPath;
        private readonly string _indexPath;
        private readonly object _lock = new();

        public AcecfDocumentService(
            IECFService ecfService,
            IOptions<DgiiOptions> options,
            ILogger<AcecfDocumentService>? logger = null)
        {
            _ecfService = ecfService;
            _logger = logger;
            _basePath = Path.IsPathRooted(options.Value.AcecfStoragePath)
                ? options.Value.AcecfStoragePath
                : Path.Combine(Directory.GetCurrentDirectory(), options.Value.AcecfStoragePath);
            _unsignedPath = Path.Combine(_basePath, "Unsigned");
            _signedPath = Path.IsPathRooted(options.Value.AcecfSignedStoragePath)
                ? options.Value.AcecfSignedStoragePath
                : Path.Combine(Directory.GetCurrentDirectory(), options.Value.AcecfSignedStoragePath);
            _indexPath = Path.Combine(_basePath, "acecf-index.json");

            Directory.CreateDirectory(_basePath);
            Directory.CreateDirectory(_unsignedPath);
            Directory.CreateDirectory(_signedPath);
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
                ws.Name.Equals("ACEECF_Generadas", StringComparison.OrdinalIgnoreCase));

            if (worksheet == null)
            {
                throw new InvalidOperationException("La hoja ACEECF_Generadas no existe en el archivo.");
            }

            var rows = worksheet.RowsUsed().ToList();
            if (rows.Count <= 1)
            {
                return 0;
            }

            var colMap = BuildColumnMap(rows.First());
            EnsureHeaders(colMap);

            var docs = new List<AcecfDocumentInfo>();
            int sequence = 1;

            foreach (var row in rows.Skip(1))
            {
                if (!RowHasData(row, colMap))
                {
                    continue;
                }

                var doc = MapRow(row, colMap, sequence);
                var xml = BuildAcecfXml(doc);
                var validation = _ecfService.ValidateAgainstXsd(xml, "ACECF");

                doc.FileName = BuildFileName(doc);
                doc.FilePath = Path.Combine(_unsignedPath, doc.FileName);
                doc.Status = "Generado";
                doc.Message = validation.IsValid
                    ? "XML generado correctamente."
                    : string.Join(" | ", validation.Errors);
                doc.CreatedAt = DateTime.UtcNow;
                doc.UpdatedAt = DateTime.UtcNow;

                await File.WriteAllTextAsync(doc.FilePath, xml);
                docs.Add(doc);
                sequence++;
            }

            SaveIndex(docs);
            return docs.Count;
        }

        public Task<IReadOnlyList<AcecfDocumentInfo>> ListAsync()
        {
            lock (_lock)
            {
                return Task.FromResult((IReadOnlyList<AcecfDocumentInfo>)LoadIndex()
                    .OrderBy(d => d.Sequence)
                    .ToList());
            }
        }

        public async Task<AcecfDocumentInfo?> GetByEncfAsync(string encf)
        {
            var docs = await ListAsync();
            return docs.FirstOrDefault(d => NormalizeEncf(d.ENcf) == NormalizeEncf(encf));
        }

        public async Task<string?> GetXmlContentAsync(string encf, bool signed = false)
        {
            var doc = await GetByEncfAsync(encf);
            if (doc == null)
            {
                return null;
            }

            string? path = signed ? doc.SignedFilePath : doc.FilePath;
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                return null;
            }

            return await File.ReadAllTextAsync(path);
        }

        public async Task<XsdValidationResult> ValidateAsync(string encf, bool signed = false)
        {
            var doc = await GetByEncfAsync(encf) ?? throw new InvalidOperationException("Documento ACECF no encontrado.");
            string? path = signed ? doc.SignedFilePath : doc.FilePath;
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                return new XsdValidationResult
                {
                    IsValid = false,
                    Message = "XML no encontrado para validar.",
                    Errors = { "XML no encontrado para validar." }
                };
            }

            var content = await File.ReadAllTextAsync(path);
            var result = _ecfService.ValidateAgainstXsd(content, "ACECF");
            doc.Message = result.IsValid
                ? (signed ? "XML firmado valido segun XSD." : "XML valido segun XSD.")
                : string.Join(" | ", result.Errors);
            doc.UpdatedAt = DateTime.UtcNow;
            await SaveAsync(doc);
            return result;
        }

        public async Task<AcecfDocumentInfo> SignAsync(string encf)
        {
            var doc = await GetByEncfAsync(encf) ?? throw new InvalidOperationException("Documento ACECF no encontrado.");
            if (string.IsNullOrWhiteSpace(doc.FilePath) || !File.Exists(doc.FilePath))
            {
                throw new InvalidOperationException("XML fuente no encontrado.");
            }

            var xmlContent = await File.ReadAllTextAsync(doc.FilePath);
            var validation = _ecfService.ValidateAgainstXsd(xmlContent, "ACECF");
            if (!validation.IsValid)
            {
                doc.Status = "ErrorValidacion";
                doc.Message = string.Join(" | ", validation.Errors);
                doc.UpdatedAt = DateTime.UtcNow;
                await SaveAsync(doc);
                throw new InvalidOperationException(doc.Message);
            }

            var signedXml = _ecfService.SignXml(xmlContent, validateXsd: false);
            var signedValidation = _ecfService.ValidateAgainstXsd(signedXml, "ACECF");
            if (!signedValidation.IsValid)
            {
                doc.Status = "ErrorFirma";
                doc.Message = string.Join(" | ", signedValidation.Errors);
                doc.UpdatedAt = DateTime.UtcNow;
                await SaveAsync(doc);
                throw new InvalidOperationException(doc.Message);
            }

            doc.SignedFileName = doc.FileName;
            doc.SignedFilePath = Path.Combine(_signedPath, doc.SignedFileName);
            await File.WriteAllTextAsync(doc.SignedFilePath, signedXml);

            doc.Status = "Firmado";
            doc.Message = "XML firmado correctamente.";
            doc.UpdatedAt = DateTime.UtcNow;
            await SaveAsync(doc);
            return doc;
        }

        public Task<int> ClearAsync()
        {
            int deleted = 0;

            deleted += DeleteXmlFiles(_unsignedPath);
            deleted += DeleteXmlFiles(_signedPath);

            lock (_lock)
            {
                if (File.Exists(_indexPath))
                {
                    File.Delete(_indexPath);
                }
            }

            return Task.FromResult(deleted);
        }

        public Task SaveAsync(AcecfDocumentInfo doc)
        {
            lock (_lock)
            {
                var docs = LoadIndex();
                var existingIndex = docs.FindIndex(item => NormalizeEncf(item.ENcf) == NormalizeEncf(doc.ENcf));
                if (existingIndex >= 0)
                {
                    docs[existingIndex] = doc;
                }
                else
                {
                    docs.Add(doc);
                }

                SaveIndex(docs);
            }

            return Task.CompletedTask;
        }

        private static Dictionary<string, int> BuildColumnMap(IXLRow headerRow)
        {
            var colMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var cell in headerRow.CellsUsed())
            {
                var header = cell.GetString().Trim();
                if (!string.IsNullOrWhiteSpace(header) && !colMap.ContainsKey(header))
                {
                    colMap[header] = cell.Address.ColumnNumber;
                }
            }

            return colMap;
        }

        private static void EnsureHeaders(IReadOnlyDictionary<string, int> colMap)
        {
            var missing = RequiredHeaders.Where(header => !colMap.ContainsKey(header)).ToList();
            if (missing.Count > 0)
            {
                throw new InvalidOperationException($"Faltan columnas requeridas en ACEECF_Generadas: {string.Join(", ", missing)}.");
            }
        }

        private static bool RowHasData(IXLRow row, IReadOnlyDictionary<string, int> colMap)
        {
            return colMap.Values.Any(column => !string.IsNullOrWhiteSpace(CleanValue(row.Cell(column).GetFormattedString())));
        }

        private static AcecfDocumentInfo MapRow(IXLRow row, IReadOnlyDictionary<string, int> colMap, int sequence)
        {
            string version = GetCellValue(row, colMap, "Version") ?? "1.0";
            string rncEmisor = GetCellValue(row, colMap, "RNCEmisor") ?? string.Empty;
            string encf = GetCellValue(row, colMap, "eNCF") ?? string.Empty;
            string fechaEmision = GetCellValue(row, colMap, "FechaEmision") ?? string.Empty;
            string montoTotal = NormalizeMontoTotal(GetCellValue(row, colMap, "MontoTotal"));
            string rncComprador = GetCellValue(row, colMap, "RNCComprador") ?? string.Empty;
            string estado = GetCellValue(row, colMap, "Estado") ?? string.Empty;
            string? motivo = GetCellValue(row, colMap, "DetalleMotivoRechazo");
            string fechaHora = GetCellValue(row, colMap, "FechaHoraAprobacionComercial") ?? string.Empty;

            if (estado == "2" && string.IsNullOrWhiteSpace(motivo))
            {
                throw new InvalidOperationException($"La fila ACECF con eNCF {encf} tiene Estado = 2 y requiere DetalleMotivoRechazo.");
            }

            return new AcecfDocumentInfo
            {
                Sequence = sequence,
                Version = version,
                RncEmisor = rncEmisor,
                ENcf = encf,
                FechaEmision = fechaEmision,
                MontoTotal = montoTotal,
                RncComprador = rncComprador,
                Estado = estado,
                DetalleMotivoRechazo = motivo,
                FechaHoraAprobacionComercial = fechaHora
            };
        }

        private static string? GetCellValue(IXLRow row, IReadOnlyDictionary<string, int> colMap, string header)
        {
            return colMap.TryGetValue(header, out var column)
                ? CleanValue(row.Cell(column).GetFormattedString())
                : null;
        }

        private static string NormalizeMontoTotal(string? montoTotal)
        {
            var value = CleanValue(montoTotal);
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            var normalized = value.Replace(",", ".");
            if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount))
            {
                return amount.ToString("0.00", CultureInfo.InvariantCulture);
            }

            return value;
        }

        private static string BuildAcecfXml(AcecfDocumentInfo doc)
        {
            var detail = new XElement("DetalleAprobacionComercial",
                new XElement("Version", doc.Version),
                new XElement("RNCEmisor", doc.RncEmisor),
                new XElement("eNCF", doc.ENcf),
                new XElement("FechaEmision", doc.FechaEmision),
                new XElement("MontoTotal", doc.MontoTotal),
                new XElement("RNCComprador", doc.RncComprador),
                new XElement("Estado", doc.Estado));

            if (!string.IsNullOrWhiteSpace(doc.DetalleMotivoRechazo))
            {
                detail.Add(new XElement("DetalleMotivoRechazo", doc.DetalleMotivoRechazo));
            }

            detail.Add(new XElement("FechaHoraAprobacionComercial", doc.FechaHoraAprobacionComercial));

            var root = new XElement("ACECF", detail);
            return "<?xml version=\"1.0\"?>\n" + root.ToString();
        }

        private static string BuildFileName(AcecfDocumentInfo doc)
        {
            return $"{doc.RncComprador}{doc.ENcf}_ACECF.xml";
        }

        private int DeleteXmlFiles(string path)
        {
            if (!Directory.Exists(path))
            {
                return 0;
            }

            int deleted = 0;
            foreach (var file in Directory.EnumerateFiles(path, "*.xml", SearchOption.TopDirectoryOnly))
            {
                try
                {
                    File.Delete(file);
                    deleted++;
                }
                catch (Exception ex)
                {
                    _logger?.LogWarning(ex, "No se pudo borrar archivo ACECF {File}.", file);
                }
            }

            return deleted;
        }

        private List<AcecfDocumentInfo> LoadIndex()
        {
            if (!File.Exists(_indexPath))
            {
                return new List<AcecfDocumentInfo>();
            }

            try
            {
                var json = File.ReadAllText(_indexPath);
                return JsonSerializer.Deserialize<List<AcecfDocumentInfo>>(json, JsonOptions()) ?? new List<AcecfDocumentInfo>();
            }
            catch
            {
                return new List<AcecfDocumentInfo>();
            }
        }

        private void SaveIndex(List<AcecfDocumentInfo> docs)
        {
            var json = JsonSerializer.Serialize(docs.OrderBy(d => d.Sequence), JsonOptions());
            File.WriteAllText(_indexPath, json);
        }

        private static string NormalizeEncf(string? encf)
        {
            return (encf ?? string.Empty).Trim().ToUpperInvariant();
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

        private static JsonSerializerOptions JsonOptions() => new()
        {
            WriteIndented = true
        };
    }
}
