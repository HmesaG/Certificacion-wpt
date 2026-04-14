using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace FacturacionDGII.Core.Models.ECF
{
    /// <summary>
    /// e-CF 33 - Nota de Débito Electrónica
    /// Basado en el XSD oficial de la DGII "e-CF 33 v.1.0.xsd"
    /// </summary>
    [XmlRoot("ECF")]
    public class Ecf33 : EcfBase
    {
        [XmlElement(Order = 0)]
        public Encabezado33 Encabezado { get; set; } = new();

        [XmlArray("DetallesItems", Order = 1)]
        [XmlArrayItem("Item")]
        public List<Item33> DetallesItems { get; set; } = new();

        [XmlElement("InformacionReferencia", Order = 2)]
        public InformacionReferencia InformacionReferencia { get; set; } = new();
    }

    public class Encabezado33
    {
        [XmlElement(Order = 0)] public string Version { get; set; } = "1.0";
        [XmlElement(Order = 1)] public IdDoc33 IdDoc { get; set; } = new();
        [XmlElement(Order = 2)] public Emisor33 Emisor { get; set; } = new();
        [XmlElement(Order = 3)] public Comprador33? Comprador { get; set; }
        [XmlElement(Order = 4)] public InformacionesAdicionales33? InformacionesAdicionales { get; set; }
        [XmlElement(Order = 5)] public Transporte33? Transporte { get; set; }
        [XmlElement(Order = 6)] public Totales33 Totales { get; set; } = new();
        [XmlElement(Order = 7)] public OtraMoneda33? OtraMoneda { get; set; }
    }

    public class IdDoc33
    {
        [XmlElement] public string TipoeCF { get; set; } = "33";
        [XmlElement] public string eNCF { get; set; } = string.Empty;
        [XmlElement] public string FechaVencimientoSecuencia { get; set; } = string.Empty;
        [XmlElement] public string IndicadorEnvioDiferido { get; set; } = string.Empty;
        [XmlElement] public string IndicadorMontoGravado { get; set; } = string.Empty;
        [XmlElement] public string IndicadorServicioTodoIncluido { get; set; } = string.Empty;
        [XmlElement] public string TipoIngresos { get; set; } = string.Empty;
        [XmlElement] public string TipoPago { get; set; } = string.Empty;
        [XmlElement] public string FechaLimitePago { get; set; } = string.Empty;
        [XmlElement] public string TerminoPago { get; set; } = string.Empty;
        [XmlElement] public TablaFormasPago33? TablaFormasPago { get; set; }
        [XmlElement] public string TipoCuentaPago { get; set; } = string.Empty;
        [XmlElement] public string NumeroCuentaPago { get; set; } = string.Empty;
        [XmlElement] public string BancoPago { get; set; } = string.Empty;
        [XmlElement] public string FechaDesde { get; set; } = string.Empty;
        [XmlElement] public string FechaHasta { get; set; } = string.Empty;
        [XmlElement] public string TotalPaginas { get; set; } = string.Empty;
    }

    public class Emisor33
    {
        [XmlElement] public string RNCEmisor { get; set; } = string.Empty;
        [XmlElement] public string RazonSocialEmisor { get; set; } = string.Empty;
        [XmlElement] public string NombreComercial { get; set; } = string.Empty;
        [XmlElement] public string Sucursal { get; set; } = string.Empty;
        [XmlElement] public string DireccionEmisor { get; set; } = string.Empty;
        [XmlElement] public string Municipio { get; set; } = string.Empty;
        [XmlElement] public string Provincia { get; set; } = string.Empty;
        [XmlElement] public TablaTelefonoEmisor33? TablaTelefonoEmisor { get; set; }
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

    public class Comprador33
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

    public class Totales33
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
        [XmlElement] public ImpuestosAdicionales33? ImpuestosAdicionales { get; set; }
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

        public bool ShouldSerializeTotalITBIS() => ShouldSerializeMoney(TotalITBIS);
        public bool ShouldSerializeTotalITBIS1() => ShouldSerializeMoney(TotalITBIS1);
        public bool ShouldSerializeTotalITBIS2() => ShouldSerializeMoney(TotalITBIS2);
        public bool ShouldSerializeTotalITBIS3() => ShouldSerializeMoney(TotalITBIS3);
        public bool ShouldSerializeTotalITBISRetenido() => ShouldSerializeMoney(TotalITBISRetenido);
        public bool ShouldSerializeTotalITBISPercepcion() => ShouldSerializeMoney(TotalITBISPercepcion);
        public bool ShouldSerializeTotalISRRetencion() => ShouldSerializeMoney(TotalISRRetencion);
        public bool ShouldSerializeTotalISRPercepcion() => ShouldSerializeMoney(TotalISRPercepcion);

        private static bool ShouldSerializeMoney(string value)
        {
            return !string.IsNullOrWhiteSpace(value) &&
                   value != "0" &&
                   value != "0.0" &&
                   value != "0.00" &&
                   value != "0.000" &&
                   value != "0.0000";
        }
    }

    public class Item33
    {
        [XmlElement] public int NumeroLinea { get; set; }
        [XmlElement] public TablaCodigosItem33? TablaCodigosItem { get; set; }
        [XmlElement] public string IndicadorFacturacion { get; set; } = string.Empty;
        [XmlElement] public Retencion33? Retencion { get; set; }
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

    public class InformacionReferencia
    {
        [XmlElement] public string NCFModificado { get; set; } = string.Empty;
        [XmlElement] public string RNCOtroContribuyente { get; set; } = string.Empty;
        [XmlElement] public string FechaNCFModificado { get; set; } = string.Empty;
        [XmlElement] public string CodigoModificacion { get; set; } = string.Empty;
        [XmlElement] public string RazonModificacion { get; set; } = string.Empty;
    }

    // Clases auxiliares (referencias a las de Ecf31)
    public class TablaFormasPago33 { [XmlElement("FormaDePago")] public List<FormaDePago33> FormaDePago { get; set; } = new(); }
    public class FormaDePago33 { [XmlElement] public string FormaPago { get; set; } = string.Empty; [XmlElement] public string MontoPago { get; set; } = string.Empty; }
    public class TablaTelefonoEmisor33 { [XmlElement("TelefonoEmisor")] public List<string> TelefonoEmisor { get; set; } = new(); }
    public class ImpuestosAdicionales33 { [XmlElement("ImpuestoAdicional")] public List<ImpuestoAdicional33> ImpuestoAdicional { get; set; } = new(); }
    public class ImpuestoAdicional33 { [XmlElement] public string TipoImpuesto { get; set; } = string.Empty; [XmlElement] public string TasaImpuestoAdicional { get; set; } = string.Empty; [XmlElement] public string MontoImpuestoSelectivoConsumoEspecifico { get; set; } = string.Empty; [XmlElement] public string MontoImpuestoSelectivoConsumoAdvalorem { get; set; } = string.Empty; [XmlElement] public string OtrosImpuestosAdicionales { get; set; } = string.Empty; }
    public class OtraMoneda33 { [XmlElement] public string TipoMoneda { get; set; } = string.Empty; [XmlElement] public string TipoCambio { get; set; } = string.Empty; [XmlElement] public string MontoGravadoTotalOtraMoneda { get; set; } = string.Empty; [XmlElement] public string MontoTotalOtraMoneda { get; set; } = string.Empty; }
    public class InformacionesAdicionales33 { [XmlElement] public string FechaEmbarque { get; set; } = string.Empty; [XmlElement] public string NumeroEmbarque { get; set; } = string.Empty; [XmlElement] public string NumeroContenedor { get; set; } = string.Empty; [XmlElement] public string NumeroReferencia { get; set; } = string.Empty; }
    public class Transporte33 { [XmlElement] public string Conductor { get; set; } = string.Empty; [XmlElement] public string Placa { get; set; } = string.Empty; }
    public class TablaCodigosItem33 { [XmlElement("CodigosItem")] public List<CodigosItem33> CodigosItem { get; set; } = new(); }
    public class CodigosItem33 { [XmlElement] public string TipoCodigo { get; set; } = string.Empty; [XmlElement] public string CodigoItem { get; set; } = string.Empty; }
    public class Retencion33 { [XmlElement] public string IndicadorAgenteRetencionoPercepcion { get; set; } = string.Empty; [XmlElement] public string MontoITBISRetenido { get; set; } = string.Empty; [XmlElement] public string MontoISRRetenido { get; set; } = string.Empty; }
}
