using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace FacturacionDGII.Core.Models.ECF
{
    /// <summary>
    /// e-CF 43 - Nota de Entrega Electrónica
    /// </summary>
    [XmlRoot("ECF")]
    public class Ecf43 : EcfBase
    {
        [XmlElement(Order = 0)]
        public Encabezado43 Encabezado { get; set; } = new();

        [XmlArray("DetallesItems", Order = 1)]
        [XmlArrayItem("Item")]
        public List<Item43> DetallesItems { get; set; } = new();

        [XmlArray("Subtotales", Order = 2)]
        [XmlArrayItem("Subtotal")]
        public List<Subtotal43>? Subtotales { get; set; }

        [XmlElement("Paginacion", Order = 3)]
        public Paginacion43? Paginacion { get; set; }
    }

    public class Encabezado43
    {
        [XmlElement(Order = 0)] public string Version { get; set; } = "1.0";
        [XmlElement(Order = 1)] public IdDoc43 IdDoc { get; set; } = new();
        [XmlElement(Order = 2)] public Emisor43 Emisor { get; set; } = new();
        [XmlElement(Order = 3)] public Totales43 Totales { get; set; } = new();
        [XmlElement(Order = 4)] public OtraMoneda43? OtraMoneda { get; set; }
    }

    public class IdDoc43
    {
        [XmlElement(Order = 0)] public string TipoeCF { get; set; } = "43";
        [XmlElement(Order = 1)] public string eNCF { get; set; } = string.Empty;
        [XmlElement(Order = 2)] public string FechaVencimientoSecuencia { get; set; } = string.Empty;
        [XmlElement(Order = 3)] public string? TipoPago { get; set; }
        [XmlElement(Order = 4)] public string? TotalPaginas { get; set; }

        public bool ShouldSerializeTipoPago() => !string.IsNullOrWhiteSpace(TipoPago);
        public bool ShouldSerializeTotalPaginas() => !string.IsNullOrWhiteSpace(TotalPaginas);
    }

    public class Emisor43
    {
        [XmlElement(Order = 0)] public string RNCEmisor { get; set; } = string.Empty;
        [XmlElement(Order = 1)] public string RazonSocialEmisor { get; set; } = "DOCUMENTOS ELECTRONICOS DE 02";
        [XmlElement(Order = 2)] public string? NombreComercial { get; set; } = "DOCUMENTOS ELECTRONICOS DE 02";
        [XmlElement(Order = 3)] public string? Sucursal { get; set; }
        [XmlElement(Order = 4)] public string DireccionEmisor { get; set; } = "AVE. ISABEL AGUIAR NO. 269, ZONA INDUSTRIAL DE HERRERA";
        [XmlElement(Order = 5)] public string? Municipio { get; set; } = "010100";
        [XmlElement(Order = 6)] public string? Provincia { get; set; } = "010000";
        [XmlElement(Order = 7)] public TablaTelefonoEmisor43? TablaTelefonoEmisor { get; set; }
        [XmlElement(Order = 8)] public string? CorreoEmisor { get; set; }
        [XmlElement(Order = 9)] public string? WebSite { get; set; } = "www.facturaelectronica.com";
        [XmlElement(Order = 10)] public string? ActividadEconomica { get; set; }
        [XmlElement(Order = 11)] public string? NumeroFacturaInterna { get; set; }
        [XmlElement(Order = 12)] public string? NumeroPedidoInterno { get; set; }
        [XmlElement(Order = 13)] public string? InformacionAdicionalEmisor { get; set; }
        [XmlElement(Order = 14)] public string FechaEmision { get; set; } = string.Empty;

        public bool ShouldSerializeNombreComercial() => !string.IsNullOrWhiteSpace(NombreComercial);
        public bool ShouldSerializeSucursal() => !string.IsNullOrWhiteSpace(Sucursal);
        public bool ShouldSerializeMunicipio() => !string.IsNullOrWhiteSpace(Municipio);
        public bool ShouldSerializeProvincia() => !string.IsNullOrWhiteSpace(Provincia);
        public bool ShouldSerializeTablaTelefonoEmisor() => TablaTelefonoEmisor != null && TablaTelefonoEmisor.TelefonoEmisor.Count > 0;
        public bool ShouldSerializeCorreoEmisor() => !string.IsNullOrWhiteSpace(CorreoEmisor);
        public bool ShouldSerializeWebSite() => !string.IsNullOrWhiteSpace(WebSite);
        public bool ShouldSerializeActividadEconomica() => !string.IsNullOrWhiteSpace(ActividadEconomica);
        public bool ShouldSerializeNumeroFacturaInterna() => !string.IsNullOrWhiteSpace(NumeroFacturaInterna);
        public bool ShouldSerializeNumeroPedidoInterno() => !string.IsNullOrWhiteSpace(NumeroPedidoInterno);
        public bool ShouldSerializeInformacionAdicionalEmisor() => !string.IsNullOrWhiteSpace(InformacionAdicionalEmisor);
    }

    public class Totales43
    {
        [XmlElement(Order = 0)] public string? MontoExento { get; set; }
        [XmlElement(Order = 1)] public string MontoTotal { get; set; } = string.Empty;
        [XmlElement(Order = 2)] public string? MontoPeriodo { get; set; }
        [XmlElement(Order = 3)] public string? SaldoAnterior { get; set; }
        [XmlElement(Order = 4)] public string? MontoAvancePago { get; set; }
        [XmlElement(Order = 5)] public string? ValorPagar { get; set; }

        public bool ShouldSerializeMontoExento() => !string.IsNullOrWhiteSpace(MontoExento);
        public bool ShouldSerializeMontoPeriodo() => !string.IsNullOrWhiteSpace(MontoPeriodo);
        public bool ShouldSerializeSaldoAnterior() => !string.IsNullOrWhiteSpace(SaldoAnterior);
        public bool ShouldSerializeMontoAvancePago() => !string.IsNullOrWhiteSpace(MontoAvancePago);
        public bool ShouldSerializeValorPagar() => !string.IsNullOrWhiteSpace(ValorPagar);
    }

    public class Item43
    {
        [XmlElement(Order = 0)] public int NumeroLinea { get; set; }
        [XmlElement(Order = 1)] public TablaCodigosItem43? TablaCodigosItem { get; set; }
        [XmlElement(Order = 2)] public string? IndicadorFacturacion { get; set; }
        [XmlElement(Order = 3)] public string NombreItem { get; set; } = string.Empty;
        [XmlElement(Order = 4)] public string IndicadorBienoServicio { get; set; } = "2";
        [XmlElement(Order = 5)] public string? DescripcionItem { get; set; }
        [XmlElement(Order = 6)] public string CantidadItem { get; set; } = string.Empty;
        [XmlElement(Order = 7)] public string? UnidadMedida { get; set; } = "43";
        [XmlElement(Order = 8)] public string PrecioUnitarioItem { get; set; } = string.Empty;
        [XmlElement(Order = 9)] public OtraMonedaDetalle43? OtraMonedaDetalle { get; set; }
        [XmlElement(Order = 10)] public string MontoItem { get; set; } = string.Empty;

        public bool ShouldSerializeTablaCodigosItem() => TablaCodigosItem != null && TablaCodigosItem.CodigosItem.Count > 0;
        public bool ShouldSerializeIndicadorFacturacion() => !string.IsNullOrWhiteSpace(IndicadorFacturacion);
        public bool ShouldSerializeNombreItem() => !string.IsNullOrWhiteSpace(NombreItem);
        public bool ShouldSerializeIndicadorBienoServicio() => !string.IsNullOrWhiteSpace(IndicadorBienoServicio);
        public bool ShouldSerializeDescripcionItem() => !string.IsNullOrWhiteSpace(DescripcionItem);
        public bool ShouldSerializeCantidadItem() => !string.IsNullOrWhiteSpace(CantidadItem);
        public bool ShouldSerializeUnidadMedida() => !string.IsNullOrWhiteSpace(UnidadMedida);
        public bool ShouldSerializePrecioUnitarioItem() => !string.IsNullOrWhiteSpace(PrecioUnitarioItem);
        public bool ShouldSerializeOtraMonedaDetalle() => OtraMonedaDetalle != null;
        public bool ShouldSerializeMontoItem() => !string.IsNullOrWhiteSpace(MontoItem);
    }

    public class Subtotal43
    {
        [XmlElement(Order = 0)] public int? NumeroSubTotal { get; set; }
        [XmlElement(Order = 1)] public string? DescripcionSubtotal { get; set; }
        [XmlElement(Order = 2)] public int? Orden { get; set; }
        [XmlElement(Order = 3)] public string? SubTotalExento { get; set; }
        [XmlElement(Order = 4)] public string? MontoSubTotal { get; set; }
        [XmlElement(Order = 5)] public int? Lineas { get; set; }

        public bool ShouldSerializeNumeroSubTotal() => NumeroSubTotal.HasValue;
        public bool ShouldSerializeDescripcionSubtotal() => !string.IsNullOrWhiteSpace(DescripcionSubtotal);
        public bool ShouldSerializeOrden() => Orden.HasValue;
        public bool ShouldSerializeSubTotalExento() => !string.IsNullOrWhiteSpace(SubTotalExento);
        public bool ShouldSerializeMontoSubTotal() => !string.IsNullOrWhiteSpace(MontoSubTotal);
        public bool ShouldSerializeLineas() => Lineas.HasValue;
    }

    public class Paginacion43
    {
        [XmlElement("Pagina")] public List<Pagina43> Pagina { get; set; } = new();
    }

    public class Pagina43
    {
        [XmlElement(Order = 0)] public int PaginaNo { get; set; }
        [XmlElement(Order = 1)] public int NoLineaDesde { get; set; }
        [XmlElement(Order = 2)] public int NoLineaHasta { get; set; }
        [XmlElement(Order = 3)] public string? MontoSubtotalPagina { get; set; }
        [XmlElement(Order = 4)] public string? SubtotalExentoPagina { get; set; }
        [XmlElement(Order = 5)] public string? SubtotalMontoNoFacturablePagina { get; set; }

        public bool ShouldSerializeMontoSubtotalPagina() => !string.IsNullOrWhiteSpace(MontoSubtotalPagina);
        public bool ShouldSerializeSubtotalExentoPagina() => !string.IsNullOrWhiteSpace(SubtotalExentoPagina);
        public bool ShouldSerializeSubtotalMontoNoFacturablePagina() => !string.IsNullOrWhiteSpace(SubtotalMontoNoFacturablePagina);
    }

    public class TablaCodigosItem43
    {
        [XmlElement("CodigosItem")]
        public List<CodigosItem43> CodigosItem { get; set; } = new();
    }

    public class CodigosItem43
    {
        [XmlElement(Order = 0)] public string? TipoCodigo { get; set; }
        [XmlElement(Order = 1)] public string? CodigoItem { get; set; }

        public bool ShouldSerializeTipoCodigo() => !string.IsNullOrWhiteSpace(TipoCodigo);
        public bool ShouldSerializeCodigoItem() => !string.IsNullOrWhiteSpace(CodigoItem);
    }

    public class OtraMonedaDetalle43
    {
        [XmlElement(Order = 0)] public string? PrecioOtraMoneda { get; set; }
        [XmlElement(Order = 1)] public string? DescuentoOtraMoneda { get; set; }
        [XmlElement(Order = 2)] public string? RecargoOtraMoneda { get; set; }
        [XmlElement(Order = 3)] public string? MontoItemOtraMoneda { get; set; }

        public bool ShouldSerializePrecioOtraMoneda() => !string.IsNullOrWhiteSpace(PrecioOtraMoneda);
        public bool ShouldSerializeDescuentoOtraMoneda() => !string.IsNullOrWhiteSpace(DescuentoOtraMoneda);
        public bool ShouldSerializeRecargoOtraMoneda() => !string.IsNullOrWhiteSpace(RecargoOtraMoneda);
        public bool ShouldSerializeMontoItemOtraMoneda() => !string.IsNullOrWhiteSpace(MontoItemOtraMoneda);
    }

    public class TablaTelefonoEmisor43
    {
        [XmlElement("TelefonoEmisor")]
        public List<string> TelefonoEmisor { get; set; } = new();
    }

    public class OtraMoneda43
    {
        [XmlElement(Order = 0)] public string? TipoMoneda { get; set; }
        [XmlElement(Order = 1)] public string? TipoCambio { get; set; }
        [XmlElement(Order = 2)] public string? MontoExentoOtraMoneda { get; set; }
        [XmlElement(Order = 3)] public string? MontoTotalOtraMoneda { get; set; }

        public bool ShouldSerializeTipoMoneda() => !string.IsNullOrWhiteSpace(TipoMoneda);
        public bool ShouldSerializeTipoCambio() => !string.IsNullOrWhiteSpace(TipoCambio);
        public bool ShouldSerializeMontoExentoOtraMoneda() => !string.IsNullOrWhiteSpace(MontoExentoOtraMoneda);
        public bool ShouldSerializeMontoTotalOtraMoneda() => !string.IsNullOrWhiteSpace(MontoTotalOtraMoneda);
    }
}
