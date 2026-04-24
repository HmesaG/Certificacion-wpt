using System;

namespace FacturacionDGII.Core.Models
{
    public class SendLogEntry
    {
        public int Sequence { get; set; }
        public DateTime TimestampUtc { get; set; }
        public string EventType { get; set; } = string.Empty;
        public int? DocumentId { get; set; }
        public string? NCF { get; set; }
        public string? TipoEcf { get; set; }
        public string? Channel { get; set; }
        public string? Status { get; set; }
        public bool? Approved { get; set; }
        public string? TrackId { get; set; }
        public string? Message { get; set; }

        // Multi-empresa support
        public int? EmpresaId { get; set; }
    }
}
