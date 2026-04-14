using System.Collections.Generic;

namespace FacturacionDGII.Core.Models
{
    /// <summary>
    /// Resultado de validación XSD
    /// </summary>
    public class XsdValidationResult
    {
        public bool IsValid { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string> Errors { get; set; } = new List<string>();
    }
}
