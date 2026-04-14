using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace FacturacionDGII.Core.Models.ECF
{
    /// <summary>
    /// e-CF 31 - Factura de Crédito Fiscal Electrónica
    /// Basado en el XSD oficial de la DGII "e-CF 31 v.1.0.xsd"
    /// </summary>
    [XmlRoot("ECF")]
    public class Ecf31 : EcfBase
    {
        [XmlElement(Order = 0)]
        public Encabezado31 Encabezado { get; set; } = new();

        [XmlArray("DetallesItems", Order = 1)]
        [XmlArrayItem("Item")]
        public List<Item31> DetallesItems { get; set; } = new();

        [XmlElement(Order = 11)]
        public new string FechaHoraFirma { get; set; } = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
    }

    /// <summary>
    /// Encabezado específico para e-CF 31
    /// </summary>
    public class Encabezado31
    {
        [XmlElement(Order = 0)] public string Version { get; set; } = "1.0";
        [XmlElement(Order = 1)] public IdDoc31 IdDoc { get; set; } = new();
        [XmlElement(Order = 2)] public Emisor31 Emisor { get; set; } = new();
        [XmlElement(Order = 3)] public Comprador31 Comprador { get; set; } = new();
        [XmlElement(Order = 4)] public InformacionesAdicionales31? InformacionesAdicionales { get; set; }
        [XmlElement(Order = 5)] public Transporte31? Transporte { get; set; }
        [XmlElement(Order = 6)] public Totales31 Totales { get; set; } = new();
        [XmlElement(Order = 7)] public OtraMoneda31? OtraMoneda { get; set; }
    }

    /// <summary>
    /// Información del documento para e-CF 31
    /// </summary>
    public class IdDoc31
    {
        [XmlElement(Order = 0)] public string? TipoeCF { get; set; } = "31";
        [XmlElement(Order = 1)] public string? eNCF { get; set; }
        [XmlElement(Order = 2)] public string? FechaVencimientoSecuencia { get; set; }
        [XmlElement(Order = 3)] public string? IndicadorEnvioDiferido { get; set; }
        [XmlElement(Order = 4)] public string? IndicadorMontoGravado { get; set; }
        [XmlElement(Order = 5)] public string? IndicadorServicioTodoIncluido { get; set; }
        [XmlElement(Order = 6)] public string? TipoIngresos { get; set; }
        [XmlElement(Order = 7)] public string? TipoPago { get; set; }
        [XmlElement(Order = 8)] public string? FechaLimitePago { get; set; }
        [XmlElement(Order = 9)] public string? TerminoPago { get; set; }
        [XmlElement(Order = 10)] public TablaFormasPago31? TablaFormasPago { get; set; }
        [XmlElement(Order = 11)] public string? TipoCuentaPago { get; set; }
        [XmlElement(Order = 12)] public string? NumeroCuentaPago { get; set; }
        [XmlElement(Order = 13)] public string? BancoPago { get; set; }
        [XmlElement(Order = 14)] public string? FechaDesde { get; set; }
        [XmlElement(Order = 15)] public string? FechaHasta { get; set; }
        [XmlElement(Order = 16)] public string? TotalPaginas { get; set; }

        // ShouldSerialize methods
        public bool ShouldSerializeTipoeCF() => !string.IsNullOrEmpty(TipoeCF);
        public bool ShouldSerializeENCF() => !string.IsNullOrEmpty(eNCF);
        public bool ShouldSerializeFechaVencimientoSecuencia() => !string.IsNullOrEmpty(FechaVencimientoSecuencia);
        public bool ShouldSerializeIndicadorEnvioDiferido() => !string.IsNullOrEmpty(IndicadorEnvioDiferido);
        public bool ShouldSerializeIndicadorMontoGravado() => !string.IsNullOrEmpty(IndicadorMontoGravado);
        public bool ShouldSerializeIndicadorServicioTodoIncluido() => !string.IsNullOrEmpty(IndicadorServicioTodoIncluido);
        public bool ShouldSerializeTipoIngresos() => !string.IsNullOrEmpty(TipoIngresos);
        public bool ShouldSerializeTipoPago() => !string.IsNullOrEmpty(TipoPago);
        public bool ShouldSerializeFechaLimitePago() => !string.IsNullOrEmpty(FechaLimitePago);
        public bool ShouldSerializeTerminoPago() => !string.IsNullOrEmpty(TerminoPago);
        public bool ShouldSerializeTablaFormasPago() => TablaFormasPago != null && TablaFormasPago.FormaDePago.Count > 0;
        public bool ShouldSerializeTipoCuentaPago() => !string.IsNullOrEmpty(TipoCuentaPago);
        public bool ShouldSerializeNumeroCuentaPago() => !string.IsNullOrEmpty(NumeroCuentaPago);
        public bool ShouldSerializeBancoPago() => !string.IsNullOrEmpty(BancoPago);
        public bool ShouldSerializeFechaDesde() => !string.IsNullOrEmpty(FechaDesde);
        public bool ShouldSerializeFechaHasta() => !string.IsNullOrEmpty(FechaHasta);
        public bool ShouldSerializeTotalPaginas() => !string.IsNullOrEmpty(TotalPaginas);
    }

    /// <summary>
    /// Emisor para e-CF 31
    /// </summary>
    public class Emisor31
    {
        [XmlElement(Order = 0)] public string? RNCEmisor { get; set; }
        [XmlElement(Order = 1)] public string? RazonSocialEmisor { get; set; }
        [XmlElement(Order = 2)] public string? NombreComercial { get; set; }
        [XmlElement(Order = 3)] public string? Sucursal { get; set; }
        [XmlElement(Order = 4)] public string? DireccionEmisor { get; set; }
        [XmlElement(Order = 5)] public string? Municipio { get; set; }
        [XmlElement(Order = 6)] public string? Provincia { get; set; }
        [XmlElement(Order = 7)] public TablaTelefonoEmisor31? TablaTelefonoEmisor { get; set; }
        [XmlElement(Order = 8)] public string? CorreoEmisor { get; set; }
        [XmlElement(Order = 9)] public string? WebSite { get; set; }
        [XmlElement(Order = 10)] public string? ActividadEconomica { get; set; }
        [XmlElement(Order = 11)] public string? CodigoVendedor { get; set; }
        [XmlElement(Order = 12)] public string? NumeroFacturaInterna { get; set; }
        [XmlElement(Order = 13)] public string? NumeroPedidoInterno { get; set; }
        [XmlElement(Order = 14)] public string? ZonaVenta { get; set; }
        [XmlElement(Order = 15)] public string? RutaVenta { get; set; }
        [XmlElement(Order = 16)] public string? InformacionAdicionalEmisor { get; set; }
        [XmlElement(Order = 17)] public string? FechaEmision { get; set; }

        // ShouldSerialize methods
        public bool ShouldSerializeRNCEmisor() => !string.IsNullOrEmpty(RNCEmisor);
        public bool ShouldSerializeRazonSocialEmisor() => !string.IsNullOrEmpty(RazonSocialEmisor);
        public bool ShouldSerializeNombreComercial() => !string.IsNullOrEmpty(NombreComercial);
        public bool ShouldSerializeSucursal() => !string.IsNullOrEmpty(Sucursal);
        public bool ShouldSerializeDireccionEmisor() => !string.IsNullOrEmpty(DireccionEmisor);
        public bool ShouldSerializeMunicipio() => !string.IsNullOrEmpty(Municipio);
        public bool ShouldSerializeProvincia() => !string.IsNullOrEmpty(Provincia);
        public bool ShouldSerializeTablaTelefonoEmisor() => TablaTelefonoEmisor != null && TablaTelefonoEmisor.TelefonoEmisor.Count > 0;
        public bool ShouldSerializeCorreoEmisor() => !string.IsNullOrEmpty(CorreoEmisor);
        public bool ShouldSerializeWebSite() => !string.IsNullOrEmpty(WebSite);
        public bool ShouldSerializeActividadEconomica() => !string.IsNullOrEmpty(ActividadEconomica);
        public bool ShouldSerializeCodigoVendedor() => !string.IsNullOrEmpty(CodigoVendedor);
        public bool ShouldSerializeNumeroFacturaInterna() => !string.IsNullOrEmpty(NumeroFacturaInterna);
        public bool ShouldSerializeNumeroPedidoInterno() => !string.IsNullOrEmpty(NumeroPedidoInterno);
        public bool ShouldSerializeZonaVenta() => !string.IsNullOrEmpty(ZonaVenta);
        public bool ShouldSerializeRutaVenta() => !string.IsNullOrEmpty(RutaVenta);
        public bool ShouldSerializeInformacionAdicionalEmisor() => !string.IsNullOrEmpty(InformacionAdicionalEmisor);
        public bool ShouldSerializeFechaEmision() => !string.IsNullOrEmpty(FechaEmision);
    }

    /// <summary>
    /// Comprador para e-CF 31
    /// </summary>
    public class Comprador31
    {
        [XmlElement(Order = 0)] public string? RNCComprador { get; set; }
        [XmlElement(Order = 1)] public string? RazonSocialComprador { get; set; }
        [XmlElement(Order = 2)] public string? ContactoComprador { get; set; }
        [XmlElement(Order = 3)] public string? CorreoComprador { get; set; }
        [XmlElement(Order = 4)] public string? DireccionComprador { get; set; }
        [XmlElement(Order = 5)] public string? MunicipioComprador { get; set; }
        [XmlElement(Order = 6)] public string? ProvinciaComprador { get; set; }
        [XmlElement(Order = 7)] public string? FechaEntrega { get; set; }
        [XmlElement(Order = 8)] public string? ContactoEntrega { get; set; }
        [XmlElement(Order = 9)] public string? DireccionEntrega { get; set; }
        [XmlElement(Order = 10)] public string? TelefonoAdicional { get; set; }
        [XmlElement(Order = 11)] public string? FechaOrdenCompra { get; set; }
        [XmlElement(Order = 12)] public string? NumeroOrdenCompra { get; set; }
        [XmlElement(Order = 13)] public string? CodigoInternoComprador { get; set; }
        [XmlElement(Order = 14)] public string? ResponsablePago { get; set; }
        [XmlElement(Order = 15)] public string? InformacionAdicionalComprador { get; set; }

        // ShouldSerialize methods
        public bool ShouldSerializeRNCComprador() => !string.IsNullOrEmpty(RNCComprador);
        public bool ShouldSerializeRazonSocialComprador() => !string.IsNullOrEmpty(RazonSocialComprador);
        public bool ShouldSerializeContactoComprador() => !string.IsNullOrEmpty(ContactoComprador);
        public bool ShouldSerializeCorreoComprador() => !string.IsNullOrEmpty(CorreoComprador);
        public bool ShouldSerializeDireccionComprador() => !string.IsNullOrEmpty(DireccionComprador);
        public bool ShouldSerializeMunicipioComprador() => !string.IsNullOrEmpty(MunicipioComprador);
        public bool ShouldSerializeProvinciaComprador() => !string.IsNullOrEmpty(ProvinciaComprador);
        public bool ShouldSerializeFechaEntrega() => !string.IsNullOrEmpty(FechaEntrega);
        public bool ShouldSerializeContactoEntrega() => !string.IsNullOrEmpty(ContactoEntrega);
        public bool ShouldSerializeDireccionEntrega() => !string.IsNullOrEmpty(DireccionEntrega);
        public bool ShouldSerializeTelefonoAdicional() => !string.IsNullOrEmpty(TelefonoAdicional);
        public bool ShouldSerializeFechaOrdenCompra() => !string.IsNullOrEmpty(FechaOrdenCompra);
        public bool ShouldSerializeNumeroOrdenCompra() => !string.IsNullOrEmpty(NumeroOrdenCompra);
        public bool ShouldSerializeCodigoInternoComprador() => !string.IsNullOrEmpty(CodigoInternoComprador);
        public bool ShouldSerializeResponsablePago() => !string.IsNullOrEmpty(ResponsablePago);
        public bool ShouldSerializeInformacionAdicionalComprador() => !string.IsNullOrEmpty(InformacionAdicionalComprador);
    }

    /// <summary>
    /// Totales para e-CF 31
    /// </summary>
    public class Totales31
    {
        [XmlElement(Order = 0)] public string? MontoGravadoTotal { get; set; }
        [XmlElement(Order = 1)] public string? MontoGravadoI1 { get; set; }
        [XmlElement(Order = 2)] public string? MontoGravadoI2 { get; set; }
        [XmlElement(Order = 3)] public string? MontoGravadoI3 { get; set; }
        [XmlElement(Order = 4)] public string? MontoExento { get; set; }
        [XmlElement(Order = 5)] public string? ITBIS1 { get; set; }
        [XmlElement(Order = 6)] public string? ITBIS2 { get; set; }
        [XmlElement(Order = 7)] public string? ITBIS3 { get; set; }
        [XmlElement(Order = 8)] public string? TotalITBIS { get; set; }
        [XmlElement(Order = 9)] public string? TotalITBIS1 { get; set; }
        [XmlElement(Order = 10)] public string? TotalITBIS2 { get; set; }
        [XmlElement(Order = 11)] public string? TotalITBIS3 { get; set; }
        [XmlElement(Order = 12)] public string? MontoImpuestoAdicional { get; set; }
        [XmlElement(Order = 13)] public ImpuestosAdicionales31? ImpuestosAdicionales { get; set; }
        [XmlElement(Order = 14)] public string? MontoTotal { get; set; }
        [XmlElement(Order = 15)] public string? MontoNoFacturable { get; set; }
        [XmlElement(Order = 16)] public string? MontoPeriodo { get; set; }
        [XmlElement(Order = 17)] public string? SaldoAnterior { get; set; }
        [XmlElement(Order = 18)] public string? MontoAvancePago { get; set; }
        [XmlElement(Order = 19)] public string? ValorPagar { get; set; }
        [XmlElement(Order = 20)] public string? TotalITBISRetenido { get; set; }
        [XmlElement(Order = 21)] public string? TotalISRRetencion { get; set; }
        [XmlElement(Order = 22)] public string? TotalITBISPercepcion { get; set; }
        [XmlElement(Order = 23)] public string? TotalISRPercepcion { get; set; }

        // ShouldSerialize methods to omit empty elements
        public bool ShouldSerializeMontoGravadoTotal() => !string.IsNullOrEmpty(MontoGravadoTotal);
        public bool ShouldSerializeMontoGravadoI1() => !string.IsNullOrEmpty(MontoGravadoI1);
        public bool ShouldSerializeMontoGravadoI2() => !string.IsNullOrEmpty(MontoGravadoI2);
        public bool ShouldSerializeMontoGravadoI3() => !string.IsNullOrEmpty(MontoGravadoI3);
        public bool ShouldSerializeMontoExento() => !string.IsNullOrEmpty(MontoExento);
        public bool ShouldSerializeITBIS1() => !string.IsNullOrEmpty(ITBIS1);
        public bool ShouldSerializeITBIS2() => !string.IsNullOrEmpty(ITBIS2);
        public bool ShouldSerializeITBIS3() => !string.IsNullOrEmpty(ITBIS3);
        public bool ShouldSerializeTotalITBIS() => ShouldSerializeMoney(TotalITBIS);
        public bool ShouldSerializeTotalITBIS1() => ShouldSerializeMoney(TotalITBIS1);
        public bool ShouldSerializeTotalITBIS2() => ShouldSerializeMoney(TotalITBIS2);
        public bool ShouldSerializeTotalITBIS3() => ShouldSerializeMoney(TotalITBIS3);
        public bool ShouldSerializeMontoImpuestoAdicional() => !string.IsNullOrEmpty(MontoImpuestoAdicional);
        public bool ShouldSerializeImpuestosAdicionales() => ImpuestosAdicionales != null;
        public bool ShouldSerializeMontoTotal() => !string.IsNullOrEmpty(MontoTotal);
        public bool ShouldSerializeMontoNoFacturable() => !string.IsNullOrEmpty(MontoNoFacturable);
        public bool ShouldSerializeMontoPeriodo() => !string.IsNullOrEmpty(MontoPeriodo);
        public bool ShouldSerializeSaldoAnterior() => !string.IsNullOrEmpty(SaldoAnterior);
        public bool ShouldSerializeMontoAvancePago() => !string.IsNullOrEmpty(MontoAvancePago);
        public bool ShouldSerializeValorPagar() => !string.IsNullOrEmpty(ValorPagar);
        public bool ShouldSerializeTotalITBISRetenido() => ShouldSerializeMoney(TotalITBISRetenido);
        public bool ShouldSerializeTotalISRRetencion() => ShouldSerializeMoney(TotalISRRetencion);
        public bool ShouldSerializeTotalITBISPercepcion() => ShouldSerializeMoney(TotalITBISPercepcion);
        public bool ShouldSerializeTotalISRPercepcion() => ShouldSerializeMoney(TotalISRPercepcion);

        private static bool ShouldSerializeMoney(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            return value != "0" &&
                   value != "0.0" &&
                   value != "0.00" &&
                   value != "0.000" &&
                   value != "0.0000";
        }
    }

    /// <summary>
    /// Item para e-CF 31
    /// </summary>
    public class Item31
    {
        [XmlElement(Order = 0)] public int NumeroLinea { get; set; }
        [XmlElement(Order = 1)] public TablaCodigosItem31? TablaCodigosItem { get; set; }
        [XmlElement(Order = 2)] public string? IndicadorFacturacion { get; set; }
        [XmlElement(Order = 3)] public Retencion31? Retencion { get; set; }
        [XmlElement(Order = 4)] public string? NombreItem { get; set; }
        [XmlElement(Order = 5)] public string? IndicadorBienoServicio { get; set; }
        [XmlElement(Order = 6)] public string? DescripcionItem { get; set; }
        [XmlElement(Order = 7)] public string? CantidadItem { get; set; }
        [XmlElement(Order = 8)] public string? UnidadMedida { get; set; }
        [XmlElement(Order = 9)] public string? CantidadReferencia { get; set; }
        [XmlElement(Order = 10)] public string? UnidadReferencia { get; set; }
        [XmlElement(Order = 11)] public TablaSubcantidad31? TablaSubcantidad { get; set; }
        [XmlElement(Order = 12)] public string? GradosAlcohol { get; set; }
        [XmlElement(Order = 13)] public string? PrecioUnitarioReferencia { get; set; }
        [XmlElement(Order = 14)] public string? FechaElaboracion { get; set; }
        [XmlElement(Order = 15)] public string? FechaVencimientoItem { get; set; }
        [XmlElement(Order = 16)] public string? PrecioUnitarioItem { get; set; }
        [XmlElement(Order = 17)] public string? DescuentoMonto { get; set; }
        [XmlElement(Order = 18)] public TablaSubDescuento31? TablaSubDescuento { get; set; }
        [XmlElement(Order = 19)] public string? RecargoMonto { get; set; }
        [XmlElement(Order = 20)] public TablaSubRecargo31? TablaSubRecargo { get; set; }
        [XmlElement(Order = 21)] public TablaImpuestoAdicional31? TablaImpuestoAdicional { get; set; }
        [XmlElement(Order = 22)] public string? MontoItem { get; set; }

        // ShouldSerialize methods to omit empty elements
        public bool ShouldSerializeTablaCodigosItem() => TablaCodigosItem != null && TablaCodigosItem.CodigosItem.Count > 0;
        public bool ShouldSerializeRetencion() => Retencion != null;
        public bool ShouldSerializeNombreItem() => !string.IsNullOrEmpty(NombreItem);
        public bool ShouldSerializeIndicadorBienoServicio() => !string.IsNullOrEmpty(IndicadorBienoServicio);
        public bool ShouldSerializeDescripcionItem() => !string.IsNullOrEmpty(DescripcionItem);
        public bool ShouldSerializeCantidadItem() => !string.IsNullOrEmpty(CantidadItem);
        public bool ShouldSerializeUnidadMedida() => !string.IsNullOrEmpty(UnidadMedida);
        public bool ShouldSerializeCantidadReferencia() => !string.IsNullOrEmpty(CantidadReferencia);
        public bool ShouldSerializeUnidadReferencia() => !string.IsNullOrEmpty(UnidadReferencia);
        public bool ShouldSerializeTablaSubcantidad() => TablaSubcantidad != null && TablaSubcantidad.SubcantidadItem.Count > 0;
        public bool ShouldSerializeGradosAlcohol() => !string.IsNullOrEmpty(GradosAlcohol);
        public bool ShouldSerializePrecioUnitarioReferencia() => !string.IsNullOrEmpty(PrecioUnitarioReferencia);
        public bool ShouldSerializeFechaElaboracion() => !string.IsNullOrEmpty(FechaElaboracion);
        public bool ShouldSerializeFechaVencimientoItem() => !string.IsNullOrEmpty(FechaVencimientoItem);
        public bool ShouldSerializePrecioUnitarioItem() => !string.IsNullOrEmpty(PrecioUnitarioItem);
        public bool ShouldSerializeDescuentoMonto() => !string.IsNullOrEmpty(DescuentoMonto);
        public bool ShouldSerializeTablaSubDescuento() => TablaSubDescuento != null && TablaSubDescuento.SubDescuento.Count > 0;
        public bool ShouldSerializeRecargoMonto() => !string.IsNullOrEmpty(RecargoMonto);
        public bool ShouldSerializeTablaSubRecargo() => TablaSubRecargo != null && TablaSubRecargo.SubRecargo.Count > 0;
        public bool ShouldSerializeTablaImpuestoAdicional() => TablaImpuestoAdicional != null && TablaImpuestoAdicional.ImpuestoAdicional.Count > 0;
        public bool ShouldSerializeMontoItem() => !string.IsNullOrEmpty(MontoItem);
    }

    // Clases auxiliares para e-CF 31
    public class TablaFormasPago31
    {
        [XmlElement("FormaDePago")]
        public List<FormaDePago31> FormaDePago { get; set; } = new();
    }

    public class FormaDePago31
    {
        [XmlElement] public string FormaPago { get; set; } = string.Empty;
        [XmlElement] public string MontoPago { get; set; } = string.Empty;
    }

    public class TablaTelefonoEmisor31
    {
        [XmlElement("TelefonoEmisor")]
        public List<string> TelefonoEmisor { get; set; } = new();
    }

    public class ImpuestosAdicionales31
    {
        [XmlElement("ImpuestoAdicional")]
        public List<ImpuestoAdicional31> ImpuestoAdicional { get; set; } = new();
    }

    public class ImpuestoAdicional31
    {
        [XmlElement] public string TipoImpuesto { get; set; } = string.Empty;
        [XmlElement] public string TasaImpuestoAdicional { get; set; } = string.Empty;
        [XmlElement] public string MontoImpuestoSelectivoConsumoEspecifico { get; set; } = string.Empty;
        [XmlElement] public string MontoImpuestoSelectivoConsumoAdvalorem { get; set; } = string.Empty;
        [XmlElement] public string OtrosImpuestosAdicionales { get; set; } = string.Empty;
    }

    public class OtraMoneda31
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
        [XmlElement] public ImpuestosAdicionalesOtraMoneda31? ImpuestosAdicionalesOtraMoneda { get; set; }
        [XmlElement] public string MontoTotalOtraMoneda { get; set; } = string.Empty;
    }

    public class ImpuestosAdicionalesOtraMoneda31
    {
        [XmlElement("ImpuestoAdicionalOtraMoneda")]
        public List<ImpuestoAdicionalOtraMoneda31> ImpuestoAdicionalOtraMoneda { get; set; } = new();
    }

    public class ImpuestoAdicionalOtraMoneda31
    {
        [XmlElement] public string TipoImpuestoOtraMoneda { get; set; } = string.Empty;
        [XmlElement] public string TasaImpuestoAdicionalOtraMoneda { get; set; } = string.Empty;
        [XmlElement] public string MontoImpuestoSelectivoConsumoEspecificoOtraMoneda { get; set; } = string.Empty;
        [XmlElement] public string MontoImpuestoSelectivoConsumoAdvaloremOtraMoneda { get; set; } = string.Empty;
        [XmlElement] public string OtrosImpuestosAdicionalesOtraMoneda { get; set; } = string.Empty;
    }

    public class InformacionesAdicionales31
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

    public class Transporte31
    {
        [XmlElement] public string Conductor { get; set; } = string.Empty;
        [XmlElement] public string DocumentoTransporte { get; set; } = string.Empty;
        [XmlElement] public string Ficha { get; set; } = string.Empty;
        [XmlElement] public string Placa { get; set; } = string.Empty;
        [XmlElement] public string RutaTransporte { get; set; } = string.Empty;
        [XmlElement] public string ZonaTransporte { get; set; } = string.Empty;
        [XmlElement] public string NumeroAlbaran { get; set; } = string.Empty;
    }

    public class TablaCodigosItem31
    {
        [XmlElement("CodigosItem")]
        public List<CodigosItem31> CodigosItem { get; set; } = new();
    }

    public class CodigosItem31
    {
        [XmlElement] public string TipoCodigo { get; set; } = string.Empty;
        [XmlElement] public string CodigoItem { get; set; } = string.Empty;
    }

    public class Retencion31
    {
        [XmlElement] public string IndicadorAgenteRetencionoPercepcion { get; set; } = string.Empty;
        [XmlElement] public string MontoITBISRetenido { get; set; } = string.Empty;
        [XmlElement] public string MontoISRRetenido { get; set; } = string.Empty;
    }

    public class TablaSubcantidad31
    {
        [XmlElement("SubcantidadItem")]
        public List<SubcantidadItem31> SubcantidadItem { get; set; } = new();
    }

    public class SubcantidadItem31
    {
        [XmlElement] public string Subcantidad { get; set; } = string.Empty;
        [XmlElement] public string CodigoSubcantidad { get; set; } = string.Empty;
    }

    public class TablaSubDescuento31
    {
        [XmlElement("SubDescuento")]
        public List<SubDescuento31> SubDescuento { get; set; } = new();
    }

    public class SubDescuento31
    {
        [XmlElement] public string TipoSubDescuento { get; set; } = string.Empty;
        [XmlElement] public string SubDescuentoPorcentaje { get; set; } = string.Empty;
        [XmlElement] public string MontoSubDescuento { get; set; } = string.Empty;

        public bool ShouldSerializeTipoSubDescuento() => !string.IsNullOrEmpty(TipoSubDescuento);
        public bool ShouldSerializeSubDescuentoPorcentaje() => !string.IsNullOrEmpty(SubDescuentoPorcentaje);
        public bool ShouldSerializeMontoSubDescuento() => !string.IsNullOrEmpty(MontoSubDescuento);
    }

    public class TablaSubRecargo31
    {
        [XmlElement("SubRecargo")]
        public List<SubRecargo31> SubRecargo { get; set; } = new();
    }

    public class SubRecargo31
    {
        [XmlElement] public string TipoSubRecargo { get; set; } = string.Empty;
        [XmlElement] public string SubRecargoPorcentaje { get; set; } = string.Empty;
        [XmlElement] public string MontoSubRecargo { get; set; } = string.Empty;

        public bool ShouldSerializeTipoSubRecargo() => !string.IsNullOrEmpty(TipoSubRecargo);
        public bool ShouldSerializeSubRecargoPorcentaje() => !string.IsNullOrEmpty(SubRecargoPorcentaje);
        public bool ShouldSerializeMontoSubRecargo() => !string.IsNullOrEmpty(MontoSubRecargo);
    }

    public class TablaImpuestoAdicional31
    {
        [XmlElement("ImpuestoAdicional")]
        public List<ImpuestoAdicionalItem31> ImpuestoAdicional { get; set; } = new();
    }

    public class ImpuestoAdicionalItem31
    {
        [XmlElement] public string TipoImpuesto { get; set; } = string.Empty;
        [XmlElement] public string TasaImpuestoAdicional { get; set; } = string.Empty;
        [XmlElement] public string MontoImpuestoSelectivoConsumoEspecifico { get; set; } = string.Empty;
        [XmlElement] public string MontoImpuestoSelectivoConsumoAdvalorem { get; set; } = string.Empty;
        [XmlElement] public string OtrosImpuestosAdicionales { get; set; } = string.Empty;
    }
}
