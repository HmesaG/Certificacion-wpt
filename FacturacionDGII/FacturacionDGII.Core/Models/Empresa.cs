using System;

namespace FacturacionDGII.Core.Models
{
    /// <summary>
    /// Representa una empresa emisora de comprobantes fiscales electrónicos.
    /// Permite soporte multi-empresa con certificado y configuración propios.
    /// </summary>
    public class Empresa
    {
        public int Id { get; set; }

        /// <summary>RNC de la empresa (11 dígitos).</summary>
        public string Rnc { get; set; } = string.Empty;

        /// <summary>Razón social / nombre comercial.</summary>
        public string RazonSocial { get; set; } = string.Empty;

        /// <summary>Ruta al certificado digital .p12 de esta empresa.</summary>
        public string? CertificatePath { get; set; }

        /// <summary>Contraseña del certificado (almacenar encriptada en producción).</summary>
        public string? CertificatePassword { get; set; }

        /// <summary>Ambiente DGII: Test | Certification | Production.</summary>
        public string Ambiente { get; set; } = "Certification";

        /// <summary>Indica si la empresa está activa en el sistema.</summary>
        public bool Activa { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaModificacion { get; set; }
    }
}
