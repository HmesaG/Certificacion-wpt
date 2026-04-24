using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using FacturacionDGII.Core.Interfaces;
using FacturacionDGII.Infrastructure.Data;
using FacturacionDGII.Infrastructure.Utils;
using FacturacionDGII.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace FacturacionDGII.Api.BackgroundServices
{
    public class EcfPollingBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<EcfPollingBackgroundService> _logger;
        private readonly DgiiOptions _options;
        private readonly ISendLogService _sendLogService;

        public EcfPollingBackgroundService(
            IServiceProvider serviceProvider, 
            ILogger<EcfPollingBackgroundService> logger,
            Microsoft.Extensions.Options.IOptions<DgiiOptions> options,
            ISendLogService sendLogService)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _options = options.Value;
            _sendLogService = sendLogService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("ECF Polling Background Service is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await DoWork(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred executing ECF Polling work.");
                }

                // Wait before next poll — interval configurable via DgiiConfig:PollingIntervalMinutes
                await Task.Delay(TimeSpan.FromMinutes(_options.PollingIntervalMinutes), stoppingToken);
            }

            _logger.LogInformation("ECF Polling Background Service is stopping.");
        }

        private async Task DoWork(CancellationToken stoppingToken)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var ecfService = scope.ServiceProvider.GetRequiredService<IECFService>();

                // 1. Agrupar documentos pendientes por EmpresaId
                var pendingDocs = context.EcfDocuments
                    .Where(d => (d.Status == "Enviado" || d.Status == "ResumenEnviado") && d.TrackId != null)
                    .Include(d => d.Empresa)
                    .ToList();

                if (!pendingDocs.Any()) return;

                _logger.LogInformation("Polling status for {Count} documents across multiple emitters.", pendingDocs.Count);

                // 2. Procesar por grupos de empresa para optimizar obtención de tokens
                var groups = pendingDocs.GroupBy(d => d.EmpresaId);

                foreach (var group in groups)
                {
                    if (stoppingToken.IsCancellationRequested) break;

                    int? empresaId = group.Key;
                    var empresa = group.First().Empresa;

                    _logger.LogInformation("Processing polling group for Empresa: {Name} (ID: {EmpId})", 
                        empresa?.RazonSocial ?? "Default", empresaId ?? 0);

                    // 3. Obtener token específico para esta empresa
                    // NOTA: ecfService.GetToken debe ser sobrecargado o modificado para aceptar EmpresaId
                    string token = await ecfService.GetToken(empresaId);
                    
                    if (string.IsNullOrEmpty(token))
                    {
                        _logger.LogWarning("Could not get token for Empresa ID: {EmpId}. Skipping group.", empresaId);
                        continue;
                    }

                    foreach (var doc in group)
                    {
                        if (stoppingToken.IsCancellationRequested) break;

                        _logger.LogInformation("Checking status for TrackID: {TrackId} (NCF: {NCF})", doc.TrackId, doc.NCF);
                        
                        try 
                        {
                            string response = await ecfService.CheckStatus(token, doc.TrackId!, empresaId);

                            if (!string.IsNullOrEmpty(response))
                            {
                                await ProcessStatusResponse(doc, response, context);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error polling TrackID {TrackId}", doc.TrackId);
                        }
                    }

                    await context.SaveChangesAsync(stoppingToken);
                }
            }
        }

        private async Task ProcessStatusResponse(EcfDocument doc, string response, ApplicationDbContext context)
        {
            try
            {
                var statusResult = Newtonsoft.Json.JsonConvert.DeserializeObject<FacturacionDGII.Core.Models.DgiiStatusResponse>(response);
                if (statusResult != null && !string.IsNullOrEmpty(statusResult.Estado))
                {
                    doc.CanalEnvio ??= "ECF";
                    doc.CodigoRespuestaDGII = statusResult.Codigo;
                    doc.EstadoRespuestaDGII = statusResult.Estado;
                    doc.RespuestaDGIIRaw = response;
                    doc.Status = statusResult.Estado;
                    
                    if (statusResult.Mensajes != null && statusResult.Mensajes.Any())
                    {
                        doc.MensajeDGII = string.Join("; ", statusResult.Mensajes.Select(m => m.Valor));
                    }

                    await _sendLogService.AppendAsync(new SendLogEntry
                    {
                        DocumentId = doc.Id,
                        NCF = doc.NCF,
                        TipoEcf = doc.TipoEcf,
                        Channel = "polling",
                        Status = doc.Status,
                        Approved = IsApprovedStatus(doc.Status),
                        TrackId = doc.TrackId,
                        Message = doc.MensajeDGII ?? $"Estado actualizado a {doc.Status}.",
                        EmpresaId = doc.EmpresaId
                    });
                }
            }
            catch (Exception jsonEx)
            {
                _logger.LogError(jsonEx, "Error parsing status response for TrackID {TrackId}", doc.TrackId);
                doc.RespuestaDGIIRaw = response;
                
                if (response.Contains("Aceptado")) doc.Status = "Aceptado";
                else if (response.Contains("Rechazado")) doc.Status = "Rechazado";

                await _sendLogService.AppendAsync(new SendLogEntry
                {
                    DocumentId = doc.Id,
                    NCF = doc.NCF,
                    TipoEcf = doc.TipoEcf,
                    Channel = "polling",
                    Status = doc.Status,
                    Approved = IsApprovedStatus(doc.Status),
                    TrackId = doc.TrackId,
                    Message = "Error parsing JSON, fallback to keyword search.",
                    EmpresaId = doc.EmpresaId
                });
            }
        }

        private static bool? IsApprovedStatus(string? status)
        {
            if (string.Equals(status, "Aceptado", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (string.Equals(status, "Rechazado", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return null;
        }

    }
}
