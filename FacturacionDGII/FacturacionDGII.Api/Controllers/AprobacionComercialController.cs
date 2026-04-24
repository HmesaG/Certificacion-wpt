using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using FacturacionDGII.Core.Interfaces;
using FacturacionDGII.Core.Models;
using FacturacionDGII.Api.Helpers;
using FacturacionDGII.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;

using Microsoft.Extensions.Logging;

namespace FacturacionDGII.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AprobacionComercialController : ControllerBase
    {
        private readonly IAcecfDocumentService _acecfService;
        private readonly IECFService _ecfService;
        private readonly ISendLogService _sendLogService;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AprobacionComercialController> _logger;

        public AprobacionComercialController(
            IAcecfDocumentService acecfService,
            IECFService ecfService,
            ISendLogService sendLogService,
            ApplicationDbContext context,
            ILogger<AprobacionComercialController> logger)
        {
            _acecfService = acecfService;
            _ecfService = ecfService;
            _sendLogService = sendLogService;
            _context = context;
            _logger = logger;
        }

        [HttpGet("documents")]
        public async Task<IActionResult> GetDocuments([FromQuery] int? empresaId = null)
        {
            var scope = await ResolveEmpresaScopeAsync(empresaId);
            var docs = await _acecfService.ListAsync(scope?.Rnc);
            return Ok(docs.OrderBy(d => d.Sequence));
        }

        [HttpGet("xml/{encf}")]
        public async Task<IActionResult> GetXml(string encf, [FromQuery] bool signed = false)
        {
            var content = await _acecfService.GetXmlContentAsync(encf, signed);
            if (string.IsNullOrWhiteSpace(content))
            {
                return NotFound(new { error = "XML no encontrado." });
            }

            return Content(content, "text/xml");
        }

        [HttpGet("download/{encf}")]
        public async Task<IActionResult> DownloadXml(string encf, [FromQuery] bool signed = false)
        {
            var doc = await _acecfService.GetByEncfAsync(encf);
            if (doc == null)
            {
                return NotFound(new { error = "Documento ACECF no encontrado." });
            }

            string? path = signed ? doc.SignedFilePath : doc.FilePath;
            string? fileName = signed ? doc.SignedFileName : doc.FileName;
            if (string.IsNullOrWhiteSpace(path) || !System.IO.File.Exists(path))
            {
                return NotFound(new { error = "XML no encontrado." });
            }

            var bytes = await System.IO.File.ReadAllBytesAsync(path);
            return File(bytes, "application/xml", fileName ?? $"{doc.ENcf}.xml");
        }

        [HttpDelete("all")]
        [RequireAdminApiKey]
        public async Task<IActionResult> ClearAll([FromQuery] int? empresaId = null)
        {
            var scope = await ResolveEmpresaScopeAsync(empresaId);
            int deleted = await _acecfService.ClearAsync(scope?.Rnc);
            return Ok(new { message = "Documentos ACECF eliminados.", deleted });
        }

        [HttpPost("process-excel")]
        public async Task<IActionResult> ProcessExcel(IFormFile file, [FromQuery] int? empresaId = null)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { error = "No file uploaded." });
            }

            string tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".xlsx");
            try
            {
                using (var stream = new FileStream(tempPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var scope = await ResolveEmpresaScopeAsync(empresaId);
                int generated = await _acecfService.GenerateFromExcelAsync(tempPath, scope?.Rnc);
                return Ok(new { message = $"Generados {generated} documentos ACECF.", generatedCount = generated });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing commercial approval Excel");
                return ApiErrorResponses.BadRequest(this, "No se pudo procesar el Excel de aprobaciones comerciales.");
            }
            finally
            {
                if (System.IO.File.Exists(tempPath))
                {
                    System.IO.File.Delete(tempPath);
                }
            }
        }

        [HttpPost("validate/{encf}")]
        public async Task<IActionResult> Validate(string encf, [FromQuery] bool signed = false)
        {
            var result = await _acecfService.ValidateAsync(encf, signed);
            if (!result.IsValid)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("sign/{encf}")]
        public async Task<IActionResult> Sign(string encf, [FromQuery] int? empresaId = null)
        {
            try
            {
                var scope = await ResolveEmpresaScopeAsync(empresaId);
                var doc = await _acecfService.SignAsync(encf, scope?.Rnc);
                return Ok(new
                {
                    doc.ENcf,
                    doc.Status,
                    doc.Message,
                    doc.SignedFileName
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error signing ACECF document {Encf}", encf);
                return ApiErrorResponses.BadRequest(this, "No se pudo firmar el documento ACECF.");
            }
        }

        [HttpPost("sign-all")]
        public async Task<IActionResult> SignAll([FromQuery] int? empresaId = null)
        {
            var scope = await ResolveEmpresaScopeAsync(empresaId);
            var docs = await _acecfService.ListAsync(scope?.Rnc);
            int signedCount = 0;
            int failedCount = 0;
            var results = new List<object>();

            foreach (var doc in docs)
            {
                try
                {
                    var signed = await _acecfService.SignAsync(doc.ENcf, scope?.Rnc);
                    signedCount++;
                    results.Add(new { encf = signed.ENcf, success = true, status = signed.Status, message = signed.Message });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error signing ACECF document {Encf} in batch", doc.ENcf);
                    failedCount++;
                    results.Add(new { encf = doc.ENcf, success = false, message = "No se pudo firmar el documento ACECF." });
                }
            }

            return Ok(new { message = $"Firmados {signedCount} ACECF.", signedCount, failedCount, results });
        }

        [HttpPost("send/{encf}")]
        public async Task<IActionResult> Send(string encf, [FromQuery] int? empresaId = null)
        {
            var scope = await ResolveEmpresaScopeAsync(empresaId);
            var outcome = await SendDocumentAsync(encf, "acecf-send", scope?.Rnc);
            if (!outcome.Success)
            {
                return BadRequest(new { error = outcome.ErrorMessage });
            }

            return Ok(outcome.Payload);
        }

        [HttpPost("send-all")]
        public async Task<IActionResult> SendAll([FromQuery] int? empresaId = null)
        {
            var scope = await ResolveEmpresaScopeAsync(empresaId);
            var docs = await _acecfService.ListAsync(scope?.Rnc);
            int sentCount = 0;
            int failedCount = 0;
            var results = new List<object>();

            foreach (var doc in docs)
            {
                var outcome = await SendDocumentAsync(doc.ENcf, "acecf-send-all", scope?.Rnc);
                if (outcome.Success)
                {
                    sentCount++;
                }
                else
                {
                    failedCount++;
                }

                results.Add(outcome.Payload ?? new { encf = doc.ENcf, success = false, message = outcome.ErrorMessage });
            }

            return Ok(new { message = $"Procesados {docs.Count} ACECF.", sentCount, failedCount, results });
        }

        [HttpPost("resend-rejected")]
        public async Task<IActionResult> ResendRejected([FromQuery] int? empresaId = null)
        {
            var scope = await ResolveEmpresaScopeAsync(empresaId);
            var docs = (await _acecfService.ListAsync(scope?.Rnc))
                .Where(d => string.Equals(d.Status, "Rechazado", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(d.EstadoRespuestaDGII, "Rechazado", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(d.CodigoRespuestaDGII, "2", StringComparison.OrdinalIgnoreCase))
                .ToList();

            int resentCount = 0;
            int failedCount = 0;
            var results = new List<object>();

            foreach (var doc in docs)
            {
                var outcome = await SendDocumentAsync(doc.ENcf, "acecf-resend", scope?.Rnc);
                if (outcome.Success)
                {
                    resentCount++;
                }
                else
                {
                    failedCount++;
                }

                results.Add(outcome.Payload ?? new { encf = doc.ENcf, success = false, message = outcome.ErrorMessage });
            }

            return Ok(new { message = $"Reenvio ACECF completado.", resentCount, failedCount, results });
        }

        [HttpPost("status/{encf}")]
        public async Task<IActionResult> GetStatus(string encf, [FromQuery] int? empresaId = null)
        {
            var scope = await ResolveEmpresaScopeAsync(empresaId);
            var doc = await _acecfService.GetByEncfAsync(encf, scope?.Rnc);
            if (doc == null)
            {
                return NotFound(new { error = "Documento ACECF no encontrado." });
            }

            if (string.IsNullOrWhiteSpace(doc.TrackId))
            {
                return Ok(new
                {
                    encf = doc.ENcf,
                    status = doc.Status,
                    codigo = doc.CodigoRespuestaDGII,
                    estado = doc.EstadoRespuestaDGII,
                    message = doc.Message ?? "La respuesta de aprobacion comercial no expone TrackId en este documento.",
                    rawResponseAvailable = !string.IsNullOrWhiteSpace(doc.RawResponse)
                });
            }

            try
            {
                var resolvedEmpresaId = ResolveEmpresaIdByRnc(doc.RncEmisor);
                string token = await _ecfService.GetToken(resolvedEmpresaId);
                if (string.IsNullOrWhiteSpace(token))
                {
                    return BadRequest(new { error = "No fue posible obtener token DGII." });
                }

                string response = await _ecfService.CheckStatus(token, doc.TrackId, resolvedEmpresaId);
                if (string.IsNullOrWhiteSpace(response))
                {
                    return BadRequest(new { error = "No se obtuvo respuesta de consulta de estado." });
                }

                var dgiiResult = ParseDgiiResponse(response);
                doc.CodigoRespuestaDGII = dgiiResult.Code;
                doc.EstadoRespuestaDGII = dgiiResult.State;
                doc.Status = dgiiResult.State ?? doc.Status;
                doc.Message = dgiiResult.DisplayMessage ?? doc.Message;
                doc.RawResponse = response;
                await _acecfService.SaveAsync(doc);
                await AppendLogAsync(doc, "acecf-status", doc.Status, doc.Message, resolvedEmpresaId);

                return Ok(new
                {
                    encf = doc.ENcf,
                    status = doc.Status,
                    codigo = doc.CodigoRespuestaDGII,
                    estado = doc.EstadoRespuestaDGII,
                    message = doc.Message,
                    rawResponseAvailable = !string.IsNullOrWhiteSpace(doc.RawResponse)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking status for ACECF document {Encf}", encf);
                return ApiErrorResponses.BadRequest(this, "No se pudo consultar el estado del documento ACECF.");
            }
        }

        [HttpGet("send-log")]
        public async Task<IActionResult> GetSendLog([FromQuery] int? empresaId = null)
        {
            var entries = await _sendLogService.GetEntriesAsync();
            var scope = await ResolveEmpresaScopeAsync(empresaId);
            var allowedNcfs = scope == null
                ? null
                : (await _acecfService.ListAsync(scope.Rnc))
                    .Select(doc => doc.ENcf)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);
            var filtered = entries
                .Where(entry => !string.IsNullOrWhiteSpace(entry.Channel) && entry.Channel.StartsWith("acecf", StringComparison.OrdinalIgnoreCase))
                .Where(entry => allowedNcfs == null || (!string.IsNullOrWhiteSpace(entry.NCF) && allowedNcfs.Contains(entry.NCF)))
                .OrderBy(e => e.Sequence)
                .ToList();

            return Ok(filtered);
        }

        private async Task<(bool Success, string? ErrorMessage, object? Payload)> SendDocumentAsync(string encf, string channel, string? rncEmisor = null)
        {
            try
            {
                var doc = await _acecfService.GetByEncfAsync(encf, rncEmisor);
                if (doc == null)
                {
                    return (false, "Documento ACECF no encontrado.", null);
                }

                if (string.IsNullOrWhiteSpace(doc.SignedFilePath) || !System.IO.File.Exists(doc.SignedFilePath))
                {
                    doc = await _acecfService.SignAsync(doc.ENcf, rncEmisor);
                }

                string signedXml = await System.IO.File.ReadAllTextAsync(doc.SignedFilePath!);
                var empresaId = ResolveEmpresaIdByRnc(doc.RncEmisor);
                var response = await _ecfService.SendSignedAprobacionComercial(signedXml, doc.SignedFileName ?? doc.FileName, empresaId);
                var dgiiResult = ParseDgiiResponse(response.RawResponse);

                bool finalSuccess = response.IsSuccess
                    || string.Equals(dgiiResult.Code, "01", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(dgiiResult.State, "Aceptado", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(dgiiResult.State, "OK", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(dgiiResult.State, "Recibido", StringComparison.OrdinalIgnoreCase)
                    || (!string.IsNullOrWhiteSpace(dgiiResult.State) && dgiiResult.State.Contains("Aprobada", StringComparison.OrdinalIgnoreCase));

                doc.TrackId = dgiiResult.TrackId ?? response.TrackId;
                doc.CodigoRespuestaDGII = dgiiResult.Code;
                doc.EstadoRespuestaDGII = dgiiResult.State;
                doc.Status = !string.IsNullOrWhiteSpace(dgiiResult.State)
                    ? dgiiResult.State!
                    : (finalSuccess ? "Enviado" : "Rechazado");
                doc.Message = dgiiResult.DisplayMessage ?? response.ErrorMessage;
                doc.RawResponse = response.RawResponse;
                doc.UpdatedAt = DateTime.UtcNow;
                await _acecfService.SaveAsync(doc);
                await AppendLogAsync(doc, channel, doc.Status, doc.Message, empresaId);

                if (!finalSuccess && string.IsNullOrWhiteSpace(doc.CodigoRespuestaDGII))
                {
                    return (false, response.ErrorMessage ?? "DGII rechazo el documento.", new
                    {
                        encf = doc.ENcf,
                        success = false,
                        status = doc.Status,
                        message = doc.Message
                    });
                }

                return (true, null, new
                {
                    encf = doc.ENcf,
                    success = finalSuccess,
                    status = doc.Status,
                    code = doc.CodigoRespuestaDGII,
                    state = doc.EstadoRespuestaDGII,
                    trackId = doc.TrackId,
                    message = doc.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending ACECF document {Encf}", encf);
                return (false, "No se pudo completar la operacion ACECF.", null);
            }
        }

        private async Task<Empresa?> ResolveEmpresaScopeAsync(int? empresaId)
        {
            if (!empresaId.HasValue || empresaId.Value <= 0)
            {
                return null;
            }

            return await _context.Empresas.FindAsync(empresaId.Value);
        }

        private int? ResolveEmpresaIdByRnc(string? rncEmisor)
        {
            if (string.IsNullOrWhiteSpace(rncEmisor))
            {
                return null;
            }

            return _context.Empresas
                .Where(e => e.Activa && e.Rnc == rncEmisor)
                .Select(e => (int?)e.Id)
                .FirstOrDefault();
        }

        private async Task AppendLogAsync(AcecfDocumentInfo doc, string channel, string? status, string? message, int? empresaId = null)
        {
            await _sendLogService.AppendAsync(new SendLogEntry
            {
                DocumentId = null,
                NCF = doc.ENcf,
                TipoEcf = "ACECF",
                Channel = channel,
                Status = status,
                Approved = ResolveApproved(status),
                TrackId = doc.TrackId,
                Message = message,
                EmpresaId = empresaId ?? doc.EmpresaId
            });
        }

        private static bool? ResolveApproved(string? status)
        {
            if (string.Equals(status, "Aceptado", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(status, "OK", StringComparison.OrdinalIgnoreCase) ||
                (!string.IsNullOrWhiteSpace(status) && status.Contains("Aprobada", StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }

            if (string.Equals(status, "Rechazado", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(status, "Error", StringComparison.OrdinalIgnoreCase) ||
                (!string.IsNullOrWhiteSpace(status) && status.Contains("Rechazada", StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            return null;
        }

        private static DgiiResponseInfo ParseDgiiResponse(string? rawResponse)
        {
            if (string.IsNullOrWhiteSpace(rawResponse))
            {
                return new DgiiResponseInfo(null, null, null, null);
            }

            try
            {
                var json = JObject.Parse(rawResponse);
                var code = json["codigo"]?.ToString();
                var state = json["estado"]?.ToString() ?? json["Estado"]?.ToString();
                var trackId = json["trackId"]?.ToString();

                string? details = null;
                if (json["mensaje"] is JArray messageArray)
                {
                    details = string.Join("; ", messageArray.Select(item => item?.ToString()).Where(value => !string.IsNullOrWhiteSpace(value)));
                }
                else if (json["mensaje"] != null)
                {
                    details = json["mensaje"]?.ToString();
                }
                else if (json["mensajes"] is JArray messagesArray)
                {
                    details = string.Join("; ", messagesArray
                        .Select(item => item?["valor"]?.ToString() ?? item?.ToString())
                        .Where(value => !string.IsNullOrWhiteSpace(value)));
                }

                var summary = string.IsNullOrWhiteSpace(details)
                    ? $"{state ?? "Sin estado"}{(string.IsNullOrWhiteSpace(code) ? string.Empty : $" (codigo {code})")}"
                    : $"{state ?? "Sin estado"}{(string.IsNullOrWhiteSpace(code) ? string.Empty : $" (codigo {code})")}: {details}";

                return new DgiiResponseInfo(code, state, trackId, summary);
            }
            catch
            {
                return new DgiiResponseInfo(null, null, null, rawResponse);
            }
        }

        private sealed record DgiiResponseInfo(string? Code, string? State, string? TrackId, string? DisplayMessage);
    }
}
