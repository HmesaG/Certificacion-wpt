using System.Collections.Generic;

namespace FacturacionDGII.Api.Options
{
    public class SimulationOptions
    {
        public bool Enabled { get; set; } = false;
        public string BasePath { get; set; } = string.Empty;
        public string StoredXmlsSimulatedPath { get; set; } = "FacturacionDGII.Api/StoredXMLsSimulated";
        public string StoredRfcesSimulatedPath { get; set; } = "FacturacionDGII.Api/StoredRFCEsSimulated";
        public string Paso4Path { get; set; } = "FacturacionDGII.Api/Simulacion_Paso4";
        public string ScriptsPath { get; set; } = "scripts";
        public string GeneratedXmlsPath { get; set; } = "GeneratedXMLs";
        public string ExcelSimulationPath { get; set; } = "Documentos/Simulacion/130252181-20032026171029-Simulacion-BackUp.xlsx";
        public string UpdateExcelScript { get; set; } = "update_simulacion_excel.py";
        public string GenerateModularScript { get; set; } = "generate_modular.py";
    }
}
