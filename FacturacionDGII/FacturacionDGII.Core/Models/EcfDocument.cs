using System;

namespace FacturacionDGII.Core.Models
{
    public class EcfDocument
    {
        public int Id { get; set; }
        public string NCF { get; set; }
        public string? FileName { get; set; }
        public string? FilePath { get; set; }
        public string? TrackId { get; set; }
        public string? Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Additional fields if needed
        public string? TipoEcf { get; set; }
        public string? RncEmisor { get; set; }
        public decimal? MontoTotal { get; set; }
        public decimal? MontoImpuestoAdicional { get; set; }
        public decimal? MontoPeriodo { get; set; }
        public decimal? ValorPagar { get; set; }
        public string? CanalEnvio { get; set; }
        public string? CodigoRespuestaDGII { get; set; }
        public string? EstadoRespuestaDGII { get; set; }
        public string? CodigoSeguridadeCF { get; set; }
        public string? MensajeDGII { get; set; }
        public string? RespuestaDGIIRaw { get; set; }
    }
}
