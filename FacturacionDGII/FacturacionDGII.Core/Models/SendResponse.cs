namespace FacturacionDGII.Core.Models
{
    public class SendResponse
    {
        public bool IsSuccess { get; set; }
        public string? TrackId { get; set; }
        public string? SignedXml { get; set; }
        public string? ErrorMessage { get; set; }
        public string? RawResponse { get; set; }
    }
}
