using System.Collections.Generic;
using Newtonsoft.Json;

namespace FacturacionDGII.Core.Models
{
    public class DgiiStatusResponse
    {
        [JsonProperty("trackId")]
        public string? TrackId { get; set; }

        [JsonProperty("codigo")]
        public string? Codigo { get; set; }

        [JsonProperty("estado")]
        public string? Estado { get; set; }

        [JsonProperty("rncEmisor")]
        public string? RNCEmisor { get; set; }

        [JsonProperty("encf")]
        public string? Encf { get; set; }

        [JsonProperty("fechaRecepcion")]
        public string? FechaRecepcion { get; set; }

        [JsonProperty("mensajes")]
        public List<DgiiMessage> Mensajes { get; set; } = new();
    }

    public class DgiiMessage
    {
        [JsonProperty("valor")]
        public string? Valor { get; set; }

        [JsonProperty("codigo")]
        public string? Codigo { get; set; }
    }
}
