namespace FacturacionDGII.Api.Options
{
    public sealed class SecurityOptions
    {
        public const string SectionName = "Security";

        public string ApiKey { get; set; } = string.Empty;
        public string AdminApiKey { get; set; } = string.Empty;
        public string CertificatePasswordProtectionKey { get; set; } = string.Empty;
    }
}
