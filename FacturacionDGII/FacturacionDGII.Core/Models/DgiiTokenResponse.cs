using Newtonsoft.Json;

namespace FacturacionDGII.Core.Models
{
    public class DgiiTokenResponse
    {
        [JsonProperty("token")]
        public string? Token { get; set; }

        [JsonProperty("expira")]
        public string? Expira { get; set; }
    }
}
