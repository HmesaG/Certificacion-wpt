using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Net.Http;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using FacturacionDGII.Core.Interfaces;
using FacturacionDGII.Core.Models;
using FacturacionDGII.Infrastructure.Data;
using FacturacionDGII.Api.Helpers;
using System.Text.Json;

namespace FacturacionDGII.Api.Controllers
{
    /// <summary>
    /// Gestión de empresas (multi-tenant): alta, baja, modificación y carga de certificados.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class EmpresasController : ControllerBase
    {
            private readonly ApplicationDbContext _db;
            private readonly ILogger<EmpresasController> _logger;
            private readonly string _companyDataRoot;
            private readonly IHostEnvironment _hostEnvironment;
            private readonly IHttpClientFactory _httpClientFactory;
            private readonly IConfiguration _configuration;
            private readonly ICertificatePasswordProtector _certificatePasswordProtector;

        public EmpresasController(
            ApplicationDbContext db,
            ILogger<EmpresasController> logger,
            IHostEnvironment hostEnvironment,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            ICertificatePasswordProtector certificatePasswordProtector)
        {
            _db = db;
            _logger = logger;
            _companyDataRoot = Path.Combine(hostEnvironment.ContentRootPath, "CompanyData", "Empresas");
            _hostEnvironment = hostEnvironment;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _certificatePasswordProtector = certificatePasswordProtector;
            Directory.CreateDirectory(_companyDataRoot);
        }

        // GET /api/empresas
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var empresas = await _db.Empresas
                .OrderBy(e => e.RazonSocial)
                .ToListAsync();

            var result = empresas.Select(e => {
                var fullCertPath = string.IsNullOrEmpty(e.CertificatePath) ? null : Path.GetFullPath(e.CertificatePath, _hostEnvironment.ContentRootPath);
                return new
                {
                    e.Id,
                    e.Rnc,
                    e.RazonSocial,
                    e.Ambiente,
                    e.Activa,
                    TieneCertificado = !string.IsNullOrEmpty(fullCertPath) && System.IO.File.Exists(fullCertPath)
                };
            }).ToList();

            return Ok(result);
        }

        // GET /api/empresas/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var empresa = await _db.Empresas.FindAsync(id);
            if (empresa == null) return NotFound(new { error = $"Empresa {id} no encontrada." });

