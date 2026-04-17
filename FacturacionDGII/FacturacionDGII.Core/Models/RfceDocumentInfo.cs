using System;

namespace FacturacionDGII.Core.Models
{
    public class RfceDocumentInfo
    {
        public int Sequence { get; set; }
        public string ENcf { get; set; } = string.Empty;
        public string TipoEcf { get; set; } = "32";
        public string RncEmisor { get; set; } = string.Empty;
        public string? RazonSocialEmisor { get; set; }
        public string? FechaEmision { get; set; }
        public decimal? MontoTotal { get; set; }
        public string Status { get; set; } = "Generado";
        public string? Message { get; set; }
        public string? TrackId { get; set; }
        public string? CodigoRespuestaDGII { get; set; }
        public string? CodigoSeguridadeCF { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        
        // ── Multi-empresa ─────────────────────────────────────────────────────
        public int? EmpresaId { get; set; }
        public Empresa? Empresa { get; set; }
    }
}
