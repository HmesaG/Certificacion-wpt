using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace FacturacionDGII.Core.Models.ECF
{
    /// <summary>
    /// e-CF 48 - Factura Especial
    /// </summary>
    [XmlRoot("ECF")]
    public class Ecf48 : EcfBase
    {
        [XmlElement(Order = 0)]
        public Encabezado48 Encabezado { get; set; } = new();
        [XmlArray("DetallesItems", Order = 1)]
        [XmlArrayItem("Item")]
        public List<Item48> DetallesItems { get; set; } = new();
    }
    public class Encabezado48 { public string Version { get; set; } = "1.0"; public IdDoc48 IdDoc { get; set; } = new(); public Emisor48 Emisor { get; set; } = new(); public Comprador48 Comprador { get; set; } = new(); public Totales48 Totales { get; set; } = new(); }
    public class IdDoc48 { [XmlElement] public string TipoeCF { get; set; } = "48"; [XmlElement] public string eNCF { get; set; } = string.Empty; [XmlElement] public string FechaVencimientoSecuencia { get; set; } = string.Empty; }
    public class Emisor48 { [XmlElement] public string RNCEmisor { get; set; } = string.Empty; [XmlElement] public string RazonSocialEmisor { get; set; } = string.Empty; [XmlElement] public string DireccionEmisor { get; set; } = string.Empty; [XmlElement] public string FechaEmision { get; set; } = string.Empty; }
    public class Comprador48 { [XmlElement] public string RNCComprador { get; set; } = string.Empty; [XmlElement] public string RazonSocialComprador { get; set; } = string.Empty; }
    public class Totales48 { [XmlElement] public string MontoExento { get; set; } = string.Empty; [XmlElement] public string MontoTotal { get; set; } = string.Empty; [XmlElement] public string ValorPagar { get; set; } = string.Empty; }
    public class Item48 { [XmlElement] public int NumeroLinea { get; set; } [XmlElement] public string IndicadorFacturacion { get; set; } = string.Empty; [XmlElement] public string NombreItem { get; set; } = string.Empty; [XmlElement] public string MontoItem { get; set; } = string.Empty; }
}
