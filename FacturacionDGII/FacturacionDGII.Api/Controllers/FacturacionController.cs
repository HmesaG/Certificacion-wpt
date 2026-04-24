using Microsoft.AspNetCore.Mvc;
using FacturacionDGII.Core.Interfaces;
using FacturacionDGII.Core.Models.ECF;
using FacturacionDGII.Core.Models;
using FacturacionDGII.Api.Helpers;
using FacturacionDGII.Infrastructure.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO.Compression;
using System.Reflection;
using System.Linq;
using System.Xml.Linq;
using System.Xml.Serialization;
using Newtonsoft.Json.Linq;
using System.Net.Http;
using System.Text;
using System.Net.Http.Headers;
using Microsoft.Extensions.Options;

namespace FacturacionDGII.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FacturacionController : ControllerBase
    {
        private readonly IECFService _ecfService;
        private readonly ApplicationDbContext _context;
        private readonly IStorageService _storageService;
        private readonly IExcelMappingService _excelMappingService;
        private readonly IRfceDocumentService _rfceDocumentService;
        private readonly ISendLogService _sendLogService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IDgiiXmlSigner _xmlSigner;
        private readonly DgiiOptions _dgiiOptions;
        private readonly ILogger<FacturacionController> _logger;

        public FacturacionController(
            IECFService ecfService, 
            ApplicationDbContext context, 
            IStorageService storageService,
            IExcelMappingService excelMappingService,
            IRfceDocumentService rfceDocumentService,
            ISendLogService sendLogService,
            IHttpClientFactory httpClientFactory,
            IDgiiXmlSigner xmlSigner,
            IOptions<DgiiOptions> dgiiOptions,
            ILogger<FacturacionController> logger)
        {
            _ecfService = ecfService;
            _context = context;
            _storageService = storageService;
            _excelMappingService = excelMappingService;
            _rfceDocumentService = rfceDocumentService;
            _sendLogService = sendLogService;
            _httpClientFactory = httpClientFactory;
            _xmlSigner = xmlSigner;
            _dgiiOptions = dgiiOptions.Value;
            _logger = logger;
        }
    
        [HttpGet("documents")]
        public IActionResult GetDocuments([FromQuery] int? empresaId = null)
        {
            var query = _context.EcfDocuments.AsQueryable();

            if (empresaId.HasValue && empresaId.Value > 0)
            {
                query = query.Where(d => d.EmpresaId == empresaId.Value);
            }

            // Order by NCF to follow certification sequence
            var docs = query.OrderBy(d => d.NCF).ToList();
            foreach (var doc in docs)
            {
                if (string.IsNullOrWhiteSpace(doc.MensajeDGII))
                {
                    doc.MensajeDGII = ParseDgiiResponse(doc.RespuestaDGIIRaw).DisplayMessage;
                }
            }

            return Ok(docs);
        }

        [HttpGet("rfce-documents")]
        public async Task<IActionResult> GetRfceDocuments([FromQuery] int? empresaId = null)
        {
            var docs = await _rfceDocumentService.ListAsync();

            if (empresaId.HasValue && empresaId.Value > 0)
            {
                docs = docs.Where(d => d.EmpresaId == empresaId.Value).ToList();
            }

            var logs = await _sendLogService.GetEntriesAsync();
            var latestRfceByNcf = logs
                .Where(entry => !string.IsNullOrWhiteSpace(entry.NCF) && IsRfceLogChannel(entry.Channel))
                .GroupBy(entry => entry.NCF!.Trim().ToUpperInvariant())
                .ToDictionary(
                    group => group.Key,
                    group => group.OrderByDescending(entry => entry.Sequence).First());

            foreach (var doc in docs)
            {
                var key = (doc.ENcf ?? string.Empty).Trim().ToUpperInvariant();
                if (!latestRfceByNcf.TryGetValue(key, out var latest))
                {
                    continue;
                }

                doc.Status = string.IsNullOrWhiteSpace(latest.Status) ? doc.Status : latest.Status!;
                doc.Message = latest.Message;
                doc.TrackId = latest.TrackId;
            }

            return Ok(docs.OrderBy(d => d.Sequence));
        }

        [HttpGet("xml/{id}")]
        public async Task<IActionResult> GetXml(int id)
        {
            var doc = await _context.EcfDocuments.FindAsync(id);
            if (doc == null || string.IsNullOrEmpty(doc.FilePath) || !System.IO.File.Exists(doc.FilePath))
                return NotFound(new { error = "XML not found." });

            string content = await System.IO.File.ReadAllTextAsync(doc.FilePath);
            return Content(content, "text/xml");
        }

        [HttpGet("xml-download/{id}")]
        public async Task<IActionResult> DownloadXml(int id)
        {
            var doc = await _context.EcfDocuments.FindAsync(id);
            if (doc == null || string.IsNullOrWhiteSpace(doc.FilePath) || !System.IO.File.Exists(doc.FilePath))
            {
                return NotFound(new { error = "XML not found." });
            }

            var bytes = await System.IO.File.ReadAllBytesAsync(doc.FilePath);
            var downloadName = string.IsNullOrWhiteSpace(doc.FileName)
                ? $"{doc.RncEmisor}{doc.NCF}.xml"
                : doc.FileName;

            return File(bytes, "application/xml", downloadName);
        }

        [HttpGet("rfce-download/{id}")]
        public async Task<IActionResult> DownloadRfceXml(int id)
        {
            var doc = await _context.EcfDocuments.FindAsync(id);
            if (doc == null)
            {
                return NotFound(new { error = "Document not found." });
            }

            if (!IsManualB2CNcf(doc.NCF))
            {
                return BadRequest(new { error = "Este documento no es de consumo/B2C para RFCE." });
            }

            if (string.IsNullOrWhiteSpace(doc.FilePath) || !System.IO.File.Exists(doc.FilePath))
            {
                return BadRequest(new { error = "XML file not found in storage." });
            }

            string originalXml = await System.IO.File.ReadAllTextAsync(doc.FilePath);
            string rfceXml = _ecfService.GenerateRfceXml(originalXml);
            string downloadName = $"{doc.RncEmisor}{doc.NCF}_RFCE.xml";

            return File(System.Text.Encoding.UTF8.GetBytes(rfceXml), "application/xml", downloadName);
        }

        [HttpGet("rfce-generated-xml/{encf}")]
        public async Task<IActionResult> GetGeneratedRfceXml(string encf)
        {
            var content = await _rfceDocumentService.GetXmlContentAsync(encf);
            if (string.IsNullOrWhiteSpace(content))
            {
                return NotFound(new { error = "RFCE XML not found." });
            }

            return Content(content, "text/xml");
        }

        [HttpGet("rfce-generated-download/{encf}")]
        public async Task<IActionResult> DownloadGeneratedRfceXml(string encf)
        {
            var doc = await _rfceDocumentService.GetByEncfAsync(encf);
            if (doc == null || string.IsNullOrWhiteSpace(doc.FilePath) || !System.IO.File.Exists(doc.FilePath))
            {
                return NotFound(new { error = "RFCE XML not found." });
            }

            var bytes = await System.IO.File.ReadAllBytesAsync(doc.FilePath);
            return File(bytes, "application/xml", doc.FileName);
        }

        [HttpGet("rfce-download-all")]
        public async Task<IActionResult> DownloadAllRfceXml()
        {
            var rfceDocs = await _rfceDocumentService.ListAsync();

            if (!rfceDocs.Any())
            {
                return NotFound(new { error = "No RFCE documents available." });
            }

            using var memoryStream = new MemoryStream();
            using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
            {
                foreach (var doc in rfceDocs)
                {
                    if (string.IsNullOrWhiteSpace(doc.FilePath) || !System.IO.File.Exists(doc.FilePath))
                    {
                        continue;
                    }

                    string rfceXml = await System.IO.File.ReadAllTextAsync(doc.FilePath);
                    var entry = archive.CreateEntry(doc.FileName, CompressionLevel.Optimal);
                    await using var entryStream = entry.Open();
                    await using var writer = new StreamWriter(entryStream, System.Text.Encoding.UTF8, leaveOpen: true);
                    await writer.WriteAsync(rfceXml);
                    await writer.FlushAsync();
                }
            }

            var zipName = $"RFCE_{DateTime.UtcNow:yyyyMMdd_HHmmss}.zip";
            return File(memoryStream.ToArray(), "application/zip", zipName);
        }

        [HttpDelete("all")]
        [RequireAdminApiKey]
        public async Task<IActionResult> DeleteAll()
        {
            // Use TRUNCATE to quickly delete all and reset IDENTITY seed
            await _context.Database.ExecuteSqlRawAsync("TRUNCATE TABLE EcfDocuments");
            await _sendLogService.ClearAsync();
            var deletedFiles = await _storageService.ClearXmlFilesAsync();
            var deletedRfceFiles = await _rfceDocumentService.ClearAsync();
            return Ok(new
            {
                message = "All documents deleted, IDs reset, stored XML files cleared, and RFCE files cleared.",
                deletedFiles,
                deletedRfceFiles
            });
        }

        [HttpGet("send-log")]
        public async Task<IActionResult> GetSendLog([FromQuery] int? limit = null, [FromQuery] int? empresaId = null)
        {
            var entries = await _sendLogService.GetEntriesAsync(limit);

            if (empresaId.HasValue && empresaId.Value > 0)
            {
                // We need to filter logs by company too. 
                // Since SendLogEntry doesn't have EmpresaId directly yet, we filter by NCF's company
                // Or better, let's assume if it's provided, we should filter by the EcfDocument associated.
                var docIdsOfCompany = await _context.EcfDocuments
                    .Where(d => d.EmpresaId == empresaId.Value)
                    .Select(d => d.Id)
                    .Cast<int?>()
                    .ToListAsync();

                entries = entries.Where(e => e.DocumentId.HasValue && docIdsOfCompany.Contains(e.DocumentId.Value)).ToList();
            }

            return Ok(entries.OrderBy(e => e.Sequence));
        }

        [HttpDelete("send-log")]
        [RequireAdminApiKey]
        public async Task<IActionResult> ClearSendLog()
        {
            await _sendLogService.ClearAsync();
            return Ok(new { message = "Send log cleared." });
        }

        [HttpPost("process-excel")]
        public async Task<IActionResult> ProcessExcel(IFormFile file, [FromQuery] int? limit = null, [FromQuery] bool sendImmediately = false, [FromQuery] string? encf = null, [FromQuery] int? empresaId = null)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { error = "No file uploaded." });

            string tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".xlsx");
            
            try
            {
                using (var stream = new FileStream(tempPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var ecfList = await _excelMappingService.MapExcelToEcfs(tempPath);

                if (!string.IsNullOrWhiteSpace(encf))
                {
                    ecfList = ecfList
                        .Where(ecf => string.Equals(GetNestedString(ecf, "Encabezado.IdDoc.eNCF"), encf, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }
                
                if (limit.HasValue && limit.Value > 0)
                {
                    ecfList = ecfList.Take(limit.Value).ToList();
                }

                int processedCount = 0;

                foreach (var ecf in ecfList)
                {
                    // Intentar resolver EmpresaId por RNC si no viene explícito
                    var currentEmpresaId = await ResolveEmpresaIdForEcfAsync(ecf, empresaId);
                    if (!currentEmpresaId.HasValue)
                    {
                        var rncEmisor = GetNestedString(ecf, "Encabezado.Emisor.RNCEmisor");
                        if (!string.IsNullOrEmpty(rncEmisor))
                        {
                            var resolved = await _context.Empresas.FirstOrDefaultAsync(e => e.Rnc == rncEmisor && e.Activa);
                            currentEmpresaId = resolved?.Id;
                        }
                    }

                    if (sendImmediately)
                    {
                        await ProcessSingleEcf(ecf, currentEmpresaId);
                    }
                    else
                    {
                        await CreateLocalEcf(ecf, currentEmpresaId);
                    }

                    processedCount++;
                }

                await _context.SaveChangesAsync();
                return Ok(new
                {
                    message = $"Processed {processedCount} documents successfully.",
                    processedCount
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing ECF Excel file");
                return ApiErrorResponses.BadRequest(this, "No se pudo procesar el Excel de documentos ECF.");
            }
            finally
            {
                if (System.IO.File.Exists(tempPath))
                    System.IO.File.Delete(tempPath);
            }
        }

        [HttpPost("process-rfce-excel")]
        public async Task<IActionResult> ProcessRfceExcel(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { error = "No file uploaded." });
            }

            string tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".xlsx");

            try
            {
                using (var stream = new FileStream(tempPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                int generatedRfceCount = await _rfceDocumentService.GenerateFromExcelAsync(tempPath);
                return Ok(new
                {
                    message = $"Generated {generatedRfceCount} RFCE documents successfully.",
                    generatedRfceCount
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing RFCE Excel file");
                return ApiErrorResponses.BadRequest(this, "No se pudo procesar el Excel de documentos RFCE.");
            }
            finally
            {
                if (System.IO.File.Exists(tempPath))
                {
                    System.IO.File.Delete(tempPath);
                }
            }
        }

        [HttpPost("send-single")]
        public async Task<IActionResult> SendSingle([FromBody] Ecf31 ecf, [FromQuery] int? empresaId = null)
        {
            try
            {
                var doc = await ProcessSingleEcf(ecf, empresaId);
                await _context.SaveChangesAsync();
                return Ok(new { TrackId = doc.TrackId, NCF = doc.NCF });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending single document");
                return ApiErrorResponses.BadRequest(this, "No se pudo enviar el documento ECF.");
            }
        }

        private async Task<EcfDocument> ProcessSingleEcf(EcfBase ecf, int? empresaId = null)
        {
            empresaId = await ResolveEmpresaIdForEcfAsync(ecf, empresaId);

            // 1. Generate XML (native)
            string xmlContent = _ecfService.GenerateXml(ecf);

            // Format: RNC + eNCF (Example: 130252181E310000000001.xml)
            string fileName = $"{GetNestedString(ecf, "Encabezado.Emisor.RNCEmisor")}{GetNestedString(ecf, "Encabezado.IdDoc.eNCF")}.xml";

            // 2. Sign and Send
            var response = await _ecfService.SignAndSend(xmlContent, fileName, empresaId);

            if (response == null || string.IsNullOrWhiteSpace(response.TrackId) || string.IsNullOrWhiteSpace(response.SignedXml))
            {
                throw new InvalidOperationException(response?.ErrorMessage ?? "DGII error or signing failed. Review server logs.");
            }

            // 3. Save to Storage (organized by RNC and Document Type)
            string rncEmisor = GetNestedString(ecf, "Encabezado.Emisor.RNCEmisor") ?? "";
            string filePath = await _storageService.SaveXmlAsync(
                fileName,
                response.SignedXml,
                rncEmisor,
                DocumentType.ECF_Signed);

            // 4. Persistence
            var doc = new EcfDocument
            {
                NCF = GetNestedString(ecf, "Encabezado.IdDoc.eNCF") ?? "",
                FileName = fileName,
                FilePath = filePath,
                TrackId = response.TrackId,
                Status = "Enviado",
                CreatedAt = DateTime.UtcNow,
                TipoEcf = GetNestedString(ecf, "Encabezado.IdDoc.TipoeCF"),
                RncEmisor = GetNestedString(ecf, "Encabezado.Emisor.RNCEmisor"),
                EmpresaId = empresaId
            };

            if (decimal.TryParse(GetNestedString(ecf, "Encabezado.Totales.MontoTotal"), out decimal total))
            {
                doc.MontoTotal = total;
            }

            if (decimal.TryParse(GetNestedString(ecf, "Encabezado.Totales.MontoImpuestoAdicional"), out decimal impuestoAdicional))
            {
                doc.MontoImpuestoAdicional = impuestoAdicional;
            }

            if (decimal.TryParse(GetNestedString(ecf, "Encabezado.Totales.MontoPeriodo"), out decimal montoPeriodo))
            {
                doc.MontoPeriodo = montoPeriodo;
            }

            if (decimal.TryParse(GetNestedString(ecf, "Encabezado.Totales.ValorPagar"), out decimal valorPagar))
            {
                doc.ValorPagar = valorPagar;
            }

            doc.MensajeDGII = BuildInternalTotalsWarning(ecf);

            _context.EcfDocuments.Add(doc);
            await _sendLogService.AppendAsync(new SendLogEntry
            {
                DocumentId = null,
                NCF = doc.NCF,
                TipoEcf = doc.TipoEcf,
                Channel = "send-single",
                Status = "Enviado",
                Approved = null,
                TrackId = doc.TrackId,
                Message = string.IsNullOrWhiteSpace(doc.TrackId)
                    ? "Documento enviado a DGII."
                    : $"Documento enviado. TrackID: {doc.TrackId}",
                EmpresaId = doc.EmpresaId
            });
            return doc;
        }

        [HttpPost("send-pending")]
        public async Task<IActionResult> SendPending()
        {
            var pending = _context.EcfDocuments.Where(d => d.Status == "Local").ToList();
            int sentCount = 0;
            foreach (var doc in pending)
            {
                var outcome = await SendLocalDocumentAsync(doc);
                if (outcome.Success)
                {
                    sentCount++;
                }
            }
            await _context.SaveChangesAsync();
            return Ok(new { message = $"Sent {sentCount} pending documents." });
        }

        [HttpPost("send-local/{id}")]
        public async Task<IActionResult> SendLocal(int id)
        {
            var doc = await _context.EcfDocuments.FindAsync(id);
            if (doc == null) return NotFound(new { error = "Document not found." });

            var outcome = await SendLocalDocumentAsync(doc);
            if (!outcome.Success)
            {
                return BadRequest(new { error = outcome.ErrorMessage ?? "DGII error or signing failed. Review server logs." });
            }

            await _context.SaveChangesAsync();
            
            return Ok(new { TrackId = doc.TrackId, Status = doc.Status, NCF = doc.NCF });
        }

        [HttpPost("send-selected")]
        public async Task<IActionResult> SendSelected([FromBody] SendSelectedRequest request)
        {
            if (request?.Ids == null || request.Ids.Count == 0)
            {
                return BadRequest(new { error = "Select at least one document." });
            }

            var ids = request.Ids.Distinct().ToList();
            var results = new List<object>();
            int sentCount = 0;
            int failedCount = 0;
            int skippedCount = 0;

            foreach (var id in ids)
            {
                var doc = await _context.EcfDocuments.FindAsync(id);
                if (doc == null)
                {
                    failedCount++;
                    results.Add(new { id, success = false, message = "Document not found." });
                    continue;
                }

                if (string.Equals(doc.Status, "Aceptado", StringComparison.OrdinalIgnoreCase))
                {
                    skippedCount++;
                    results.Add(new { id = doc.Id, ncf = doc.NCF, success = false, skipped = true, message = "Documento ya aceptado." });
                    continue;
                }

                var outcome = await SendLocalDocumentAsync(doc);

                if (outcome.Success)
                {
                    sentCount++;
                }
                else
                {
                    failedCount++;
                }

                results.Add(new
                {
                    id = doc.Id,
                    ncf = doc.NCF,
                    success = outcome.Success,
                    channel = outcome.Channel,
                    trackId = doc.TrackId,
                    status = doc.Status,
                    message = outcome.ErrorMessage ?? doc.MensajeDGII
                });

                if (id != ids.Last())
                {
                    await Task.Delay(TimeSpan.FromSeconds(3));
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new
            {
                message = $"Procesados {ids.Count} documentos.",
                sentCount,
                failedCount,
                skippedCount,
                results
            });
        }

        [HttpPost("send-resumen/{id}")]
        public async Task<IActionResult> SendResumen(int id)
        {
            var doc = await _context.EcfDocuments.FindAsync(id);
            if (doc == null)
            {
                return NotFound(new { error = "Document not found." });
            }

            if (!IsManualB2CNcf(doc.NCF))
            {
                return BadRequest(new { error = "Este documento no está marcado como B2C/manual." });
            }

            if (string.IsNullOrWhiteSpace(doc.FilePath) || !System.IO.File.Exists(doc.FilePath))
            {
                return BadRequest(new { error = "XML file not found in storage." });
            }

            string originalXml = await System.IO.File.ReadAllTextAsync(doc.FilePath);
            string resumenXml = _ecfService.GenerateRfceXml(originalXml);
            string fileName = $"{doc.RncEmisor}{doc.NCF}.xml";
            var response = await _ecfService.SignAndSendResumenConsumo(resumenXml, fileName, doc.EmpresaId);

            if (response == null || !response.IsSuccess)
            {
                return BadRequest(new { error = response?.ErrorMessage ?? "DGII error or signing failed. Review server logs." });
            }

            var dgiiResult = ParseDgiiResponse(response.RawResponse);
            doc.TrackId = response.TrackId;
            doc.CanalEnvio = "RFCE";
            doc.CodigoSeguridadeCF = ExtractRfceSecurityCode(resumenXml);
            doc.CodigoRespuestaDGII = dgiiResult.Code;
            doc.EstadoRespuestaDGII = dgiiResult.State;
            doc.Status = dgiiResult.State ?? "ResumenEnviado";
            doc.MensajeDGII = dgiiResult.DisplayMessage;
            doc.RespuestaDGIIRaw = response.RawResponse;
            await _context.SaveChangesAsync();

            return Ok(new { TrackId = doc.TrackId, Status = doc.Status, NCF = doc.NCF, Message = doc.MensajeDGII, CodigoSeguridadeCF = doc.CodigoSeguridadeCF, CodigoRespuestaDGII = doc.CodigoRespuestaDGII });
        }

        [HttpPost("send-rfce-generated/{encf}")]
        public async Task<IActionResult> SendGeneratedRfce(string encf)
        {
            var doc = await _rfceDocumentService.GetByEncfAsync(encf);
            if (doc == null)
            {
                return NotFound(new { error = "RFCE XML not found." });
            }

            var outcome = await SendGeneratedRfceDocumentAsync(doc);
            if (!outcome.Success)
            {
                return BadRequest(new { error = outcome.ErrorMessage ?? "DGII error or signing failed. Review server logs." });
            }

            return Ok(new { TrackId = doc.TrackId, Status = doc.Status, NCF = doc.ENcf, Message = doc.Message, CodigoSeguridadeCF = doc.CodigoSeguridadeCF, CodigoRespuestaDGII = doc.CodigoRespuestaDGII });
        }

        [HttpPost("send-rfce-all")]
        public async Task<IActionResult> SendAllGeneratedRfce()
        {
            var docs = (await _rfceDocumentService.ListAsync()).ToList();
            if (docs.Count == 0)
            {
                return NotFound(new { error = "No RFCE documents available." });
            }

            var logs = await _sendLogService.GetEntriesAsync();
            var latestRfceByNcf = logs
                .Where(entry => !string.IsNullOrWhiteSpace(entry.NCF) && IsRfceLogChannel(entry.Channel))
                .GroupBy(entry => entry.NCF!.Trim().ToUpperInvariant())
                .ToDictionary(
                    group => group.Key,
                    group => group.OrderByDescending(entry => entry.Sequence).First());

            int sentCount = 0;
            int failedCount = 0;
            int skippedCount = 0;
            var results = new List<object>();

            foreach (var doc in docs)
            {
                var key = (doc.ENcf ?? string.Empty).Trim().ToUpperInvariant();
                if (latestRfceByNcf.TryGetValue(key, out var latest) &&
                    string.Equals(latest.Status, "Aceptado", StringComparison.OrdinalIgnoreCase))
                {
                    skippedCount++;
                    results.Add(new { encf = doc.ENcf, success = false, skipped = true, message = "RFCE ya aceptado." });
                    continue;
                }

                var outcome = await SendGeneratedRfceDocumentAsync(doc);
                if (outcome.Success)
                {
                    sentCount++;
                }
                else
                {
                    failedCount++;
                }

                results.Add(new
                {
                    encf = doc.ENcf,
                    success = outcome.Success,
                    channel = outcome.Channel,
                    trackId = doc.TrackId,
                    status = doc.Status,
                    message = outcome.ErrorMessage ?? doc.Message
                });
            }

            return Ok(new
            {
                message = $"Procesados {docs.Count} RFCE.",
                sentCount,
                failedCount,
                skippedCount,
                results
            });
        }

        [HttpPost("regenerate-xml/{id}")]
        public async Task<IActionResult> RegenerateXml(int id)
        {
            var doc = await _context.EcfDocuments.FindAsync(id);
            if (doc == null)
            {
                return NotFound(new { error = "Document not found." });
            }

            if (string.IsNullOrWhiteSpace(doc.FilePath) || !System.IO.File.Exists(doc.FilePath))
            {
                return BadRequest(new { error = "XML file not found in storage." });
            }

            var content = await System.IO.File.ReadAllTextAsync(doc.FilePath);
            var normalizedXml = NormalizeStoredXml(content);
            var rncEmisor = doc.RncEmisor ?? "";
            var regeneratedPath = await _storageService.SaveXmlAsync(
                doc.FileName ?? $"{rncEmisor}{doc.NCF}.xml",
                normalizedXml,
                rncEmisor,
                DocumentType.ECF_Signed);

            doc.FilePath = regeneratedPath;
            doc.CreatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "XML regenerated successfully.",
                fileName = doc.FileName,
                filePath = regeneratedPath,
                ncf = doc.NCF
            });
        }

        private async Task<EcfDocument> CreateLocalEcf(EcfBase ecf, int? empresaId = null)
        {
            empresaId = await ResolveEmpresaIdForEcfAsync(ecf, empresaId);

            string unsignedXml = _ecfService.GenerateXml(ecf);
            // Si hay empresaId, firmar con ese certificado específicamente
            string signedXml = empresaId.HasValue
                ? _xmlSigner.Sign(unsignedXml, empresaId.Value)
                : _ecfService.SignXml(unsignedXml);

            string rncEmisor = GetNestedString(ecf, "Encabezado.Emisor.RNCEmisor") ?? "";
            string fileName = $"{rncEmisor}{GetNestedString(ecf, "Encabezado.IdDoc.eNCF")}.xml";

            // Nueva estructura: Empresas/{RNC}/ECFs/Signed/
            string filePath = await _storageService.SaveXmlAsync(
                fileName,
                signedXml,
                rncEmisor,
                DocumentType.ECF_Signed);

            var doc = new EcfDocument
            {
                NCF = GetNestedString(ecf, "Encabezado.IdDoc.eNCF") ?? "",
                FileName = fileName,
                FilePath = filePath,
                Status = "Local",
                CanalEnvio = "ECF",
                CreatedAt = DateTime.UtcNow,
                TipoEcf = GetNestedString(ecf, "Encabezado.IdDoc.TipoeCF"),
                RncEmisor = GetNestedString(ecf, "Encabezado.Emisor.RNCEmisor"),
                EmpresaId = empresaId
            };

            if (decimal.TryParse(GetNestedString(ecf, "Encabezado.Totales.MontoTotal"), out decimal total))
            {
                doc.MontoTotal = total;
            }

            if (decimal.TryParse(GetNestedString(ecf, "Encabezado.Totales.MontoImpuestoAdicional"), out decimal impuestoAdicional))
            {
                doc.MontoImpuestoAdicional = impuestoAdicional;
            }

            if (decimal.TryParse(GetNestedString(ecf, "Encabezado.Totales.MontoPeriodo"), out decimal montoPeriodo))
            {
                doc.MontoPeriodo = montoPeriodo;
            }

            if (decimal.TryParse(GetNestedString(ecf, "Encabezado.Totales.ValorPagar"), out decimal valorPagar))
            {
                doc.ValorPagar = valorPagar;
            }

            doc.MensajeDGII = BuildInternalTotalsWarning(ecf);

            _context.EcfDocuments.Add(doc);
            return doc;
        }

        private async Task<int?> ResolveEmpresaIdForEcfAsync(EcfBase ecf, int? requestedEmpresaId = null)
        {
            string? rncEmisor = GetNestedString(ecf, "Encabezado.Emisor.RNCEmisor");
            if (string.IsNullOrWhiteSpace(rncEmisor))
            {
                return requestedEmpresaId;
            }

            var empresaByRnc = await _context.Empresas
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Rnc == rncEmisor && e.Activa);

            if (requestedEmpresaId.HasValue && requestedEmpresaId.Value > 0)
            {
                var requestedEmpresa = await _context.Empresas
                    .AsNoTracking()
                    .FirstOrDefaultAsync(e => e.Id == requestedEmpresaId.Value && e.Activa);

                if (requestedEmpresa == null)
                {
                    throw new InvalidOperationException($"La empresa seleccionada ({requestedEmpresaId.Value}) no existe o esta inactiva.");
                }

                if (empresaByRnc != null && requestedEmpresa.Id != empresaByRnc.Id)
                {
                    throw new InvalidOperationException(
                        $"El RNC emisor {rncEmisor} no pertenece a la empresa seleccionada ({requestedEmpresa.RazonSocial}). " +
                        $"Corresponde a {empresaByRnc.RazonSocial}. Revise la empresa activa o el Excel antes de continuar.");
                }

                return requestedEmpresa.Id;
            }

            return empresaByRnc?.Id;
        }

        private async Task<SendResult> SendLocalDocumentAsync(EcfDocument doc)
        {
            if (string.IsNullOrWhiteSpace(doc.FilePath) || !System.IO.File.Exists(doc.FilePath))
            {
                await _sendLogService.AppendAsync(BuildLogEntry(doc, "send-local", "Error", false, "XML file not found in storage."));
                return SendResult.Fail("XML file not found in storage.", "local");
            }

            string storedXml = await System.IO.File.ReadAllTextAsync(doc.FilePath);
            string xmlContent = NormalizeStoredXml(storedXml, doc.EmpresaId);
            if (!string.Equals(storedXml, xmlContent, StringComparison.Ordinal))
            {
                // Re-guardar en la nueva estructura
                doc.FilePath = await _storageService.SaveXmlAsync(
                    doc.FileName!,
                    xmlContent,
                    doc.RncEmisor ?? "",
                    DocumentType.ECF_Signed);
            }

            var response = await _ecfService.SignAndSend(xmlContent, doc.FileName!, doc.EmpresaId);
            if (response == null || string.IsNullOrWhiteSpace(response.TrackId))
            {
                var errorMessage = response?.ErrorMessage ?? "DGII error or signing failed. Review server logs.";
                await _sendLogService.AppendAsync(BuildLogEntry(doc, "send-local", "Error", false, errorMessage));
                return SendResult.Fail(errorMessage, "local");
            }

            doc.TrackId = response.TrackId;
            doc.CanalEnvio = "ECF";
            doc.Status = "Enviado";
            await _sendLogService.AppendAsync(BuildLogEntry(doc, "send-local", doc.Status, null, $"Documento enviado. TrackID: {doc.TrackId}"));
            return SendResult.Ok(response.TrackId, "local");
        }

        private string NormalizeStoredXml(string xmlContent, int? empresaId = null)
        {
            try
            {
                var ecf = DeserializeStoredXml(xmlContent);
                return empresaId.HasValue 
                    ? _xmlSigner.Sign(_ecfService.GenerateXml(ecf), empresaId.Value)
                    : _ecfService.SignXml(_ecfService.GenerateXml(ecf));
            }
            catch
            {
                return xmlContent;
            }
        }

        private static EcfBase DeserializeStoredXml(string xmlContent)
        {
            var doc = XDocument.Parse(xmlContent, LoadOptions.PreserveWhitespace);
            var root = doc.Root ?? throw new InvalidOperationException("XML source is empty.");

            root.Elements().Where(e => e.Name.LocalName == "Signature").Remove();

            var tipoeCf = root.Element("Encabezado")?
                .Element("IdDoc")?
                .Element("TipoeCF")?
                .Value;

            if (string.IsNullOrWhiteSpace(tipoeCf))
            {
                throw new InvalidOperationException("XML source missing TipoeCF.");
            }

            var ecfType = EcfFactory.Create(tipoeCf).GetType();
            var serializer = new XmlSerializer(ecfType);
            using var reader = doc.CreateReader();
            return (EcfBase)(serializer.Deserialize(reader)
                ?? throw new InvalidOperationException($"No se pudo deserializar el XML para e-CF {tipoeCf}."));
        }

        private async Task<SendResult> SendResumenDocumentAsync(EcfDocument doc)
        {
            if (string.IsNullOrWhiteSpace(doc.FilePath) || !System.IO.File.Exists(doc.FilePath))
            {
                await _sendLogService.AppendAsync(BuildLogEntry(doc, "send-resumen", "Error", false, "XML file not found in storage."));
                return SendResult.Fail("XML file not found in storage.", "rfce");
            }

            string originalXml = await System.IO.File.ReadAllTextAsync(doc.FilePath);
            string resumenXml = _ecfService.GenerateRfceXml(originalXml);
            string fileName = $"{doc.RncEmisor}{doc.NCF}.xml";
            var response = await _ecfService.SignAndSendResumenConsumo(resumenXml, fileName, doc.EmpresaId);
            if (response == null || !response.IsSuccess)
            {
                var errorMessage = response?.ErrorMessage ?? "DGII error or signing failed. Review server logs.";
                await _sendLogService.AppendAsync(BuildLogEntry(doc, "send-resumen", "Error", false, errorMessage));
                return SendResult.Fail(errorMessage, "rfce");
            }

            var dgiiResult = ParseDgiiResponse(response.RawResponse);
            doc.TrackId = response.TrackId;
            doc.CanalEnvio = "RFCE";
            doc.CodigoSeguridadeCF = ExtractRfceSecurityCode(resumenXml);
            doc.CodigoRespuestaDGII = dgiiResult.Code;
            doc.EstadoRespuestaDGII = dgiiResult.State;
            doc.Status = dgiiResult.State ?? "ResumenEnviado";
            doc.MensajeDGII = dgiiResult.DisplayMessage;
            doc.RespuestaDGIIRaw = response.RawResponse;
            await _sendLogService.AppendAsync(BuildLogEntry(doc, "send-resumen", doc.Status, null, doc.MensajeDGII ?? "Resumen enviado a DGII."));
            return SendResult.Ok(response.TrackId, "rfce");
        }

        private async Task<SendResult> SendGeneratedRfceDocumentAsync(RfceDocumentInfo doc)
        {
            if (string.IsNullOrWhiteSpace(doc.FilePath) || !System.IO.File.Exists(doc.FilePath))
            {
                await _sendLogService.AppendAsync(BuildRfceLogEntry(doc, "send-rfce-generated", "Error", false, "RFCE XML not found in storage."));
                return SendResult.Fail("RFCE XML not found in storage.", "rfce-generated");
            }

            string xmlContent = await System.IO.File.ReadAllTextAsync(doc.FilePath);
            var response = await _ecfService.SignAndSendResumenConsumo(xmlContent, doc.FileName, doc.EmpresaId);
            if (response == null || !response.IsSuccess)
            {
                var errorMessage = response?.ErrorMessage ?? "DGII error or signing failed. Review server logs.";
                await _sendLogService.AppendAsync(BuildRfceLogEntry(doc, "send-rfce-generated", "Error", false, errorMessage));
                return SendResult.Fail(errorMessage, "rfce-generated");
            }

            var dgiiResult = ParseDgiiResponse(response.RawResponse);
            doc.TrackId = response.TrackId;
            doc.CodigoSeguridadeCF = ExtractRfceSecurityCode(xmlContent);
            doc.CodigoRespuestaDGII = dgiiResult.Code;
            doc.Status = dgiiResult.State ?? "ResumenEnviado";
            doc.Message = dgiiResult.DisplayMessage;
            await _sendLogService.AppendAsync(BuildRfceLogEntry(doc, "send-rfce-generated", doc.Status, null, doc.Message ?? "RFCE enviado a DGII."));
            return SendResult.Ok(response.TrackId, "rfce-generated");
        }

        private static string? ExtractRfceSecurityCode(string xml)
        {
            if (string.IsNullOrWhiteSpace(xml))
            {
                return null;
            }

            try
            {
                return XDocument.Parse(xml).Root?
                    .Element("Encabezado")?
                    .Element("CodigoSeguridadeCF")?
                    .Value?
                    .Trim();
            }
            catch
            {
                return null;
            }
        }

        private static DgiiResponseInfo ParseDgiiResponse(string? rawResponse)
        {
            if (string.IsNullOrWhiteSpace(rawResponse))
            {
                return new DgiiResponseInfo(null, null, null);
            }

            try
            {
                var json = JObject.Parse(rawResponse);
                var code = json["codigo"]?.ToString();
                var state = json["estado"]?.ToString();
                var messages = json["mensajes"] as JArray;
                var details = messages == null
                    ? null
                    : string.Join("; ", messages
                        .Select(item => item?["valor"]?.ToString())
                        .Where(value => !string.IsNullOrWhiteSpace(value)));

                var summary = string.IsNullOrWhiteSpace(details)
                    ? $"{state ?? "Sin estado"}{(string.IsNullOrWhiteSpace(code) ? string.Empty : $" (codigo {code})")}"
                    : $"{state ?? "Sin estado"}{(string.IsNullOrWhiteSpace(code) ? string.Empty : $" (codigo {code})")}: {details}";

                return new DgiiResponseInfo(code, state, summary);
            }
            catch
            {
                return new DgiiResponseInfo(null, null, rawResponse);
            }
        }

        private SendLogEntry BuildLogEntry(EcfDocument doc, string channel, string status, bool? approved, string? message)
        {
            return new SendLogEntry
            {
                DocumentId = doc.Id > 0 ? doc.Id : null,
                NCF = doc.NCF,
                TipoEcf = doc.TipoEcf,
                Channel = channel,
                Status = status,
                Approved = approved,
                TrackId = doc.TrackId,
                Message = message,
                EmpresaId = doc.EmpresaId
            };
        }

        private static SendLogEntry BuildRfceLogEntry(RfceDocumentInfo doc, string channel, string status, bool? approved, string? message)
        {
            return new SendLogEntry
            {
                DocumentId = null,
                NCF = doc.ENcf,
                TipoEcf = doc.TipoEcf,
                Channel = channel,
                Status = status,
                Approved = approved,
                TrackId = doc.TrackId,
                Message = message,
                EmpresaId = doc.EmpresaId
            };
        }

        private static bool IsRfceLogChannel(string? channel)
        {
            return !string.IsNullOrWhiteSpace(channel)
                && channel.IndexOf("rfce", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public sealed class SendSelectedRequest
        {
            public List<int> Ids { get; set; } = new();
        }

        private sealed record SendResult(bool Success, string? TrackId, string Channel, string? ErrorMessage)
        {
            public static SendResult Ok(string? trackId, string channel) => new(true, trackId, channel, null);
            public static SendResult Fail(string errorMessage, string channel) => new(false, null, channel, errorMessage);
        }

        private sealed record DgiiResponseInfo(string? Code, string? State, string? DisplayMessage);

        private static string? GetNestedString(object target, string path)
        {
            object? current = target;

            foreach (var part in path.Split('.'))
            {
                if (current == null)
                {
                    return null;
                }

                var property = current.GetType().GetProperty(part, BindingFlags.Public | BindingFlags.Instance);
                if (property == null)
                {
                    return null;
                }

                current = property.GetValue(current);
            }

            return current as string;
        }

        private static string? BuildInternalTotalsWarning(EcfBase ecf)
        {
            var montoGravadoTotal = ParseInvariantDecimal(GetNestedString(ecf, "Encabezado.Totales.MontoGravadoTotal"));
            var montoExento = ParseInvariantDecimal(GetNestedString(ecf, "Encabezado.Totales.MontoExento"));
            var totalItbis = ParseInvariantDecimal(GetNestedString(ecf, "Encabezado.Totales.TotalITBIS"));
            var montoImpuestoAdicional = ParseInvariantDecimal(GetNestedString(ecf, "Encabezado.Totales.MontoImpuestoAdicional"));
            var montoTotal = ParseInvariantDecimal(GetNestedString(ecf, "Encabezado.Totales.MontoTotal"));

            if (!montoTotal.HasValue)
            {
                return null;
            }

            var expectedMontoTotal = (montoGravadoTotal ?? 0m) + (montoExento ?? 0m) + (totalItbis ?? 0m) + (montoImpuestoAdicional ?? 0m);
            expectedMontoTotal = Math.Round(expectedMontoTotal, 2, MidpointRounding.AwayFromZero);
            var diff = Math.Abs(expectedMontoTotal - montoTotal.Value);

            if (diff <= 0.01m)
            {
                return null;
            }

            return $"Inconsistencia interna de totales: MontoGravadoTotal + MontoExento + TotalITBIS + MontoImpuestoAdicional = {expectedMontoTotal:0.00}, pero MontoTotal = {montoTotal.Value:0.00}. Diferencia: {diff:0.00}.";
        }

        private static decimal? ParseInvariantDecimal(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            if (decimal.TryParse(value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var parsed))
            {
                return parsed;
            }

            if (decimal.TryParse(value, out parsed))
            {
                return parsed;
            }

            return null;
        }

        private bool IsManualB2CNcf(string? ncf)
        {
            if (string.IsNullOrWhiteSpace(ncf))
            {
                return false;
            }

            ncf = ncf.Trim();
            
            // HAL-003: Usar configuración dinámica en lugar de hardcode
            if (_dgiiOptions.B2cNcfList != null && _dgiiOptions.B2cNcfList.Any())
            {
                return _dgiiOptions.B2cNcfList.Any(x => x.Equals(ncf, StringComparison.OrdinalIgnoreCase));
            }

            // Ya no hay fallback hardcodeado. Si la lista está vacía, no se considera manual B2C.
            return false;
        }

        [HttpGet("status/{trackId}")]
        public async Task<IActionResult> GetStatus(string trackId, [FromQuery] int? empresaId = null)
        {
            try
            {
                string token = await _ecfService.GetToken(empresaId);
                if (string.IsNullOrEmpty(token))
                {
                    return BadRequest(new { error = "Failed to get token from DGII." });
                }

                string response = await _ecfService.CheckStatus(token, trackId, empresaId);
                
                // Try to deserialize for a cleaner JSON response if it's JSON
                try 
                {
                    var statusObj = Newtonsoft.Json.JsonConvert.DeserializeObject<DgiiStatusResponse>(response);
                    return Ok(statusObj);
                }
                catch
                {
                    return Ok(new { message = "Se recibio una respuesta de DGII en un formato no reconocido." });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking status for trackId {TrackId}", trackId);
                return ApiErrorResponses.StatusCode(this, 500, "No se pudo consultar el estado del documento en DGII.");
            }
        }
    }
}
