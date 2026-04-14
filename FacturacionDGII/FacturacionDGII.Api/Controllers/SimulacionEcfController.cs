using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FacturacionDGII.Core.Interfaces;
using FacturacionDGII.Core.Models;
using FacturacionDGII.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FacturacionDGII.Api.Controllers
{
    [ApiController]
    [Route("api/simulacion-ecf")]
    public class SimulacionEcfController : ControllerBase
    {
        private static readonly SimulationTarget[] Targets =
        {
            new("ecf-31", "Comprobantes tipo 31.", 4, "ECF", doc => IsTipo(doc, "31")),
            new("ecf-33", "Comprobantes tipo 33.", 1, "ECF", doc => IsTipo(doc, "33")),
            new("ecf-41", "Comprobantes tipo 41.", 2, "ECF", doc => IsTipo(doc, "41")),
            new("ecf-44", "Comprobantes tipo 44.", 2, "ECF", doc => IsTipo(doc, "44")),
            new("ecf-46", "Comprobantes tipo 46.", 2, "ECF", doc => IsTipo(doc, "46")),
            new("ecf-32-high", "Comprobantes tipo 32 >= 250 mil.", 2, "ECF", doc => IsTipo(doc, "32") && (doc.MontoTotal ?? 0m) >= 250000m),
            new("ecf-34", "Comprobantes tipo 34.", 2, "ECF", doc => IsTipo(doc, "34")),
            new("ecf-43", "Comprobantes tipo 43.", 2, "ECF", doc => IsTipo(doc, "43")),
            new("ecf-45", "Comprobantes tipo 45.", 2, "ECF", doc => IsTipo(doc, "45")),
            new("ecf-47", "Comprobantes tipo 47.", 2, "ECF", doc => IsTipo(doc, "47")),
            new("rfce-32", "Comprobantes tipo 32 RFCE.", 4, "RFCE", _ => false)
        };

        private readonly ApplicationDbContext _context;
        private readonly IRfceDocumentService _rfceDocumentService;
        private readonly ISendLogService _sendLogService;

        public SimulacionEcfController(
            ApplicationDbContext context,
            IRfceDocumentService rfceDocumentService,
            ISendLogService sendLogService)
        {
            _context = context;
            _rfceDocumentService = rfceDocumentService;
            _sendLogService = sendLogService;
        }

        [HttpGet("overview")]
        public async Task<IActionResult> GetOverview()
        {
            var ecfDocs = await _context.EcfDocuments
                .AsNoTracking()
                .OrderBy(d => d.NCF)
                .ToListAsync();

            var rfceDocs = await _rfceDocumentService.ListAsync();
            var logs = await _sendLogService.GetEntriesAsync();

            var latestRfceByNcf = logs
                .Where(entry => !string.IsNullOrWhiteSpace(entry.NCF) && IsRfceLogChannel(entry.Channel))
                .GroupBy(entry => Normalize(entry.NCF))
                .ToDictionary(
                    group => group.Key,
                    group => group.OrderByDescending(entry => entry.Sequence).First());

            var items = new List<object>();
            var totalCompleted = 0;
            var totalTarget = Targets.Sum(target => target.Target);

            foreach (var target in Targets)
            {
                SimulationCounts counts = target.Channel == "RFCE"
                    ? BuildRfceCounts(rfceDocs, latestRfceByNcf)
                    : BuildEcfCounts(ecfDocs.Where(target.Predicate));

                totalCompleted += Math.Min(counts.Approved, target.Target);

                items.Add(new
                {
                    id = target.Id,
                    title = target.Title,
                    channel = target.Channel,
                    current = counts.Approved,
                    target = target.Target,
                    generated = counts.Generated,
                    approved = counts.Approved,
                    rejected = counts.Rejected,
                    pending = counts.Pending,
                    progress = target.Target == 0 ? 0m : Math.Round((decimal)counts.Approved / target.Target * 100m, 2)
                });
            }

            return Ok(new
            {
                generatedAtUtc = DateTime.UtcNow,
                summary = new
                {
                    completed = totalCompleted,
                    target = totalTarget,
                    percentage = totalTarget == 0 ? 0m : Math.Round((decimal)totalCompleted / totalTarget * 100m, 2)
                },
                items
            });
        }

        private static SimulationCounts BuildEcfCounts(IEnumerable<EcfDocument> docs)
        {
            var materialized = docs.ToList();
            var approved = materialized.Count(IsApproved);
            var rejected = materialized.Count(IsRejected);
            return new SimulationCounts(
                materialized.Count,
                approved,
                rejected,
                Math.Max(materialized.Count - approved - rejected, 0));
        }

        private static SimulationCounts BuildRfceCounts(
            IReadOnlyList<RfceDocumentInfo> docs,
            IReadOnlyDictionary<string, SendLogEntry> latestRfceByNcf)
        {
            var approved = 0;
            var rejected = 0;

            foreach (var doc in docs)
            {
                if (!latestRfceByNcf.TryGetValue(Normalize(doc.ENcf), out var latest))
                {
                    continue;
                }

                if (IsApproved(latest.Status))
                {
                    approved++;
                    continue;
                }

                if (IsRejected(latest.Status))
                {
                    rejected++;
                }
            }

            return new SimulationCounts(
                docs.Count,
                approved,
                rejected,
                Math.Max(docs.Count - approved - rejected, 0));
        }

        private static bool IsTipo(EcfDocument doc, string tipo)
        {
            return string.Equals((doc.TipoEcf ?? string.Empty).Trim(), tipo, StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsApproved(EcfDocument doc)
        {
            return IsApproved(doc.Status) || IsApproved(doc.EstadoRespuestaDGII) || string.Equals(doc.CodigoRespuestaDGII, "0", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsRejected(EcfDocument doc)
        {
            return IsRejected(doc.Status) || IsRejected(doc.EstadoRespuestaDGII) || string.Equals(doc.CodigoRespuestaDGII, "2", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsApproved(string? status)
        {
            return string.Equals(status, "Aceptado", StringComparison.OrdinalIgnoreCase)
                || string.Equals(status, "Aprobado", StringComparison.OrdinalIgnoreCase)
                || string.Equals(status, "OK", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsRejected(string? status)
        {
            return string.Equals(status, "Rechazado", StringComparison.OrdinalIgnoreCase)
                || string.Equals(status, "Error", StringComparison.OrdinalIgnoreCase)
                || string.Equals(status, "ErrorValidacion", StringComparison.OrdinalIgnoreCase)
                || string.Equals(status, "ErrorFirma", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsRfceLogChannel(string? channel)
        {
            return !string.IsNullOrWhiteSpace(channel)
                && channel.IndexOf("rfce", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string Normalize(string? value)
        {
            return (value ?? string.Empty).Trim().ToUpperInvariant();
        }

        private sealed record SimulationTarget(
            string Id,
            string Title,
            int Target,
            string Channel,
            Func<EcfDocument, bool> Predicate);

        private sealed record SimulationCounts(
            int Generated,
            int Approved,
            int Rejected,
            int Pending);
    }
}
