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

                // Wait for 1 minute before next poll
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }

            _logger.LogInformation("ECF Polling Background Service is stopping.");
        }

        private async Task DoWork(CancellationToken stoppingToken)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var ecfService = scope.ServiceProvider.GetRequiredService<IECFService>();

                var pendingDocs = context.EcfDocuments
                    .Where(d => (d.Status == "Enviado" || d.Status == "ResumenEnviado") && d.TrackId != null)
                    .ToList();

                if (!pendingDocs.Any()) return;

                _logger.LogInformation($"Polling status for {pendingDocs.Count} documents.");

                // Get valid token for the batch
                string token = await ecfService.GetToken();
                if (string.IsNullOrEmpty(token))
                {
                    _logger.LogWarning("Could not get token for polling.");
                    return;
                }

                foreach (var doc in pendingDocs)
                {
                    if (stoppingToken.IsCancellationRequested) break;

                    if (string.IsNullOrWhiteSpace(doc.TrackId))
                    {
                        continue;
                    }

                    _logger.LogInformation($"Checking status for TrackID: {doc.TrackId}");
                    string response = await ecfService.CheckStatus(token, doc.TrackId);

                    if (!string.IsNullOrEmpty(response))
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
                                    Message = doc.MensajeDGII ?? $"Estado actualizado a {doc.Status}."
                                });
                                _logger.LogInformation($"Updated status for {doc.NCF}: {doc.Status}");
                            }
                        }
                        catch (Exception jsonEx)
                        {
                            _logger.LogError(jsonEx, $"Error parsing status response for TrackID {doc.TrackId}");
                            doc.RespuestaDGIIRaw = response;
                            // Fallback to simple keyword check if JSON parsing fails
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
                                Message = response
                            });
                        }
                    }
                }

                await context.SaveChangesAsync(stoppingToken);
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

        private static bool IsB2CSummaryMessage(string? message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return false;
            }

            return message.Contains("resumen b2c", StringComparison.OrdinalIgnoreCase)
                || message.Contains("enviar por resumen b2c", StringComparison.OrdinalIgnoreCase)
                || message.Contains("no es válida por este canal", StringComparison.OrdinalIgnoreCase);
        }
    }
}
