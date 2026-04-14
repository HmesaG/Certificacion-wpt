using System;

namespace FacturacionDGII.Core.Models.ECF
{
    /// <summary>
    /// Factory para crear tipos de Comprobantes Fiscales Electrónicos (eCF)
    /// Basado en la normativa DGII
    /// </summary>
    public static class EcfFactory
    {
        /// <summary>
        /// Crea un nuevo eCF según el tipo especificado
        /// </summary>
        /// <param name="tipo">Tipo de eCF (31, 32, 33, 34, 36, 41, 43, 44, 45, 46, 47, 48)</param>
        /// <returns>Instancia del eCF correspondiente</returns>
        /// <exception cref="ArgumentException">Si el tipo no es válido</exception>
        public static EcfBase Create(string tipo)
        {
            return tipo switch
            {
                "31" => new Ecf31(),
                "32" => new Ecf32(),
                "33" => new Ecf33(),
                "34" => new Ecf34(),
                "36" => new Ecf36(),
                "41" => new Ecf41(),
                "43" => new Ecf43(),
                "44" => new Ecf44(),
                "45" => new Ecf45(),
                "46" => new Ecf46(),
                "47" => new Ecf47(),
                "48" => new Ecf48(),
                _ => throw new ArgumentException($"Tipo de eCF no válido: {tipo}. Tipos válidos: 31, 32, 33, 34, 36, 41, 43, 44, 45, 46, 47, 48")
            };
        }

        /// <summary>
        /// Crea una Factura de Crédito Fiscal (e-CF 31)
        /// </summary>
        public static Ecf31 Create31() => new Ecf31();

        /// <summary>
        /// Crea una Factura de Consumo (e-CF 32)
        /// </summary>
        public static Ecf32 Create32() => new Ecf32();

        /// <summary>
        /// Crea una Nota de Débito (e-CF 33)
        /// </summary>
        public static Ecf33 Create33() => new Ecf33();

        /// <summary>
        /// Crea una Nota de Crédito (e-CF 34)
        /// </summary>
        public static Ecf34 Create34() => new Ecf34();

        /// <summary>
        /// Crea una Factura de Exportación (e-CF 36)
        /// </summary>
        public static Ecf36 Create36() => new Ecf36();

        /// <summary>
        /// Crea un Comprobante de Compras (e-CF 41)
        /// </summary>
        public static Ecf41 Create41() => new Ecf41();

        /// <summary>
        /// Crea un Comprobante de Pagos (e-CF 43)
        /// </summary>
        public static Ecf43 Create43() => new Ecf43();

        /// <summary>
        /// Crea un Comprobante de Retenciones (e-CF 44)
        /// </summary>
        public static Ecf44 Create44() => new Ecf44();

        /// <summary>
        /// Crea un Comprobante Gubernamental (e-CF 45)
        /// </summary>
        public static Ecf45 Create45() => new Ecf45();

        /// <summary>
        /// Crea un Comprobante de Turismo (e-CF 46)
        /// </summary>
        public static Ecf46 Create46() => new Ecf46();

        /// <summary>
        /// Crea un Comprobante para Pagos al Exterior (e-CF 47)
        /// </summary>
        public static Ecf47 Create47() => new Ecf47();

        /// <summary>
        /// Crea una Factura Especial (e-CF 48)
        /// </summary>
        public static Ecf48 Create48() => new Ecf48();

        /// <summary>
        /// Obtiene la descripción del tipo de eCF según normativa DGII
        /// </summary>
        public static string GetDescripcion(string tipo)
        {
            return tipo switch
            {
                "31" => "Factura de Crédito Fiscal Electrónica",
                "32" => "Factura de Consumo Electrónica",
                "33" => "Nota de Débito Electrónica",
                "34" => "Nota de Crédito Electrónica",
                "36" => "Comprobante de Exportaciones Electrónico",
                "41" => "Comprobante de Compras Electrónico",
                "43" => "Gastos Menores Electrónico",
                "44" => "Regímenes Especiales Electrónico",
                "45" => "Gubernamental Electrónico",
                "46" => "Comprobante de Turismo",
                "47" => "Comprobante para Pagos al Exterior Electrónico",
                "48" => "Factura Especial",
                _ => "Tipo desconocido"
            };
        }

        /// <summary>
        /// Obtiene el código B01, B02, etc. desde el código numérico
        /// </summary>
        public static string GetCodigoB(string tipo)
        {
            return tipo switch
            {
                "31" => "B01",
                "32" => "B02",
                "33" => "B03",
                "34" => "B04",
                "36" => "B12",
                "41" => "B05",
                "43" => "B06",
                "44" => "B07",
                "45" => "B08",
                "46" => "B09",
                "47" => "B10",
                "48" => "B11",
                _ => tipo
            };
        }
    }
}
