using Microsoft.AspNetCore.Mvc;
using FacturacionDGII.Core.Interfaces;
using FacturacionDGII.Core.Models;
using FacturacionDGII.Infrastructure.Data;
using System.Threading.Tasks;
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

        public SimulacionDataController(
            IECFService ecfService, 
            ApplicationDbContext context,
            IRfceDocumentService rfceDocumentService)
        {
            _ecfService = ecfService;
            _context = context;
            _rfceDocumentService = rfceDocumentService;
        }

        private static readonly string SimulatedRfceDir =
            @"e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt\FacturacionDGII\FacturacionDGII.Api\StoredRFCEsSimulated";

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
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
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
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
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
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("send-rfce-simulated/{encf}")]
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
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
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
        public async Task<IActionResult> RegenerateAllXmls()
        {
            try
            {
                string projRoot = @"e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt";
                string scriptPath = Path.Combine(projRoot, "generate_modular.py");
                string generatedDir = Path.Combine(projRoot, "GeneratedXMLs");
                string simulatedDir = @"e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt\FacturacionDGII\FacturacionDGII.Api\StoredXMLsSimulated";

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
                        WorkingDirectory = projRoot,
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
                    return BadRequest(new { error = "Error ejecutando generate_modular.py", detail = pyErr });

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
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message, stackTrace = ex.StackTrace });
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
        public async Task<IActionResult> SignAndGenerateRfce()
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                // We'll use absolute paths from appsettings or defaults
                string simulatedDir = Path.Combine(Directory.GetParent(baseDir).Parent.Parent.FullName, "StoredXMLsSimulated");
                string rfceSimulatedDir = Path.Combine(Directory.GetParent(baseDir).Parent.Parent.FullName, "StoredRFCEsSimulated");
                string paso4Dir = Path.Combine(Directory.GetParent(baseDir).Parent.Parent.FullName, "Simulacion_Paso4");

                // If simulatedDir doesn't exist where I think, I'll use the one from the terminal
                if (!Directory.Exists(simulatedDir))
                {
                    simulatedDir = @"e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt\FacturacionDGII\FacturacionDGII.Api\StoredXMLsSimulated";
                    rfceSimulatedDir = @"e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt\FacturacionDGII\FacturacionDGII.Api\StoredRFCEsSimulated";
                    paso4Dir = @"e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt\FacturacionDGII\FacturacionDGII.Api\Simulacion_Paso4";
                }

                if (!Directory.Exists(simulatedDir))
                    return BadRequest(new { error = $"Source dir not found: {simulatedDir}" });

                if (!Directory.Exists(rfceSimulatedDir)) Directory.CreateDirectory(rfceSimulatedDir);
                else 
                {
                    // Clear existing RFCEs to ensure only the requested 4 remain
                    foreach (var f in Directory.GetFiles(rfceSimulatedDir, "*.xml")) System.IO.File.Delete(f);
                }
                if (!Directory.Exists(paso4Dir)) Directory.CreateDirectory(paso4Dir);

                var files = Directory.GetFiles(simulatedDir, "*.xml");
                int signedEcf = 0;
                int generatedRfce = 0;

                foreach (var file in files)
                {
                    string content = await System.IO.File.ReadAllTextAsync(file);
                    
                    // 1. Sign ECF
                    string signedEcfXml = _ecfService.SignXml(content);
                    await System.IO.File.WriteAllTextAsync(file, signedEcfXml, System.Text.Encoding.UTF8);
                    signedEcf++;

                    // 2. Identify if it needs RFCE (Tipo 32 < 250k)
                    var doc = XDocument.Parse(signedEcfXml);
                    var tipoeCf = doc.Root?.Element("Encabezado")?.Element("IdDoc")?.Element("TipoeCF")?.Value;
                    var encf = doc.Root?.Element("Encabezado")?.Element("IdDoc")?.Element("eNCF")?.Value;
                    var montoTotalStr = doc.Root?.Element("Encabezado")?.Element("Totales")?.Element("MontoTotal")?.Value;
                    decimal.TryParse(montoTotalStr, out decimal montoTotal);

                    if (tipoeCf == "32" && montoTotal < 250000)
                    {
                        // 3. Generate RFCE
                        string rfceXml = _ecfService.GenerateRfceXml(signedEcfXml);
                        string rfceFileName = Path.GetFileName(file).Replace(".xml", "_RFCE.xml");
                        string rfcePath = Path.Combine(rfceSimulatedDir, rfceFileName);
                        await System.IO.File.WriteAllTextAsync(rfcePath, rfceXml, System.Text.Encoding.UTF8);
                        generatedRfce++;

                        // Copy RFCE to Paso4 if folder exists
                        if (!string.IsNullOrEmpty(encf))
                        {
                            string ncfFolder = Path.Combine(paso4Dir, encf);
                            if (Directory.Exists(ncfFolder))
                            {
                                System.IO.File.Copy(rfcePath, Path.Combine(ncfFolder, rfceFileName), true);
                            }
                        }
                    }
                    else if (tipoeCf == "32")
                    {
                        // REMOVE RFCE from Paso4 if it was there before (Cleanup)
                        if (!string.IsNullOrEmpty(encf))
                        {
                            string ncfFolder = Path.Combine(paso4Dir, encf);
                            if (Directory.Exists(ncfFolder))
                            {
                                string rfceFileName = Path.GetFileName(file).Replace(".xml", "_RFCE.xml");
                                string oldRfce = Path.Combine(ncfFolder, rfceFileName);
                                if (System.IO.File.Exists(oldRfce)) System.IO.File.Delete(oldRfce);
                            }
                        }
                    }

                    // Copy signed ECF to Paso4 if folder exists
                    if (!string.IsNullOrEmpty(encf))
                    {
                        string ncfFolder = Path.Combine(paso4Dir, encf);
                        if (Directory.Exists(ncfFolder))
                        {
                            System.IO.File.Copy(file, Path.Combine(ncfFolder, Path.GetFileName(file)), true);
                        }
                    }
                }

                return Ok(new { 
                    message = "Process completed.", 
                    signedEcf, 
                    generatedRfce,
                    simulatedDir,
                    rfceSimulatedDir
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message, stackTrace = ex.StackTrace });
            }
        }

        [HttpPost("load-to-database")]
        public async Task<IActionResult> LoadToDatabase()
        {
            try
            {
                string simulatedDir = @"e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt\FacturacionDGII\FacturacionDGII.Api\StoredXMLsSimulated";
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
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("increase-excel-encf")]
        public async Task<IActionResult> IncreaseExcelEncf([FromQuery] int increase = 10)
        {
            try
            {
                string scriptPath = @"e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt\scripts\update_simulacion_excel.py";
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
                        detail = string.IsNullOrWhiteSpace(error) ? output : error
                    });
                }

                return Ok(new { message = output.Trim() });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("clear-simulations")]
        public async Task<IActionResult> ClearSimulations()
        {
            try
            {
                string simulatedDir = @"e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt\FacturacionDGII\FacturacionDGII.Api\StoredXMLsSimulated";
                string rfceSimulatedDir = @"e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt\FacturacionDGII\FacturacionDGII.Api\StoredRFCEsSimulated";
                string paso4Dir = @"e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt\FacturacionDGII\FacturacionDGII.Api\Simulacion_Paso4";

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
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        [HttpPost("open-excel")]
        public async Task<IActionResult> OpenExcel()
        {
            try
            {
                string path = @"e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt\Documentos\Simulacion\130252181-20032026171029-Simulacion-BackUp.xlsx";
                if (!System.IO.File.Exists(path)) return BadRequest(new { error = "Archivo no encontrado en: " + path });

                var bytes = await System.IO.File.ReadAllBytesAsync(path);
                return File(
                    bytes,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    Path.GetFileName(path));
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
