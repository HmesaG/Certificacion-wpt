using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace FacturacionDGII.Core.Models.ECF
{
    /// <summary>
    /// e-CF 36 - Comprobante de Exportaciones Electrónico
    /// </summary>
    [XmlRoot("ECF")]
    public class Ecf36 : EcfBase
    {
        public Encabezado36 Encabezado { get; set; } = new();
        [XmlArray("DetallesItems")]
        [XmlArrayItem("Item")]
        public List<Item36> DetallesItems { get; set; } = new();
    }
    public class Encabezado36 { public string Version { get; set; } = "1.0"; public IdDoc36 IdDoc { get; set; } = new(); public Emisor36 Emisor { get; set; } = new(); public Comprador36 Comprador { get; set; } = new(); public Totales36 Totales { get; set; } = new(); public OtraMoneda36? OtraMoneda { get; set; } }
    public class IdDoc36 { [XmlElement] public string TipoeCF { get; set; } = "36"; [XmlElement] public string eNCF { get; set; } = string.Empty; [XmlElement] public string FechaVencimientoSecuencia { get; set; } = string.Empty; [XmlElement] public string TipoIngresos { get; set; } = string.Empty; [XmlElement] public string TipoPago { get; set; } = string.Empty; }
    public class Emisor36 { [XmlElement] public string RNCEmisor { get; set; } = string.Empty; [XmlElement] public string RazonSocialEmisor { get; set; } = string.Empty; [XmlElement] public string DireccionEmisor { get; set; } = string.Empty; [XmlElement] public string CorreoEmisor { get; set; } = string.Empty; [XmlElement] public string FechaEmision { get; set; } = string.Empty; }
    public class Comprador36 { [XmlElement] public string IdentificadorExtranjero { get; set; } = string.Empty; [XmlElement] public string RazonSocialComprador { get; set; } = string.Empty; [XmlElement] public string DireccionComprador { get; set; } = string.Empty; [XmlElement] public string PaisComprador { get; set; } = string.Empty; }
    public class Totales36 { [XmlElement] public string MontoExento { get; set; } = string.Empty; [XmlElement] public string MontoTotal { get; set; } = string.Empty; [XmlElement] public string ValorPagar { get; set; } = string.Empty; }
    public class Item36 { [XmlElement] public int NumeroLinea { get; set; } [XmlElement] public string NombreItem { get; set; } = string.Empty; [XmlElement] public string CantidadItem { get; set; } = string.Empty; [XmlElement] public string PrecioUnitarioItem { get; set; } = string.Empty; [XmlElement] public string MontoItem { get; set; } = string.Empty; }
    public class OtraMoneda36 { [XmlElement] public string TipoMoneda { get; set; } = string.Empty; [XmlElement] public string TipoCambio { get; set; } = string.Empty; [XmlElement] public string MontoTotalOtraMoneda { get; set; } = string.Empty; }
}