            var fullCertPath = string.IsNullOrEmpty(empresa.CertificatePath) ? null : Path.GetFullPath(empresa.CertificatePath, _hostEnvironment.ContentRootPath);
            return Ok(new
            {
                empresa.Id,
                empresa.Rnc,
                empresa.RazonSocial,
                empresa.Ambiente,
                empresa.Activa,
                TieneCertificado = !string.IsNullOrEmpty(fullCertPath) && System.IO.File.Exists(fullCertPath)
            });
        }

        // POST /api/empresas
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EmpresaCreateRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Rnc) || string.IsNullOrWhiteSpace(req.RazonSocial))
                return BadRequest(new { error = "RNC y RazonSocial son requeridos." });

            var existe = await _db.Empresas.AnyAsync(e => e.Rnc == req.Rnc);
            if (existe)
                return Conflict(new { error = $"Ya existe una empresa con RNC {req.Rnc}." });

            var empresa = new Empresa
            {
                Rnc = req.Rnc.Trim(),
                RazonSocial = req.RazonSocial.Trim(),
                Ambiente = req.Ambiente ?? "CERT",
                Activa = true
            };

            _db.Empresas.Add(empresa);
            await _db.SaveChangesAsync();
            await SaveCompanyMetadataAsync(empresa);

            _logger.LogInformation("Empresa creada: RNC={Rnc} ID={Id}", empresa.Rnc, empresa.Id);
            return CreatedAtAction(nameof(GetById), new { id = empresa.Id }, new { empresa.Id, empresa.Rnc, empresa.RazonSocial });
        }

        // PUT /api/empresas/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] EmpresaUpdateRequest req)
        {
            var empresa = await _db.Empresas.FindAsync(id);
            if (empresa == null) return NotFound(new { error = $"Empresa {id} no encontrada." });

            if (!string.IsNullOrWhiteSpace(req.RazonSocial)) empresa.RazonSocial = req.RazonSocial.Trim();
            if (!string.IsNullOrWhiteSpace(req.Ambiente)) empresa.Ambiente = req.Ambiente.Trim();
            if (req.Activa.HasValue) empresa.Activa = req.Activa.Value;
            if (!string.IsNullOrWhiteSpace(req.CertificatePassword))
            {
                empresa.CertificatePassword = _certificatePasswordProtector.Protect(req.CertificatePassword);
            }

            await _db.SaveChangesAsync();
            await SaveCompanyMetadataAsync(empresa);
            _logger.LogInformation("Empresa actualizada: ID={Id} RNC={Rnc}", empresa.Id, empresa.Rnc);
            return Ok(new { empresa.Id, empresa.Rnc, empresa.RazonSocial, empresa.Ambiente, empresa.Activa });
        }

        // DELETE /api/empresas/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var empresa = await _db.Empresas.FindAsync(id);
            if (empresa == null) return NotFound(new { error = $"Empresa {id} no encontrada." });

            // Soft delete: solo desactivar
            empresa.Activa = false;
            await _db.SaveChangesAsync();
            await SaveCompanyMetadataAsync(empresa);
            _logger.LogInformation("Empresa desactivada: ID={Id} RNC={Rnc}", empresa.Id, empresa.Rnc);
            return Ok(new { mensaje = $"Empresa {empresa.RazonSocial} desactivada." });
        }

        // POST /api/empresas/{id}/certificado  (multipart upload)
        [HttpPost("{id:int}/certificado")]
        public async Task<IActionResult> UploadCertificado(int id, IFormFile archivo, [FromForm] string password)
        {
            var empresa = await _db.Empresas.FindAsync(id);
            if (empresa == null) return NotFound(new { error = $"Empresa {id} no encontrada." });

            if (archivo == null || archivo.Length == 0)
                return BadRequest(new { error = "Se debe subir un archivo .p12 o .pfx." });

            var ext = Path.GetExtension(archivo.FileName).ToLowerInvariant();
            if (ext != ".p12" && ext != ".pfx")
                return BadRequest(new { error = "Solo se aceptan certificados .p12 o .pfx." });

            // Validar que el certificado se puede abrir con la contraseña dada
            try
            {
                await using var tempStream = archivo.OpenReadStream();
                var certBytes = new byte[archivo.Length];
                await tempStream.ReadAsync(certBytes, 0, certBytes.Length);

                using var cert = new System.Security.Cryptography.X509Certificates.X509Certificate2(
                    certBytes, password, System.Security.Cryptography.X509Certificates.X509KeyStorageFlags.MachineKeySet);

                var certDirectory = Path.Combine(GetCompanyDirectory(empresa), "certificados");
                Directory.CreateDirectory(certDirectory);

                // Guardar el .p12 en disco dentro de la carpeta propia de la empresa
                var certFileName = $"certificado{ext}";
                var certPath = Path.Combine(certDirectory, certFileName);
                await System.IO.File.WriteAllBytesAsync(certPath, certBytes);

                // Guardar la ruta RELATIVA en la BD para mayor portabilidad (HAL-002)
                empresa.CertificatePath = Path.GetRelativePath(_hostEnvironment.ContentRootPath, certPath);
                empresa.CertificatePassword = _certificatePasswordProtector.Protect(password);
                await _db.SaveChangesAsync();
                await SaveCompanyMetadataAsync(empresa);

                _logger.LogInformation("Certificado instalado para Empresa ID={Id} RNC={Rnc}", empresa.Id, empresa.Rnc);
                return Ok(new
                {
                    mensaje = "Certificado instalado correctamente.",
                    sujeto = cert.Subject
                });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Certificado inválido para Empresa ID={Id}", id);
                return ApiErrorResponses.BadRequest(this, "No se pudo validar el certificado cargado.");
            }
        }

        // GET /api/empresas/lookup-rnc?rnc=xxx
        [HttpGet("lookup-rnc")]
        public async Task<IActionResult> LookupRnc([FromQuery] string rnc)
        {
            if (string.IsNullOrWhiteSpace(rnc))
                return BadRequest(new { error = "Debe indicar un RNC." });
            return await LookupRncInternal(rnc.Trim());
        }

        // POST /api/empresas/lookup-rnc
        [HttpPost("lookup-rnc")]
        public async Task<IActionResult> LookupRncPost([FromBody] EmpresaLookupRequest req)
        {
            if (string.IsNullOrWhiteSpace(req?.Rnc))
                return BadRequest(new { error = "Debe indicar un RNC." });
            return await LookupRncInternal(req.Rnc.Trim());
        }

        private async Task<IActionResult> LookupRncInternal(string rnc)
        {
            var endpoint = _configuration["WptLookup:RncEndpoint"];
            if (string.IsNullOrWhiteSpace(endpoint))
                return StatusCode(500, new { error = "No se ha configurado el endpoint de consulta WPT." });

            var client = _httpClientFactory.CreateClient("DgiiClient");
            var payload = JsonSerializer.Serialize(new { RNC = rnc });
            using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
            request.Headers.Accept.ParseAdd("application/json");
            request.Content = new StringContent(payload, Encoding.UTF8, "application/json");

            try
            {
                using var response = await client.SendAsync(request);
                var rawBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Lookup RNC WPT falló. Status={Status} Body={Body}", response.StatusCode, rawBody);
                    return ApiErrorResponses.StatusCode(this, (int)response.StatusCode, "No se pudo consultar el RNC en WPT.");
                }

                var parsed = ParseLookupResponse(rawBody);
                return Ok(new
                {
                    rnc = rnc,
                    razonSocial = parsed.RazonSocial,
                    nombreComercial = parsed.NombreComercial,
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error consultando RNC {Rnc} en WPT.", rnc);
                return ApiErrorResponses.StatusCode(this, 502, "Error consultando el servicio WPT.");
            }
        }

        private string GetCompanyDirectory(Empresa empresa)
        {
            // Carpeta nombrada solo con el RNC para fácil identificación
            var folderName = empresa.Rnc;
            return Path.Combine(_companyDataRoot, folderName);
        }

        private string GetRelativeCompanyFolder(Empresa empresa)
        {
            var fullPath = GetCompanyDirectory(empresa);
            return Path.GetRelativePath(_hostEnvironment.ContentRootPath, fullPath);
        }

        private string? GetRelativeCertificatePath(Empresa empresa)
        {
            if (string.IsNullOrWhiteSpace(empresa.CertificatePath))
                return null;

            return Path.GetRelativePath(_hostEnvironment.ContentRootPath, empresa.CertificatePath);
        }

        private async Task SaveCompanyMetadataAsync(Empresa empresa)
        {
            var companyDirectory = GetCompanyDirectory(empresa);
            Directory.CreateDirectory(companyDirectory);

            var metadataPath = Path.Combine(companyDirectory, "empresa.json");
            var metadata = new
            {
                empresa.Id,
                empresa.Rnc,
                empresa.RazonSocial,
                empresa.Ambiente,
                empresa.Activa,
                CertificateStored = !string.IsNullOrWhiteSpace(empresa.CertificatePath) && System.IO.File.Exists(empresa.CertificatePath),
                CertificatePath = GetRelativeCertificatePath(empresa),
                UpdatedAtUtc = DateTime.UtcNow
            };

            var json = JsonSerializer.Serialize(metadata, new JsonSerializerOptions { WriteIndented = true });
            await System.IO.File.WriteAllTextAsync(metadataPath, json);
        }

        private static (string? RazonSocial, string? NombreComercial, object? Raw) ParseLookupResponse(string rawBody)
        {
            using var doc = JsonDocument.Parse(rawBody);
            var root = doc.RootElement;
            var target = root;

            if (root.ValueKind == JsonValueKind.Array && root.GetArrayLength() > 0)
                target = root[0];

            if (root.ValueKind == JsonValueKind.Object)
            {
                foreach (var candidate in new[] { "data", "Data", "resultado", "Resultado", "contribuyente", "Contribuyente" })
                {
                    if (root.TryGetProperty(candidate, out var nested) && nested.ValueKind == JsonValueKind.Object)
                    {
                        target = nested;
                        break;
                    }
                    if (root.TryGetProperty(candidate, out nested) && nested.ValueKind == JsonValueKind.Array && nested.GetArrayLength() > 0)
                    {
                        target = nested[0];
                        break;
                    }
                }
            }

            string? razonSocial = ReadString(target, "RazonSocial", "razonSocial", "NombreORazonSocial", "nombreORazonSocial", "Nombre", "nombre", "Descripcion", "descripcion");
            string? nombreComercial = ReadString(target, "NombreComercial", "nombreComercial", "Comercial", "comercial");

            // Deserialize raw before doc is disposed
            var rawObject = JsonSerializer.Deserialize<object>(rawBody);

            return (razonSocial, nombreComercial, rawObject);
        }

        private static string? ReadString(JsonElement element, params string[] names)
        {
            if (element.ValueKind != JsonValueKind.Object) return null;
            foreach (var name in names)
            {
                if (element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String)
                    return value.GetString();
            }
            return null;
        }
    }

    // ─────────────────────────────────────────────────────────
    // DTOs de request
    // ─────────────────────────────────────────────────────────
    public record EmpresaCreateRequest(string Rnc, string RazonSocial, string? Ambiente);
    public record EmpresaUpdateRequest(string? RazonSocial, string? Ambiente, bool? Activa, string? CertificatePassword);
    public record EmpresaLookupRequest(string Rnc);
}
