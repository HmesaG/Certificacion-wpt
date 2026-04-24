namespace FacturacionDGII.Core.Models
{
    public class DgiiOptions
    {
        public string CertificatePath { get; set; } = string.Empty;
        public string CertificatePassword { get; set; } = string.Empty;
        public string CertificatePasswordEnvVar { get; set; } = string.Empty;
        public string Environment { get; set; } = "Certification";
        public string StoragePath { get; set; } = "StoredXMLs";
        public string RfceStoragePath { get; set; } = "StoredRFCEs";
        public string AcecfStoragePath { get; set; } = "StoredACECFs";
        public string AcecfSignedStoragePath { get; set; } = "StoredACECFsSigned";
        public int PollingIntervalMinutes { get; set; } = 1;
        public List<string> B2cNcfList { get; set; } = new();
        public DgiiEndpoints Endpoints { get; set; } = new();
    }

    public class DgiiEndpoints
    {
        public string Semilla { get; set; } = string.Empty;
        public string ValidarSemilla { get; set; } = string.Empty;
        public string Recepcion { get; set; } = string.Empty;
        public string RecepcionResumenConsumo { get; set; } = string.Empty;
        public string AprobacionComercial { get; set; } = string.Empty;
        public string ConsultaResultado { get; set; } = string.Empty;
    }
}
