using Microsoft.AspNetCore.Mvc;
using FacturacionDGII.Core.Interfaces;
using FacturacionDGII.Core.Models;
using FacturacionDGII.Api.Helpers;
using FacturacionDGII.Infrastructure.Data;
using System.Threading.Tasks;
using FacturacionDGII.Api.Options;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Hosting;
using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace FacturacionDGII.Api.Controllers
{
    [ApiController]
    [Route("api/simulacion-data")]
    public class SimulacionDataController : ControllerBase
    {
        private readonly IECFService _ecfService;
        private readonly ApplicationDbContext _context;
        private readonly IRfceDocumentService _rfceDocumentService;
        private readonly SimulationOptions _options;
        private readonly IWebHostEnvironment _env;

        public SimulacionDataController(
            IECFService ecfService, 
            ApplicationDbContext context,
            IRfceDocumentService rfceDocumentService,
            IOptions<SimulationOptions> options,
            IWebHostEnvironment env)
        {
            _ecfService = ecfService;
            _context = context;
            _rfceDocumentService = rfceDocumentService;
            _options = options.Value;
            _env = env;
        }

        private string GetFullPath(string path)
        {
            if (string.IsNullOrEmpty(path)) return _env.ContentRootPath;
            if (Path.IsPathRooted(path)) return path;
            return Path.GetFullPath(Path.Combine(_env.ContentRootPath, path));
        }

        private string SimulatedRfceDir => GetFullPath(_options.StoredRfcesSimulatedPath);
        private string SimulatedXmlDir => GetFullPath(_options.StoredXmlsSimulatedPath);
        private string Paso4Dir => GetFullPath(_options.Paso4Path);
        private string ScriptsDir => GetFullPath(_options.ScriptsPath);
        private string GeneratedXmlsDir => GetFullPath(_options.GeneratedXmlsPath);
        private string SolutionRootDir => Path.GetFullPath(Path.Combine(_env.ContentRootPath, "..", ".."));

        [HttpGet("rfce-simulated-documents")]
        public async Task<IActionResult> GetRfceSimulatedDocuments()
        {
            try
            {
                if (!Directory.Exists(SimulatedRfceDir))
                    return Ok(Array.Empty<object>());

                var files = Directory.GetFiles(SimulatedRfceDir, "*.xml")
                    .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                var result = new List<object>();
                int seq = 1;
                foreach (var file in files)
                {
                    try
                    {
                        var xml = await System.IO.File.ReadAllTextAsync(file);
                        var doc = System.Xml.Linq.XDocument.Parse(xml);
                        var encabezado = doc.Root?.Element("Encabezado");
                        var idDoc = encabezado?.Element("IdDoc");
                        var totales = encabezado?.Element("Totales");

                        var encf = idDoc?.Element("eNCF")?.Value?.Trim() ?? string.Empty;
                        var montoStr = totales?.Element("MontoTotal")?.Value ?? "0";
                        decimal.TryParse(montoStr, System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture, out decimal monto);

                        result.Add(new
                        {
                            sequence = seq++,
                            eNcf = encf,
                            tipoEcf = idDoc?.Element("TipoeCF")?.Value?.Trim() ?? "32",
                            montoTotal = monto,
                            status = (string?)null,
                            message = (string?)null,
                            fileName = Path.GetFileName(file),
                            filePath = file
                        });
                    }
                    catch { /* skip unreadable */ }
                }

                return Ok(result);
            }
            catch (Exception)
            {
                return ApiErrorResponses.BadRequest(this, "No se pudieron listar los RFCE simulados.");
            }
        }

        [HttpGet("rfce-simulated-xml/{encf}")]
        public async Task<IActionResult> GetRfceSimulatedXml(string encf)
        {
            try
            {
                if (!Directory.Exists(SimulatedRfceDir))
                    return NotFound(new { error = "RFCE simulated directory not found." });

                var file = Directory.GetFiles(SimulatedRfceDir, "*.xml")
                    .FirstOrDefault(path =>
                    {
                        var name = Path.GetFileNameWithoutExtension(path);
                        return name.Contains(encf, StringComparison.OrdinalIgnoreCase);
                    });

                if (string.IsNullOrWhiteSpace(file) || !System.IO.File.Exists(file))
                    return NotFound(new { error = "RFCE simulated XML not found." });

                var content = await System.IO.File.ReadAllTextAsync(file);
                return Content(content, "text/xml");
            }
            catch (Exception)
            {
                return ApiErrorResponses.BadRequest(this, "No se pudo obtener el XML RFCE simulado.");
            }
        }

        [HttpGet("rfce-simulated-download/{encf}")]
        public async Task<IActionResult> DownloadRfceSimulatedXml(string encf)
        {
            try
            {
                if (!Directory.Exists(SimulatedRfceDir))
                    return NotFound(new { error = "RFCE simulated directory not found." });

                var file = Directory.GetFiles(SimulatedRfceDir, "*.xml")
                    .FirstOrDefault(path =>
                    {
                        var name = Path.GetFileNameWithoutExtension(path);
                        return name.Contains(encf, StringComparison.OrdinalIgnoreCase);
                    });

                if (string.IsNullOrWhiteSpace(file) || !System.IO.File.Exists(file))
                    return NotFound(new { error = "RFCE simulated XML not found." });

                var bytes = await System.IO.File.ReadAllBytesAsync(file);
                return File(bytes, "application/xml", Path.GetFileName(file));
            }
            catch (Exception)
            {
                return ApiErrorResponses.BadRequest(this, "No se pudo descargar el XML RFCE simulado.");
            }
        }

        [HttpPost("send-rfce-simulated/{encf}")]
        [RequireAdminApiKey]
        public async Task<IActionResult> SendRfceSimulated(string encf)
        {
            try
            {
                if (!Directory.Exists(SimulatedRfceDir))
                    return NotFound(new { error = "RFCE simulated directory not found." });

                var file = Directory.GetFiles(SimulatedRfceDir, "*.xml")
                    .FirstOrDefault(path =>
                    {
                        var name = Path.GetFileNameWithoutExtension(path);
                        return name.Contains(encf, StringComparison.OrdinalIgnoreCase);
                    });

                if (string.IsNullOrWhiteSpace(file) || !System.IO.File.Exists(file))
                    return NotFound(new { error = "RFCE simulated XML not found." });

                string xmlContent = await System.IO.File.ReadAllTextAsync(file);
                string fileName = BuildDgiiRfceFileName(xmlContent, Path.GetFileName(file));
                var response = await _ecfService.SignAndSendResumenConsumo(xmlContent, fileName);
                if (response == null || !response.IsSuccess)
                {
                    return BadRequest(new
                    {
                        error = response?.ErrorMessage ?? "DGII error or signing failed. Review server logs."
                    });
                }

                var dgiiResult = ParseDgiiResponse(response.RawResponse);
                return Ok(new
                {
                    trackId = response.TrackId,
                    status = dgiiResult.State ?? "ResumenEnviado",
                    ncf = encf,
                    message = dgiiResult.DisplayMessage,
                    codigoRespuestaDGII = dgiiResult.Code
                });
            }
            catch (Exception)
            {
                return ApiErrorResponses.BadRequest(this, "No se pudo enviar el RFCE simulado.");
            }
        }

        private static string BuildDgiiRfceFileName(string xmlContent, string fallbackFileName)
        {
            try
            {
                var doc = XDocument.Parse(xmlContent);
                var encabezado = doc.Root?.Element("Encabezado");
                var idDoc = encabezado?.Element("IdDoc");
                var emisor = encabezado?.Element("Emisor");
                var encf = idDoc?.Element("eNCF")?.Value?.Trim();
                var rncEmisor = emisor?.Element("RNCEmisor")?.Value?.Trim();

                if (!string.IsNullOrWhiteSpace(encf) && !string.IsNullOrWhiteSpace(rncEmisor))
                {
                    return $"{rncEmisor}{encf}.xml";
                }
            }
            catch
            {
                // Keep the fallback file name if the XML cannot be parsed.
            }

            return fallbackFileName;
        }

        [HttpPost("regenerate")]
        [RequireAdminApiKey]
        public async Task<IActionResult> RegenerateAllXmls()
        {
            if (!_options.Enabled) return ApiErrorResponses.BadRequest(this, "El módulo de simulación está desactivado.");

            try
            {
                string scriptPath = Path.Combine(ScriptsDir, _options.GenerateModularScript);
                string generatedDir = GeneratedXmlsDir;
                string simulatedDir = SimulatedXmlDir;

                // ── 0. Limpiar carpeta GeneratedXMLs ──────────────────────────────
                if (!Directory.Exists(generatedDir)) Directory.CreateDirectory(generatedDir);
                else foreach (var f in Directory.GetFiles(generatedDir, "*.xml")) System.IO.File.Delete(f);

                // ── 1. Ejecutar generate_modular.py ──────────────────────────────
                var pyProcess = new System.Diagnostics.Process
                {
                    StartInfo = new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = "python",
                        Arguments = $"\"{scriptPath}\"",
                        WorkingDirectory = SolutionRootDir,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    }
                };
                pyProcess.Start();
                var outTask = pyProcess.StandardOutput.ReadToEndAsync();
                var errTask = pyProcess.StandardError.ReadToEndAsync();
                await Task.WhenAll(outTask, errTask);
                await pyProcess.WaitForExitAsync();

                string pyOut = outTask.Result;
                string pyErr = errTask.Result;

                if (pyProcess.ExitCode != 0)
                    return ApiErrorResponses.BadRequest(this, "No se pudo regenerar la simulacion desde el script.");

                var generatedFiles = Directory.GetFiles(generatedDir, "*.xml");
                if (generatedFiles.Length == 0)
                    return BadRequest(new { error = "El script no generó archivos XML en GeneratedXMLs/" });

                // ── 2. Limpiar carpeta StoredXMLsSimulated ───────────────────────
                if (!Directory.Exists(simulatedDir)) Directory.CreateDirectory(simulatedDir);
                else foreach (var f in Directory.GetFiles(simulatedDir, "*.xml")) System.IO.File.Delete(f);

                // ── 3. Firmar cada XML y guardar en StoredXMLsSimulated ──────────
                int signed = 0;
                foreach (var file in generatedFiles)
                {
                    string raw = await System.IO.File.ReadAllTextAsync(file);
                    string signedXml = _ecfService.SignXml(raw);
                    string dest = Path.Combine(simulatedDir, Path.GetFileName(file));
                    await System.IO.File.WriteAllTextAsync(dest, signedXml, System.Text.Encoding.UTF8);
                    signed++;
                }

                // ── 4. Limpiar BD — todos los registros ──────────────────────────
                var allDocs = _context.EcfDocuments.ToList();
                _context.EcfDocuments.RemoveRange(allDocs);
                await _context.SaveChangesAsync();

                // ── 5. Cargar desde StoredXMLsSimulated a la BD ──────────────────
                int added = 0;
                foreach (var file in Directory.GetFiles(simulatedDir, "*.xml"))
                {
                    string content = await System.IO.File.ReadAllTextAsync(file);
                    var docX = XDocument.Parse(content);
                    XNamespace ns = docX.Root?.GetDefaultNamespace() ?? XNamespace.None;
                    var encabezado = docX.Root?.Element(ns + "Encabezado");
                    var idDoc = encabezado?.Element(ns + "IdDoc");
                    var emisor = encabezado?.Element(ns + "Emisor");
                    var totales = encabezado?.Element(ns + "Totales");

                    var ncf = idDoc?.Element(ns + "eNCF")?.Value;
                    if (string.IsNullOrEmpty(ncf)) continue;

                    var ecfDoc = new EcfDocument
                    {
                        NCF = ncf,
                        FileName = Path.GetFileName(file),
                        FilePath = file,
                        Status = "Local",
                        CanalEnvio = "ECF",
                        CreatedAt = DateTime.UtcNow,
                        TipoEcf = idDoc?.Element(ns + "TipoeCF")?.Value,
                        RncEmisor = emisor?.Element(ns + "RNCEmisor")?.Value,
                    };

                    if (decimal.TryParse(totales?.Element(ns + "MontoTotal")?.Value,
                        System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.InvariantCulture,
                        out decimal total)) ecfDoc.MontoTotal = total;

                    _context.EcfDocuments.Add(ecfDoc);
                    added++;
                }
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = $"Regeneración completa: {signed} XMLs generados desde Excel, firmados y cargados.",
                    generados = signed,
                    cargados = added,
                    pythonOutput = pyOut
                });
            }
            catch (Exception)
            {
                return ApiErrorResponses.BadRequest(this, "No se pudo completar la regeneracion de XML simulados.");
            }
        }

        private static (string? Code, string? State, string? DisplayMessage) ParseDgiiResponse(string? rawResponse)
        {
            if (string.IsNullOrWhiteSpace(rawResponse))
                return (null, null, null);

            try
            {
                var doc = XDocument.Parse(rawResponse);
                var root = doc.Root;
                var code = root?.Descendants().FirstOrDefault(e => e.Name.LocalName.Equals("Codigo", StringComparison.OrdinalIgnoreCase))?.Value
                    ?? root?.Descendants().FirstOrDefault(e => e.Name.LocalName.Equals("CodigodeRespuesta", StringComparison.OrdinalIgnoreCase))?.Value;
                var state = root?.Descendants().FirstOrDefault(e => e.Name.LocalName.Equals("Estado", StringComparison.OrdinalIgnoreCase))?.Value;
                var message = root?.Descendants().FirstOrDefault(e =>
                        e.Name.LocalName.Equals("Mensaje", StringComparison.OrdinalIgnoreCase) ||
                        e.Name.LocalName.Equals("MensajedeRespuesta", StringComparison.OrdinalIgnoreCase))
                    ?.Value;

                string? display = state;
                if (!string.IsNullOrWhiteSpace(code))
                {
                    display = string.IsNullOrWhiteSpace(message)
                        ? $"{state} (codigo {code})"
                        : $"{state} (codigo {code}): {message}";
                }
                else if (!string.IsNullOrWhiteSpace(message))
                {
                    display = message;
                }

                return (code, state, display);
            }
            catch
            {
                return (null, null, rawResponse);
            }
        }

        [HttpPost("sign-and-generate-rfce")]
        [RequireAdminApiKey]
        public async Task<IActionResult> SignAndGenerateRfce()
        {
            if (!_options.Enabled) return ApiErrorResponses.BadRequest(this, "El módulo de simulación está desactivado.");

            try
            {
                var result = await _rfceDocumentService.ProcessSimulationFilesAsync(
                    GeneratedXmlsDir, 
                    SimulatedXmlDir, 
                    SimulatedRfceDir, 
                    Paso4Dir);

                return Ok(new { 
                    message = "Proceso de firma y generación de RFCE completado.", 
                    signedEcf = result.signed, 
                    generatedRfce = result.generated,
                    simulatedDir = SimulatedXmlDir,
                    rfceSimulatedDir = SimulatedRfceDir
                });
            }
            catch (Exception ex)
            {
                return ApiErrorResponses.BadRequest(this, $"Error: {ex.Message}");
            }
        }

        [HttpPost("generate-rfce-from-excel")]
        [RequireAdminApiKey]
        public async Task<IActionResult> GenerateRfceFromExcel()
        {
            if (!_options.Enabled) return ApiErrorResponses.BadRequest(this, "El módulo de simulación está desactivado.");

            try
            {
                string excelPath = GetFullPath(_options.ExcelSimulationPath);
                if (!System.IO.File.Exists(excelPath))
                    return BadRequest(new { error = $"Excel no encontrado en: {excelPath}" });

                int generated = await _rfceDocumentService.GenerateFromExcelAsync(excelPath);

                return Ok(new { 
                    message = $"Se generaron {generated} RFCEs desde la pestaña 'RFCE' del Excel.", 
                    generatedCount = generated 
                });
            }
            catch (Exception ex)
            {
                return ApiErrorResponses.BadRequest(this, $"Error al generar RFCE desde Excel: {ex.Message}");
            }
        }

        [HttpPost("load-to-database")]
        [RequireAdminApiKey]
        public async Task<IActionResult> LoadToDatabase()
        {
            if (!_options.Enabled) return ApiErrorResponses.BadRequest(this, "El módulo de simulación está desactivado.");

            try
            {
                string simulatedDir = SimulatedXmlDir;
                if (!Directory.Exists(simulatedDir))
                    return BadRequest(new { error = "StoredXMLsSimulated dir not found." });

                var files = Directory.GetFiles(simulatedDir, "*.xml");
                int added = 0;

                foreach (var file in files)
                {
                    string content = await System.IO.File.ReadAllTextAsync(file);
                    var docX = XDocument.Parse(content);
                    var encabezado = docX.Root?.Element("Encabezado");
                    var idDoc = encabezado?.Element("IdDoc");
                    var emisor = encabezado?.Element("Emisor");
                    var totales = encabezado?.Element("Totales");

                    var ncf = idDoc?.Element("eNCF")?.Value;
                    if (string.IsNullOrEmpty(ncf)) continue;

                    // Check if already exists
                    var existing = await _context.EcfDocuments.FirstOrDefaultAsync(d => d.NCF == ncf);
                    if (existing != null)
                    {
                        if (existing.Status == "Local")
                        {
                            existing.MontoTotal = decimal.TryParse(totales?.Element("MontoTotal")?.Value, out decimal t) ? t : existing.MontoTotal;
                            existing.TipoEcf = idDoc?.Element("TipoeCF")?.Value;
                            existing.RncEmisor = emisor?.Element("RNCEmisor")?.Value;
                            existing.CreatedAt = DateTime.UtcNow;
                            _context.EcfDocuments.Update(existing);
                            added++;
                        }
                        continue;
                    }

                    var doc = new EcfDocument
                    {
                        NCF = ncf,
                        FileName = Path.GetFileName(file),
                        FilePath = file,
                        Status = "Local",
                        CanalEnvio = "ECF",
                        CreatedAt = DateTime.UtcNow,
                        TipoEcf = idDoc?.Element("TipoeCF")?.Value,
                        RncEmisor = emisor?.Element("RNCEmisor")?.Value,
                    };

                    if (decimal.TryParse(totales?.Element("MontoTotal")?.Value, out decimal total)) doc.MontoTotal = total;
                    
                    _context.EcfDocuments.Add(doc);
                    added++;
                }

                await _context.SaveChangesAsync();
                return Ok(new { message = $"Added {added} documents to database.", totalAdded = added });
            }
            catch (Exception)
            {
                return ApiErrorResponses.BadRequest(this, "No se pudieron cargar los documentos simulados en la base de datos.");
            }
        }

        [HttpPost("increase-excel-encf")]
        [RequireAdminApiKey]
        public async Task<IActionResult> IncreaseExcelEncf([FromQuery] int increase = 10)
        {
            if (!_options.Enabled) return ApiErrorResponses.BadRequest(this, "El módulo de simulación está desactivado.");

            try
            {
                string scriptPath = Path.Combine(ScriptsDir, _options.UpdateExcelScript);
                var process = new System.Diagnostics.Process
                {
                    StartInfo = new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = "python",
                        Arguments = $"\"{scriptPath}\" {increase}",
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    }
                };

                process.Start();
                string output = await process.StandardOutput.ReadToEndAsync();
                string error = await process.StandardError.ReadToEndAsync();
                await process.WaitForExitAsync();

                if (process.ExitCode != 0)
                {
                    return BadRequest(new
                    {
                        error = "Error running script",
                        traceId = HttpContext.TraceIdentifier
                    });
                }

                return Ok(new { message = output.Trim() });
            }
            catch (Exception)
            {
                return ApiErrorResponses.BadRequest(this, "No se pudo incrementar el Excel de simulacion.");
            }
        }

        [HttpPost("clear-simulations")]
        [RequireAdminApiKey]
        public async Task<IActionResult> ClearSimulations()
        {
            if (!_options.Enabled) return ApiErrorResponses.BadRequest(this, "El módulo de simulación está desactivado.");

            try
            {
                string simulatedDir = SimulatedXmlDir;
                string rfceSimulatedDir = SimulatedRfceDir;
                string paso4Dir = Paso4Dir;

                if (Directory.Exists(simulatedDir))
                    foreach (var f in Directory.GetFiles(simulatedDir, "*.xml")) System.IO.File.Delete(f);

                if (Directory.Exists(rfceSimulatedDir))
                    foreach (var f in Directory.GetFiles(rfceSimulatedDir, "*.xml")) System.IO.File.Delete(f);

                if (Directory.Exists(paso4Dir))
                {
                    foreach (var d in Directory.GetDirectories(paso4Dir)) Directory.Delete(d, true);
                    foreach (var f in Directory.GetFiles(paso4Dir)) System.IO.File.Delete(f);
                }

                // Clear from Database - ALL simulation records
                var allDocs = _context.EcfDocuments.ToList();
                _context.EcfDocuments.RemoveRange(allDocs);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Simulaciones limpiadas correctamente (Archivos y Base de Datos)." });
            }
            catch (Exception)
            {
                return ApiErrorResponses.BadRequest(this, "No se pudieron limpiar las simulaciones.");
            }
        }
        [HttpPost("open-excel")]
        [RequireAdminApiKey]
        public async Task<IActionResult> OpenExcel()
        {
            if (!_options.Enabled) return ApiErrorResponses.BadRequest(this, "El módulo de simulación está desactivado.");

            try
            {
                string path = GetFullPath(_options.ExcelSimulationPath);
                if (!System.IO.File.Exists(path)) return BadRequest(new { error = "Archivo no encontrado en: " + path });

                var bytes = await System.IO.File.ReadAllBytesAsync(path);
                return File(
                    bytes,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    Path.GetFileName(path));
            }
            catch (Exception)
            {
                return ApiErrorResponses.BadRequest(this, "No se pudo abrir el archivo Excel de simulacion.");
            }
        }
    }
}
