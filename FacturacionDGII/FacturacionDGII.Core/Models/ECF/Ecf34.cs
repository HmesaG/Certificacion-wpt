using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace FacturacionDGII.Core.Models.ECF
{
    /// <summary>
    /// e-CF 34 - Nota de Crédito Electrónica
    /// Basado en el XSD oficial de la DGII "e-CF 34 v.1.0.xsd"
    /// </summary>
    [XmlRoot("ECF")]
    public class Ecf34 : EcfBase
    {
        [XmlElement(Order = 0)]
        public Encabezado34 Encabezado { get; set; } = new();

        [XmlArray("DetallesItems", Order = 1)]
        [XmlArrayItem("Item")]
        public List<Item34> DetallesItems { get; set; } = new();

        [XmlElement("Subtotales", Order = 2)]
        public Subtotales34? Subtotales { get; set; }

        [XmlElement("DescuentosORecargos", Order = 3)]
        public DescuentosORecargos34? DescuentosORecargos { get; set; }

        [XmlElement("Paginacion", Order = 4)]
        public Paginacion34? Paginacion { get; set; }

        [XmlElement("InformacionReferencia", Order = 5)]
        public InformacionReferencia34 InformacionReferencia { get; set; } = new();
    }

    public class Encabezado34
    {
        [XmlElement(Order = 0)] public string Version { get; set; } = "1.0";
        [XmlElement(Order = 1)] public IdDoc34 IdDoc { get; set; } = new();
        [XmlElement(Order = 2)] public Emisor34 Emisor { get; set; } = new();
        [XmlElement(Order = 3)] public Comprador34? Comprador { get; set; }
        [XmlElement(Order = 4)] public InformacionesAdicionales34? InformacionesAdicionales { get; set; }
        [XmlElement(Order = 5)] public Transporte34? Transporte { get; set; }
        [XmlElement(Order = 6)] public Totales34 Totales { get; set; } = new();
        [XmlElement(Order = 7)] public OtraMoneda34? OtraMoneda { get; set; }
    }

    public class IdDoc34
    {
        [XmlElement] public string TipoeCF { get; set; } = "34";
        [XmlElement] public string eNCF { get; set; } = string.Empty;
        [XmlElement] public string IndicadorNotaCredito { get; set; } = "0";
        [XmlElement] public string IndicadorEnvioDiferido { get; set; } = string.Empty;
        [XmlElement] public string IndicadorMontoGravado { get; set; } = string.Empty;
        [XmlElement] public string IndicadorServicioTodoIncluido { get; set; } = string.Empty;
        [XmlElement] public string TipoIngresos { get; set; } = string.Empty;
        [XmlElement] public string TipoPago { get; set; } = string.Empty;
        [XmlElement] public string FechaLimitePago { get; set; } = string.Empty;
        [XmlElement] public string FechaDesde { get; set; } = string.Empty;
        [XmlElement] public string FechaHasta { get; set; } = string.Empty;
        [XmlElement] public string TotalPaginas { get; set; } = string.Empty;
    }

    public class Emisor34
    {
        [XmlElement] public string RNCEmisor { get; set; } = string.Empty;
        [XmlElement] public string RazonSocialEmisor { get; set; } = string.Empty;
        [XmlElement] public string NombreComercial { get; set; } = string.Empty;
        [XmlElement] public string Sucursal { get; set; } = string.Empty;
        [XmlElement] public string DireccionEmisor { get; set; } = string.Empty;
        [XmlElement] public string Municipio { get; set; } = string.Empty;
        [XmlElement] public string Provincia { get; set; } = string.Empty;
        [XmlElement] public TablaTelefonoEmisor34? TablaTelefonoEmisor { get; set; }
        [XmlElement] public string CorreoEmisor { get; set; } = string.Empty;
        [XmlElement] public string WebSite { get; set; } = string.Empty;
        [XmlElement] public string ActividadEconomica { get; set; } = string.Empty;
        [XmlElement] public string CodigoVendedor { get; set; } = string.Empty;
        [XmlElement] public string NumeroFacturaInterna { get; set; } = string.Empty;
        [XmlElement] public string NumeroPedidoInterno { get; set; } = string.Empty;
        [XmlElement] public string ZonaVenta { get; set; } = string.Empty;
        [XmlElement] public string RutaVenta { get; set; } = string.Empty;
        [XmlElement] public string InformacionAdicionalEmisor { get; set; } = string.Empty;
        [XmlElement] public string FechaEmision { get; set; } = string.Empty;
    }

    public class Comprador34
    {
        [XmlElement] public string RNCComprador { get; set; } = string.Empty;
        [XmlElement] public string IdentificadorExtranjero { get; set; } = string.Empty;
        [XmlElement] public string RazonSocialComprador { get; set; } = string.Empty;
        [XmlElement] public string ContactoComprador { get; set; } = string.Empty;
        [XmlElement] public string CorreoComprador { get; set; } = string.Empty;
        [XmlElement] public string DireccionComprador { get; set; } = string.Empty;
        [XmlElement] public string MunicipioComprador { get; set; } = string.Empty;
        [XmlElement] public string ProvinciaComprador { get; set; } = string.Empty;
        [XmlElement] public string FechaEntrega { get; set; } = string.Empty;
        [XmlElement] public string ContactoEntrega { get; set; } = string.Empty;
        [XmlElement] public string DireccionEntrega { get; set; } = string.Empty;
        [XmlElement] public string TelefonoAdicional { get; set; } = string.Empty;
        [XmlElement] public string FechaOrdenCompra { get; set; } = string.Empty;
        [XmlElement] public string NumeroOrdenCompra { get; set; } = string.Empty;
        [XmlElement] public string CodigoInternoComprador { get; set; } = string.Empty;
        [XmlElement] public string ResponsablePago { get; set; } = string.Empty;
        [XmlElement] public string InformacionAdicionalComprador { get; set; } = string.Empty;
    }

    public class Totales34
    {
        [XmlElement] public string MontoGravadoTotal { get; set; } = string.Empty;
        [XmlElement] public string MontoGravadoI1 { get; set; } = string.Empty;
        [XmlElement] public string MontoGravadoI2 { get; set; } = string.Empty;
        [XmlElement] public string MontoGravadoI3 { get; set; } = string.Empty;
        [XmlElement] public string MontoExento { get; set; } = string.Empty;
        [XmlElement] public string ITBIS1 { get; set; } = string.Empty;
        [XmlElement] public string ITBIS2 { get; set; } = string.Empty;
        [XmlElement] public string ITBIS3 { get; set; } = string.Empty;
        [XmlElement] public string TotalITBIS { get; set; } = string.Empty;
        [XmlElement] public string TotalITBIS1 { get; set; } = string.Empty;
        [XmlElement] public string TotalITBIS2 { get; set; } = string.Empty;
        [XmlElement] public string TotalITBIS3 { get; set; } = string.Empty;
        [XmlElement] public string MontoImpuestoAdicional { get; set; } = string.Empty;
        [XmlElement] public ImpuestosAdicionales34? ImpuestosAdicionales { get; set; }
        [XmlElement] public string MontoTotal { get; set; } = string.Empty;
        [XmlElement] public string MontoNoFacturable { get; set; } = string.Empty;
        [XmlElement] public string MontoPeriodo { get; set; } = string.Empty;
        [XmlElement] public string SaldoAnterior { get; set; } = string.Empty;
        [XmlElement] public string MontoAvancePago { get; set; } = string.Empty;
        [XmlElement] public string ValorPagar { get; set; } = string.Empty;
        [XmlElement] public string TotalITBISRetenido { get; set; } = string.Empty;
        [XmlElement] public string TotalISRRetencion { get; set; } = string.Empty;
        [XmlElement] public string TotalITBISPercepcion { get; set; } = string.Empty;
        [XmlElement] public string TotalISRPercepcion { get; set; } = string.Empty;

    }

    public class Item34
    {
        [XmlElement] public int NumeroLinea { get; set; }
        [XmlElement] public TablaCodigosItem34? TablaCodigosItem { get; set; }
        [XmlElement] public string IndicadorFacturacion { get; set; } = string.Empty;
        [XmlElement] public Retencion34? Retencion { get; set; }
        [XmlElement] public string NombreItem { get; set; } = string.Empty;
        [XmlElement] public string IndicadorBienoServicio { get; set; } = string.Empty;
        [XmlElement] public string DescripcionItem { get; set; } = string.Empty;
        [XmlElement] public string CantidadItem { get; set; } = string.Empty;
        [XmlElement] public string UnidadMedida { get; set; } = string.Empty;
        [XmlElement] public string FechaElaboracion { get; set; } = string.Empty;
        [XmlElement] public string FechaVencimientoItem { get; set; } = string.Empty;
        [XmlElement] public string PrecioUnitarioItem { get; set; } = string.Empty;
        [XmlElement] public string DescuentoMonto { get; set; } = string.Empty;
        [XmlElement] public string RecargoMonto { get; set; } = string.Empty;
        [XmlElement] public string MontoItem { get; set; } = string.Empty;
    }

    public class InformacionReferencia34
    {
        [XmlElement] public string NCFModificado { get; set; } = string.Empty;
        [XmlElement] public string RNCOtroContribuyente { get; set; } = string.Empty;
        [XmlElement] public string FechaNCFModificado { get; set; } = string.Empty;
        [XmlElement] public string CodigoModificacion { get; set; } = string.Empty;
        [XmlElement] public string RazonModificacion { get; set; } = string.Empty;
    }

    public class Subtotales34
    {
        [XmlElement("Subtotal")] public List<Subtotal34> Subtotal { get; set; } = new();
    }

    public class Subtotal34
    {
        [XmlElement] public int NumeroSubTotal { get; set; }
        [XmlElement] public string DescripcionSubtotal { get; set; } = string.Empty;
        [XmlElement] public int Orden { get; set; }
        [XmlElement] public string SubTotalMontoGravadoTotal { get; set; } = string.Empty;
        [XmlElement] public string SubTotalMontoGravadoI1 { get; set; } = string.Empty;
        [XmlElement] public string SubTotalMontoGravadoI2 { get; set; } = string.Empty;
        [XmlElement] public string SubTotalMontoGravadoI3 { get; set; } = string.Empty;
        [XmlElement] public string SubTotaITBIS { get; set; } = string.Empty;
        [XmlElement] public string SubTotaITBIS1 { get; set; } = string.Empty;
        [XmlElement] public string SubTotaITBIS2 { get; set; } = string.Empty;
        [XmlElement] public string SubTotaITBIS3 { get; set; } = string.Empty;
        [XmlElement] public string SubTotalImpuestoAdicional { get; set; } = string.Empty;
        [XmlElement] public string SubTotalExento { get; set; } = string.Empty;
        [XmlElement] public string MontoSubTotal { get; set; } = string.Empty;
        [XmlElement] public string Lineas { get; set; } = string.Empty;
    }

    public class DescuentosORecargos34
    {
        [XmlElement("DescuentoORecargo")] public List<DescuentoORecargo34> DescuentoORecargo { get; set; } = new();
    }

    public class DescuentoORecargo34
    {
        [XmlElement] public int NumeroLinea { get; set; }
        [XmlElement] public string TipoAjuste { get; set; } = string.Empty;
        [XmlElement] public string IndicadorNorma1007 { get; set; } = string.Empty;
        [XmlElement] public string DescripcionDescuentooRecargo { get; set; } = string.Empty;
        [XmlElement] public string TipoValor { get; set; } = string.Empty;
        [XmlElement] public string ValorDescuentooRecargo { get; set; } = string.Empty;
        [XmlElement] public string MontoDescuentooRecargo { get; set; } = string.Empty;
        [XmlElement] public string MontoDescuentooRecargoOtraMoneda { get; set; } = string.Empty;
        [XmlElement] public string IndicadorFacturacionDescuentooRecargo { get; set; } = string.Empty;
    }

    public class Paginacion34
    {
        [XmlElement("Pagina")] public List<Pagina34> Pagina { get; set; } = new();
    }

    public class Pagina34
    {
        [XmlElement] public int PaginaNo { get; set; }
        [XmlElement] public int NoLineaDesde { get; set; }
        [XmlElement] public int NoLineaHasta { get; set; }
        [XmlElement] public string SubtotalMontoGravadoPagina { get; set; } = string.Empty;
        [XmlElement] public string SubtotalMontoGravado1Pagina { get; set; } = string.Empty;
        [XmlElement] public string SubtotalMontoGravado2Pagina { get; set; } = string.Empty;
        [XmlElement] public string SubtotalMontoGravado3Pagina { get; set; } = string.Empty;
        [XmlElement] public string SubtotalExentoPagina { get; set; } = string.Empty;
        [XmlElement] public string SubtotalItbisPagina { get; set; } = string.Empty;
        [XmlElement] public string SubtotalItbis1Pagina { get; set; } = string.Empty;
        [XmlElement] public string SubtotalItbis2Pagina { get; set; } = string.Empty;
        [XmlElement] public string SubtotalItbis3Pagina { get; set; } = string.Empty;
        [XmlElement] public string SubtotalImpuestoAdicionalPagina { get; set; } = string.Empty;
        [XmlElement] public SubtotalImpuestoAdicionalPagina34? SubtotalImpuestoAdicional { get; set; }
        [XmlElement] public string MontoSubtotalPagina { get; set; } = string.Empty;
        [XmlElement] public string SubtotalMontoNoFacturablePagina { get; set; } = string.Empty;
    }

    public class SubtotalImpuestoAdicionalPagina34
    {
        [XmlElement] public string SubtotalImpuestoSelectivoConsumoEspecificoPagina { get; set; } = string.Empty;
        [XmlElement] public string SubtotalOtrosImpuesto { get; set; } = string.Empty;
    }

    // Clases auxiliares
    public class TablaTelefonoEmisor34 { [XmlElement("TelefonoEmisor")] public List<string> TelefonoEmisor { get; set; } = new(); }
    public class ImpuestosAdicionales34 { [XmlElement("ImpuestoAdicional")] public List<ImpuestoAdicional34> ImpuestoAdicional { get; set; } = new(); }
    public class ImpuestoAdicional34 { [XmlElement] public string TipoImpuesto { get; set; } = string.Empty; [XmlElement] public string TasaImpuestoAdicional { get; set; } = string.Empty; [XmlElement] public string OtrosImpuestosAdicionales { get; set; } = string.Empty; }
    public class OtraMoneda34 { [XmlElement] public string TipoMoneda { get; set; } = string.Empty; [XmlElement] public string TipoCambio { get; set; } = string.Empty; [XmlElement] public string MontoTotalOtraMoneda { get; set; } = string.Empty; }
    public class InformacionesAdicionales34 { [XmlElement] public string FechaEmbarque { get; set; } = string.Empty; [XmlElement] public string NumeroEmbarque { get; set; } = string.Empty; }
    public class Transporte34 { [XmlElement] public string Conductor { get; set; } = string.Empty; [XmlElement] public string Placa { get; set; } = string.Empty; }
    public class TablaCodigosItem34 { [XmlElement("CodigosItem")] public List<CodigosItem34> CodigosItem { get; set; } = new(); }
    public class CodigosItem34 { [XmlElement] public string TipoCodigo { get; set; } = string.Empty; [XmlElement] public string CodigoItem { get; set; } = string.Empty; }
    public class Retencion34 { [XmlElement] public string IndicadorAgenteRetencionoPercepcion { get; set; } = string.Empty; [XmlElement] public string MontoITBISRetenido { get; set; } = string.Empty; [XmlElement] public string MontoISRRetenido { get; set; } = string.Empty; }
}
