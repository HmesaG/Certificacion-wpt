using System;

namespace FacturacionDGII.Core.Models
{
    public class AcecfDocumentInfo
    {
        public int Sequence { get; set; }
        public string Version { get; set; } = "1.0";
        public string RncEmisor { get; set; } = string.Empty;
        public string ENcf { get; set; } = string.Empty;
        public string FechaEmision { get; set; } = string.Empty;
        public string MontoTotal { get; set; } = string.Empty;
        public string RncComprador { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string? DetalleMotivoRechazo { get; set; }
        public string FechaHoraAprobacionComercial { get; set; } = string.Empty;
        public string Status { get; set; } = "Generado";
        public string? Message { get; set; }
        public string? CodigoRespuestaDGII { get; set; }
        public string? EstadoRespuestaDGII { get; set; }
        public string? TrackId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string? SignedFileName { get; set; }
        public string? SignedFilePath { get; set; }
        public string? RawResponse { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // ── Multi-empresa ─────────────────────────────────────────────────────
        public int? EmpresaId { get; set; }
        public Empresa? Empresa { get; set; }
    }
}
