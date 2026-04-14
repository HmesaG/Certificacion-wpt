using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace FacturacionDGII.Core.Models.ECF
{
    /// <summary>
    /// e-CF 32 - Factura de Consumo Electrónica
    /// Basado en el XSD oficial de la DGII "e-CF 32 v.1.0.xsd"
    /// </summary>
    [XmlRoot("ECF")]
    public class Ecf32 : EcfBase
    {
        [XmlElement(Order = 0)]
        public Encabezado32 Encabezado { get; set; } = new();

        [XmlArray("DetallesItems", Order = 1)]
        [XmlArrayItem("Item")]
        public List<Item32> DetallesItems { get; set; } = new();
    }

    /// <summary>
    /// Encabezado específico para e-CF 32
    /// </summary>
    public class Encabezado32
    {
        [XmlElement(Order = 0)] public string Version { get; set; } = "1.0";
        [XmlElement(Order = 1)] public IdDoc32 IdDoc { get; set; } = new();
        [XmlElement(Order = 2)] public Emisor32 Emisor { get; set; } = new();
        [XmlElement(Order = 3)] public Comprador32 Comprador { get; set; } = new();
        [XmlElement(Order = 4)] public InformacionesAdicionales32? InformacionesAdicionales { get; set; }
        [XmlElement(Order = 5)] public Transporte32? Transporte { get; set; }
        [XmlElement(Order = 6)] public Totales32 Totales { get; set; } = new();
        [XmlElement(Order = 7)] public OtraMoneda32? OtraMoneda { get; set; }
    }

    /// <summary>
    /// Información del documento para e-CF 32
    /// </summary>
    public class IdDoc32
    {
        [XmlElement] public string TipoeCF { get; set; } = "32";
        [XmlElement] public string eNCF { get; set; } = string.Empty;
        [XmlElement] public string IndicadorEnvioDiferido { get; set; } = string.Empty;
        [XmlElement] public string IndicadorMontoGravado { get; set; } = string.Empty;
        [XmlElement] public string IndicadorServicioTodoIncluido { get; set; } = string.Empty;
        [XmlElement] public string TipoIngresos { get; set; } = string.Empty;
        [XmlElement] public string TipoPago { get; set; } = string.Empty;
        [XmlElement] public string FechaLimitePago { get; set; } = string.Empty;
        [XmlElement] public string TerminoPago { get; set; } = string.Empty;
        [XmlElement] public TablaFormasPago32? TablaFormasPago { get; set; }
        [XmlElement] public string TipoCuentaPago { get; set; } = string.Empty;
        [XmlElement] public string NumeroCuentaPago { get; set; } = string.Empty;
        [XmlElement] public string BancoPago { get; set; } = string.Empty;
        [XmlElement] public string FechaDesde { get; set; } = string.Empty;
        [XmlElement] public string FechaHasta { get; set; } = string.Empty;
        [XmlElement] public string TotalPaginas { get; set; } = string.Empty;
    }

    /// <summary>
    /// Emisor para e-CF 32
    /// </summary>
    public class Emisor32
    {
        [XmlElement] public string RNCEmisor { get; set; } = string.Empty;
        [XmlElement] public string RazonSocialEmisor { get; set; } = string.Empty;
        [XmlElement] public string NombreComercial { get; set; } = string.Empty;
        [XmlElement] public string Sucursal { get; set; } = string.Empty;
        [XmlElement] public string DireccionEmisor { get; set; } = string.Empty;
        [XmlElement] public string Municipio { get; set; } = string.Empty;
        [XmlElement] public string Provincia { get; set; } = string.Empty;
        [XmlElement] public TablaTelefonoEmisor32? TablaTelefonoEmisor { get; set; }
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

    /// <summary>
    /// Comprador para e-CF 32 (opcional para consumidores finales)
    /// </summary>
    public class Comprador32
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

    /// <summary>
    /// Totales para e-CF 32
    /// </summary>
    public class Totales32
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
        [XmlElement] public ImpuestosAdicionales32? ImpuestosAdicionales { get; set; }
        [XmlElement] public string MontoTotal { get; set; } = string.Empty;
        [XmlElement] public string MontoNoFacturable { get; set; } = string.Empty;
        [XmlElement] public string MontoPeriodo { get; set; } = string.Empty;
        [XmlElement] public string SaldoAnterior { get; set; } = string.Empty;
        [XmlElement] public string MontoAvancePago { get; set; } = string.Empty;
        [XmlElement] public string ValorPagar { get; set; } = string.Empty;
    }

    /// <summary>
    /// Item para e-CF 32
    /// </summary>
    public class Item32
    {
        [XmlElement] public int NumeroLinea { get; set; }
        [XmlElement] public TablaCodigosItem32? TablaCodigosItem { get; set; }
        [XmlElement] public string IndicadorFacturacion { get; set; } = string.Empty;
        [XmlElement] public string NombreItem { get; set; } = string.Empty;
        [XmlElement] public string IndicadorBienoServicio { get; set; } = string.Empty;
        [XmlElement] public string DescripcionItem { get; set; } = string.Empty;
        [XmlElement] public string CantidadItem { get; set; } = string.Empty;
        [XmlElement] public string UnidadMedida { get; set; } = string.Empty;
        [XmlElement] public string CantidadReferencia { get; set; } = string.Empty;
        [XmlElement] public string UnidadReferencia { get; set; } = string.Empty;
        [XmlElement] public TablaSubcantidad32? TablaSubcantidad { get; set; }
        [XmlElement] public string GradosAlcohol { get; set; } = string.Empty;
        [XmlElement] public string PrecioUnitarioReferencia { get; set; } = string.Empty;
        [XmlElement] public string FechaElaboracion { get; set; } = string.Empty;
        [XmlElement] public string FechaVencimientoItem { get; set; } = string.Empty;
        [XmlElement] public Mineria32? Mineria { get; set; }
        [XmlElement] public string PrecioUnitarioItem { get; set; } = string.Empty;
        [XmlElement] public string DescuentoMonto { get; set; } = string.Empty;
        [XmlElement] public TablaSubDescuento32? TablaSubDescuento { get; set; }
        [XmlElement] public string RecargoMonto { get; set; } = string.Empty;
        [XmlElement] public TablaSubRecargo32? TablaSubRecargo { get; set; }
        [XmlElement] public TablaImpuestoAdicional32? TablaImpuestoAdicional { get; set; }
        [XmlElement] public string MontoItem { get; set; } = string.Empty;
    }

    // Clases auxiliares para e-CF 32
    public class TablaFormasPago32
    {
        [XmlElement("FormaDePago")]
        public List<FormaDePago32> FormaDePago { get; set; } = new();
    }

    public class FormaDePago32
    {
        [XmlElement] public string FormaPago { get; set; } = string.Empty;
        [XmlElement] public string MontoPago { get; set; } = string.Empty;
    }

    public class TablaTelefonoEmisor32
    {
        [XmlElement("TelefonoEmisor")]
        public List<string> TelefonoEmisor { get; set; } = new();
    }

    public class ImpuestosAdicionales32
    {
        [XmlElement("ImpuestoAdicional")]
        public List<ImpuestoAdicional32> ImpuestoAdicional { get; set; } = new();
    }

    public class ImpuestoAdicional32
    {
        [XmlElement] public string TipoImpuesto { get; set; } = string.Empty;
        [XmlElement] public string TasaImpuestoAdicional { get; set; } = string.Empty;
        [XmlElement] public string MontoImpuestoSelectivoConsumoEspecifico { get; set; } = string.Empty;
        [XmlElement] public string MontoImpuestoSelectivoConsumoAdvalorem { get; set; } = string.Empty;
        [XmlElement] public string OtrosImpuestosAdicionales { get; set; } = string.Empty;
    }

    public class OtraMoneda32
    {
        [XmlElement] public string TipoMoneda { get; set; } = string.Empty;
        [XmlElement] public string TipoCambio { get; set; } = string.Empty;
        [XmlElement] public string MontoGravadoTotalOtraMoneda { get; set; } = string.Empty;
        [XmlElement] public string MontoGravado1OtraMoneda { get; set; } = string.Empty;
        [XmlElement] public string MontoGravado2OtraMoneda { get; set; } = string.Empty;
        [XmlElement] public string MontoGravado3OtraMoneda { get; set; } = string.Empty;
        [XmlElement] public string MontoExentoOtraMoneda { get; set; } = string.Empty;
        [XmlElement] public string TotalITBISOtraMoneda { get; set; } = string.Empty;
        [XmlElement] public string TotalITBIS1OtraMoneda { get; set; } = string.Empty;
        [XmlElement] public string TotalITBIS2OtraMoneda { get; set; } = string.Empty;
        [XmlElement] public string TotalITBIS3OtraMoneda { get; set; } = string.Empty;
        [XmlElement] public string MontoImpuestoAdicionalOtraMoneda { get; set; } = string.Empty;
        [XmlElement] public ImpuestosAdicionalesOtraMoneda32? ImpuestosAdicionalesOtraMoneda { get; set; }
        [XmlElement] public string MontoTotalOtraMoneda { get; set; } = string.Empty;
    }

    public class ImpuestosAdicionalesOtraMoneda32
    {
        [XmlElement("ImpuestoAdicionalOtraMoneda")]
        public List<ImpuestoAdicionalOtraMoneda32> ImpuestoAdicionalOtraMoneda { get; set; } = new();
    }

    public class ImpuestoAdicionalOtraMoneda32
    {
        [XmlElement] public string TipoImpuestoOtraMoneda { get; set; } = string.Empty;
        [XmlElement] public string TasaImpuestoAdicionalOtraMoneda { get; set; } = string.Empty;
        [XmlElement] public string MontoImpuestoSelectivoConsumoEspecificoOtraMoneda { get; set; } = string.Empty;
        [XmlElement] public string MontoImpuestoSelectivoConsumoAdvaloremOtraMoneda { get; set; } = string.Empty;
        [XmlElement] public string OtrosImpuestosAdicionalesOtraMoneda { get; set; } = string.Empty;
    }

    public class InformacionesAdicionales32
    {
        [XmlElement] public string FechaEmbarque { get; set; } = string.Empty;
        [XmlElement] public string NumeroEmbarque { get; set; } = string.Empty;
        [XmlElement] public string NumeroContenedor { get; set; } = string.Empty;
        [XmlElement] public string NumeroReferencia { get; set; } = string.Empty;
        [XmlElement] public string PesoBruto { get; set; } = string.Empty;
        [XmlElement] public string PesoNeto { get; set; } = string.Empty;
        [XmlElement] public string UnidadPesoBruto { get; set; } = string.Empty;
        [XmlElement] public string UnidadPesoNeto { get; set; } = string.Empty;
        [XmlElement] public string CantidadBulto { get; set; } = string.Empty;
        [XmlElement] public string UnidadBulto { get; set; } = string.Empty;
        [XmlElement] public string VolumenBulto { get; set; } = string.Empty;
        [XmlElement] public string UnidadVolumen { get; set; } = string.Empty;
    }

    public class Transporte32
    {
        [XmlElement] public string Conductor { get; set; } = string.Empty;
        [XmlElement] public string DocumentoTransporte { get; set; } = string.Empty;
        [XmlElement] public string Ficha { get; set; } = string.Empty;
        [XmlElement] public string Placa { get; set; } = string.Empty;
        [XmlElement] public string RutaTransporte { get; set; } = string.Empty;
        [XmlElement] public string ZonaTransporte { get; set; } = string.Empty;
        [XmlElement] public string NumeroAlbaran { get; set; } = string.Empty;
    }

    public class TablaCodigosItem32
    {
        [XmlElement("CodigosItem")]
        public List<CodigosItem32> CodigosItem { get; set; } = new();
    }

    public class CodigosItem32
    {
        [XmlElement] public string TipoCodigo { get; set; } = string.Empty;
        [XmlElement] public string CodigoItem { get; set; } = string.Empty;
    }

    public class Mineria32
    {
        [XmlElement] public string PesoNetoKilogramo { get; set; } = string.Empty;
        [XmlElement] public string PesoNetoMineria { get; set; } = string.Empty;
        [XmlElement] public string TipoAfiliacion { get; set; } = string.Empty;
        [XmlElement] public string Liquidacion { get; set; } = string.Empty;
    }

    public class TablaSubcantidad32
    {
        [XmlElement("SubcantidadItem")]
        public List<SubcantidadItem32> SubcantidadItem { get; set; } = new();
    }

    public class SubcantidadItem32
    {
        [XmlElement] public string Subcantidad { get; set; } = string.Empty;
        [XmlElement] public string CodigoSubcantidad { get; set; } = string.Empty;
    }

    public class TablaSubDescuento32
    {
        [XmlElement("SubDescuento")]
        public List<SubDescuento32> SubDescuento { get; set; } = new();
    }

    public class SubDescuento32
    {
        [XmlElement] public string TipoSubDescuento { get; set; } = string.Empty;
        [XmlElement] public string SubDescuentoPorcentaje { get; set; } = string.Empty;
        [XmlElement] public string MontoSubDescuento { get; set; } = string.Empty;

        public bool ShouldSerializeTipoSubDescuento() => !string.IsNullOrEmpty(TipoSubDescuento);
        public bool ShouldSerializeSubDescuentoPorcentaje() => !string.IsNullOrEmpty(SubDescuentoPorcentaje);
        public bool ShouldSerializeMontoSubDescuento() => !string.IsNullOrEmpty(MontoSubDescuento);
    }

    public class TablaSubRecargo32
    {
        [XmlElement("SubRecargo")]
        public List<SubRecargo32> SubRecargo { get; set; } = new();
    }

    public class SubRecargo32
    {
        [XmlElement] public string TipoSubRecargo { get; set; } = string.Empty;
        [XmlElement] public string SubRecargoPorcentaje { get; set; } = string.Empty;
        [XmlElement] public string MontoSubRecargo { get; set; } = string.Empty;

        public bool ShouldSerializeTipoSubRecargo() => !string.IsNullOrEmpty(TipoSubRecargo);
        public bool ShouldSerializeSubRecargoPorcentaje() => !string.IsNullOrEmpty(SubRecargoPorcentaje);
        public bool ShouldSerializeMontoSubRecargo() => !string.IsNullOrEmpty(MontoSubRecargo);
    }

    public class TablaImpuestoAdicional32
    {
        [XmlElement("ImpuestoAdicional")]
        public List<ImpuestoAdicionalItem32> ImpuestoAdicional { get; set; } = new();
    }

    public class ImpuestoAdicionalItem32
    {
        [XmlElement] public string TipoImpuesto { get; set; } = string.Empty;
        [XmlElement] public string TasaImpuestoAdicional { get; set; } = string.Empty;
        [XmlElement] public string MontoImpuestoSelectivoConsumoEspecifico { get; set; } = string.Empty;
        [XmlElement] public string MontoImpuestoSelectivoConsumoAdvalorem { get; set; } = string.Empty;
        [XmlElement] public string OtrosImpuestosAdicionales { get; set; } = string.Empty;
    }
}
