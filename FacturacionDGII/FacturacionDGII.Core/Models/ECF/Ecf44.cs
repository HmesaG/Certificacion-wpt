using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace FacturacionDGII.Core.Models.ECF
{
    /// <summary>
    /// e-CF 44 - Regimenes Especiales Electronico
    /// </summary>
    [XmlRoot("ECF")]
    public class Ecf44 : EcfBase
    {
        [XmlElement(Order = 0)]
        public Encabezado44 Encabezado { get; set; } = new();

        [XmlArray("DetallesItems", Order = 1)]
        [XmlArrayItem("Item")]
        public List<Item44> DetallesItems { get; set; } = new();
    }

    public class Encabezado44
    {
        [XmlElement(Order = 0)] public string Version { get; set; } = "1.0";
        [XmlElement(Order = 1)] public IdDoc44 IdDoc { get; set; } = new();
        [XmlElement(Order = 2)] public Emisor44 Emisor { get; set; } = new();
        [XmlElement(Order = 3)] public Comprador44 Comprador { get; set; } = new();
        [XmlElement(Order = 4)] public InformacionesAdicionales44? InformacionesAdicionales { get; set; }
        [XmlElement(Order = 5)] public Transporte44? Transporte { get; set; }
        [XmlElement(Order = 6)] public Totales44 Totales { get; set; } = new();
        [XmlElement(Order = 7)] public OtraMoneda44? OtraMoneda { get; set; }
    }

    public class IdDoc44
    {
        [XmlElement(Order = 0)] public string TipoeCF { get; set; } = "44";
        [XmlElement(Order = 1)] public string eNCF { get; set; } = string.Empty;
        [XmlElement(Order = 2)] public string FechaVencimientoSecuencia { get; set; } = string.Empty;
        [XmlElement(Order = 3)] public string? IndicadorEnvioDiferido { get; set; }
        [XmlElement(Order = 4)] public string? IndicadorServicioTodoIncluido { get; set; }
        [XmlElement(Order = 5)] public string TipoIngresos { get; set; } = "01";
        [XmlElement(Order = 6)] public string TipoPago { get; set; } = "1";
        [XmlElement(Order = 7)] public string? FechaLimitePago { get; set; }
        [XmlElement(Order = 8)] public string? TerminoPago { get; set; }
        [XmlElement(Order = 9)] public TablaFormasPago44? TablaFormasPago { get; set; }
        [XmlElement(Order = 10)] public string? TipoCuentaPago { get; set; }
        [XmlElement(Order = 11)] public string? NumeroCuentaPago { get; set; }
        [XmlElement(Order = 12)] public string? BancoPago { get; set; }
        [XmlElement(Order = 13)] public string? FechaDesde { get; set; }
        [XmlElement(Order = 14)] public string? FechaHasta { get; set; }
        [XmlElement(Order = 15)] public string? TotalPaginas { get; set; }

        public bool ShouldSerializeIndicadorEnvioDiferido() => !string.IsNullOrWhiteSpace(IndicadorEnvioDiferido);
        public bool ShouldSerializeIndicadorServicioTodoIncluido() => !string.IsNullOrWhiteSpace(IndicadorServicioTodoIncluido);
        public bool ShouldSerializeFechaLimitePago() => !string.IsNullOrWhiteSpace(FechaLimitePago);
        public bool ShouldSerializeTerminoPago() => !string.IsNullOrWhiteSpace(TerminoPago);
        public bool ShouldSerializeTablaFormasPago() => TablaFormasPago != null && TablaFormasPago.FormaDePago.Count > 0;
        public bool ShouldSerializeTipoCuentaPago() => !string.IsNullOrWhiteSpace(TipoCuentaPago);
        public bool ShouldSerializeNumeroCuentaPago() => !string.IsNullOrWhiteSpace(NumeroCuentaPago);
        public bool ShouldSerializeBancoPago() => !string.IsNullOrWhiteSpace(BancoPago);
        public bool ShouldSerializeFechaDesde() => !string.IsNullOrWhiteSpace(FechaDesde);
        public bool ShouldSerializeFechaHasta() => !string.IsNullOrWhiteSpace(FechaHasta);
        public bool ShouldSerializeTotalPaginas() => !string.IsNullOrWhiteSpace(TotalPaginas);
    }

    public class Emisor44
    {
        [XmlElement(Order = 0)] public string RNCEmisor { get; set; } = string.Empty;
        [XmlElement(Order = 1)] public string RazonSocialEmisor { get; set; } = "DOCUMENTOS ELECTRONICOS DE 02";
        [XmlElement(Order = 2)] public string? NombreComercial { get; set; } = "DOCUMENTOS ELECTRONICOS DE 02";
        [XmlElement(Order = 3)] public string? Sucursal { get; set; }
        [XmlElement(Order = 4)] public string DireccionEmisor { get; set; } = "AVE. ISABEL AGUIAR NO. 269, ZONA INDUSTRIAL DE HERRERA";
        [XmlElement(Order = 5)] public string? Municipio { get; set; } = "010100";
        [XmlElement(Order = 6)] public string? Provincia { get; set; } = "010000";
        [XmlElement(Order = 7)] public TablaTelefonoEmisor44? TablaTelefonoEmisor { get; set; }
        [XmlElement(Order = 8)] public string? CorreoEmisor { get; set; }
        [XmlElement(Order = 9)] public string? WebSite { get; set; } = "www.facturaelectronica.com";
        [XmlElement(Order = 10)] public string? ActividadEconomica { get; set; }
        [XmlElement(Order = 11)] public string? CodigoVendedor { get; set; }
        [XmlElement(Order = 12)] public string? NumeroFacturaInterna { get; set; }
        [XmlElement(Order = 13)] public string? NumeroPedidoInterno { get; set; }
        [XmlElement(Order = 14)] public string? ZonaVenta { get; set; }
        [XmlElement(Order = 15)] public string? RutaVenta { get; set; }
        [XmlElement(Order = 16)] public string? InformacionAdicionalEmisor { get; set; }
        [XmlElement(Order = 17)] public string FechaEmision { get; set; } = string.Empty;

        public bool ShouldSerializeNombreComercial() => !string.IsNullOrWhiteSpace(NombreComercial);
        public bool ShouldSerializeSucursal() => !string.IsNullOrWhiteSpace(Sucursal);
        public bool ShouldSerializeMunicipio() => !string.IsNullOrWhiteSpace(Municipio);
        public bool ShouldSerializeProvincia() => !string.IsNullOrWhiteSpace(Provincia);
        public bool ShouldSerializeTablaTelefonoEmisor() => TablaTelefonoEmisor != null && TablaTelefonoEmisor.TelefonoEmisor.Count > 0;
        public bool ShouldSerializeCorreoEmisor() => !string.IsNullOrWhiteSpace(CorreoEmisor);
        public bool ShouldSerializeWebSite() => !string.IsNullOrWhiteSpace(WebSite);
        public bool ShouldSerializeActividadEconomica() => !string.IsNullOrWhiteSpace(ActividadEconomica);
        public bool ShouldSerializeCodigoVendedor() => !string.IsNullOrWhiteSpace(CodigoVendedor);
        public bool ShouldSerializeNumeroFacturaInterna() => !string.IsNullOrWhiteSpace(NumeroFacturaInterna);
        public bool ShouldSerializeNumeroPedidoInterno() => !string.IsNullOrWhiteSpace(NumeroPedidoInterno);
        public bool ShouldSerializeZonaVenta() => !string.IsNullOrWhiteSpace(ZonaVenta);
        public bool ShouldSerializeRutaVenta() => !string.IsNullOrWhiteSpace(RutaVenta);
        public bool ShouldSerializeInformacionAdicionalEmisor() => !string.IsNullOrWhiteSpace(InformacionAdicionalEmisor);
    }

    public class Comprador44
    {
        [XmlElement(Order = 0)] public string? RNCComprador { get; set; }
        [XmlElement(Order = 1)] public string? IdentificadorExtranjero { get; set; }
        [XmlElement(Order = 2)] public string RazonSocialComprador { get; set; } = string.Empty;
        [XmlElement(Order = 3)] public string? ContactoComprador { get; set; }
        [XmlElement(Order = 4)] public string? CorreoComprador { get; set; }
        [XmlElement(Order = 5)] public string? DireccionComprador { get; set; }
        [XmlElement(Order = 6)] public string? MunicipioComprador { get; set; }
        [XmlElement(Order = 7)] public string? ProvinciaComprador { get; set; }
        [XmlElement(Order = 8)] public string? FechaEntrega { get; set; }
        [XmlElement(Order = 9)] public string? ContactoEntrega { get; set; }
        [XmlElement(Order = 10)] public string? DireccionEntrega { get; set; }
        [XmlElement(Order = 11)] public string? TelefonoAdicional { get; set; }
        [XmlElement(Order = 12)] public string? FechaOrdenCompra { get; set; }
        [XmlElement(Order = 13)] public string? NumeroOrdenCompra { get; set; }
        [XmlElement(Order = 14)] public string? CodigoInternoComprador { get; set; }
        [XmlElement(Order = 15)] public string? ResponsablePago { get; set; }
        [XmlElement(Order = 16)] public string? InformacionAdicionalComprador { get; set; }

        public bool ShouldSerializeRNCComprador() => !string.IsNullOrWhiteSpace(RNCComprador);
        public bool ShouldSerializeIdentificadorExtranjero() => !string.IsNullOrWhiteSpace(IdentificadorExtranjero);
        public bool ShouldSerializeRazonSocialComprador() => !string.IsNullOrWhiteSpace(RazonSocialComprador);
        public bool ShouldSerializeContactoComprador() => !string.IsNullOrWhiteSpace(ContactoComprador);
        public bool ShouldSerializeCorreoComprador() => !string.IsNullOrWhiteSpace(CorreoComprador);
        public bool ShouldSerializeDireccionComprador() => !string.IsNullOrWhiteSpace(DireccionComprador);
        public bool ShouldSerializeMunicipioComprador() => !string.IsNullOrWhiteSpace(MunicipioComprador);
        public bool ShouldSerializeProvinciaComprador() => !string.IsNullOrWhiteSpace(ProvinciaComprador);
        public bool ShouldSerializeFechaEntrega() => !string.IsNullOrWhiteSpace(FechaEntrega);
        public bool ShouldSerializeContactoEntrega() => !string.IsNullOrWhiteSpace(ContactoEntrega);
        public bool ShouldSerializeDireccionEntrega() => !string.IsNullOrWhiteSpace(DireccionEntrega);
        public bool ShouldSerializeTelefonoAdicional() => !string.IsNullOrWhiteSpace(TelefonoAdicional);
        public bool ShouldSerializeFechaOrdenCompra() => !string.IsNullOrWhiteSpace(FechaOrdenCompra);
        public bool ShouldSerializeNumeroOrdenCompra() => !string.IsNullOrWhiteSpace(NumeroOrdenCompra);
        public bool ShouldSerializeCodigoInternoComprador() => !string.IsNullOrWhiteSpace(CodigoInternoComprador);
        public bool ShouldSerializeResponsablePago() => !string.IsNullOrWhiteSpace(ResponsablePago);
        public bool ShouldSerializeInformacionAdicionalComprador() => !string.IsNullOrWhiteSpace(InformacionAdicionalComprador);
    }

    public class InformacionesAdicionales44
    {
        [XmlElement(Order = 0)] public string? FechaEmbarque { get; set; }
        [XmlElement(Order = 1)] public string? NumeroEmbarque { get; set; }
        [XmlElement(Order = 2)] public string? NumeroContenedor { get; set; }
        [XmlElement(Order = 3)] public string? NumeroReferencia { get; set; }
        [XmlElement(Order = 4)] public string? PesoBruto { get; set; }
        [XmlElement(Order = 5)] public string? PesoNeto { get; set; }
        [XmlElement(Order = 6)] public string? UnidadPesoBruto { get; set; }
        [XmlElement(Order = 7)] public string? UnidadPesoNeto { get; set; }
        [XmlElement(Order = 8)] public string? CantidadBulto { get; set; }
        [XmlElement(Order = 9)] public string? UnidadBulto { get; set; }
        [XmlElement(Order = 10)] public string? VolumenBulto { get; set; }
        [XmlElement(Order = 11)] public string? UnidadVolumen { get; set; }

        public bool ShouldSerializeFechaEmbarque() => !string.IsNullOrWhiteSpace(FechaEmbarque);
        public bool ShouldSerializeNumeroEmbarque() => !string.IsNullOrWhiteSpace(NumeroEmbarque);
        public bool ShouldSerializeNumeroContenedor() => !string.IsNullOrWhiteSpace(NumeroContenedor);
        public bool ShouldSerializeNumeroReferencia() => !string.IsNullOrWhiteSpace(NumeroReferencia);
        public bool ShouldSerializePesoBruto() => !string.IsNullOrWhiteSpace(PesoBruto);
        public bool ShouldSerializePesoNeto() => !string.IsNullOrWhiteSpace(PesoNeto);
        public bool ShouldSerializeUnidadPesoBruto() => !string.IsNullOrWhiteSpace(UnidadPesoBruto);
        public bool ShouldSerializeUnidadPesoNeto() => !string.IsNullOrWhiteSpace(UnidadPesoNeto);
        public bool ShouldSerializeCantidadBulto() => !string.IsNullOrWhiteSpace(CantidadBulto);
        public bool ShouldSerializeUnidadBulto() => !string.IsNullOrWhiteSpace(UnidadBulto);
        public bool ShouldSerializeVolumenBulto() => !string.IsNullOrWhiteSpace(VolumenBulto);
        public bool ShouldSerializeUnidadVolumen() => !string.IsNullOrWhiteSpace(UnidadVolumen);
    }

    public class Transporte44
    {
        [XmlElement(Order = 0)] public string? Conductor { get; set; }
        [XmlElement(Order = 1)] public string? DocumentoTransporte { get; set; }
        [XmlElement(Order = 2)] public string? Ficha { get; set; }
        [XmlElement(Order = 3)] public string? Placa { get; set; }
        [XmlElement(Order = 4)] public string? RutaTransporte { get; set; }
        [XmlElement(Order = 5)] public string? ZonaTransporte { get; set; }
        [XmlElement(Order = 6)] public string? NumeroAlbaran { get; set; }

        public bool ShouldSerializeConductor() => !string.IsNullOrWhiteSpace(Conductor);
        public bool ShouldSerializeDocumentoTransporte() => !string.IsNullOrWhiteSpace(DocumentoTransporte);
        public bool ShouldSerializeFicha() => !string.IsNullOrWhiteSpace(Ficha);
        public bool ShouldSerializePlaca() => !string.IsNullOrWhiteSpace(Placa);
        public bool ShouldSerializeRutaTransporte() => !string.IsNullOrWhiteSpace(RutaTransporte);
        public bool ShouldSerializeZonaTransporte() => !string.IsNullOrWhiteSpace(ZonaTransporte);
        public bool ShouldSerializeNumeroAlbaran() => !string.IsNullOrWhiteSpace(NumeroAlbaran);
    }

    public class Totales44
    {
        [XmlElement(Order = 0)] public string? MontoExento { get; set; }
        [XmlElement(Order = 1)] public string? MontoImpuestoAdicional { get; set; }
        [XmlElement(Order = 2)] public string MontoTotal { get; set; } = string.Empty;
        [XmlElement(Order = 3)] public string? MontoNoFacturable { get; set; }
        [XmlElement(Order = 4)] public string? MontoPeriodo { get; set; }
        [XmlElement(Order = 5)] public string? SaldoAnterior { get; set; }
        [XmlElement(Order = 6)] public string? MontoAvancePago { get; set; }
        [XmlElement(Order = 7)] public string? ValorPagar { get; set; }

        public bool ShouldSerializeMontoExento() => !string.IsNullOrWhiteSpace(MontoExento);
        public bool ShouldSerializeMontoImpuestoAdicional() => !string.IsNullOrWhiteSpace(MontoImpuestoAdicional);
        public bool ShouldSerializeMontoNoFacturable() => !string.IsNullOrWhiteSpace(MontoNoFacturable);
        public bool ShouldSerializeMontoPeriodo() => !string.IsNullOrWhiteSpace(MontoPeriodo);
        public bool ShouldSerializeSaldoAnterior() => !string.IsNullOrWhiteSpace(SaldoAnterior);
        public bool ShouldSerializeMontoAvancePago() => !string.IsNullOrWhiteSpace(MontoAvancePago);
        public bool ShouldSerializeValorPagar() => !string.IsNullOrWhiteSpace(ValorPagar);
    }

    public class Item44
    {
        [XmlElement(Order = 0)] public int NumeroLinea { get; set; }
        [XmlElement(Order = 1)] public TablaCodigosItem44? TablaCodigosItem { get; set; }
        [XmlElement(Order = 2)] public string? IndicadorFacturacion { get; set; }
        [XmlElement(Order = 3)] public string NombreItem { get; set; } = string.Empty;
        [XmlElement(Order = 4)] public string IndicadorBienoServicio { get; set; } = "2";
        [XmlElement(Order = 5)] public string? DescripcionItem { get; set; }
        [XmlElement(Order = 6)] public string CantidadItem { get; set; } = string.Empty;
        [XmlElement(Order = 7)] public string? UnidadMedida { get; set; } = "43";
        [XmlElement(Order = 8)] public string? FechaElaboracion { get; set; }
        [XmlElement(Order = 9)] public string? FechaVencimientoItem { get; set; }
        [XmlElement(Order = 10)] public string PrecioUnitarioItem { get; set; } = string.Empty;
        [XmlElement(Order = 11)] public string? DescuentoMonto { get; set; }
        [XmlElement(Order = 12)] public TablaSubDescuento44? TablaSubDescuento { get; set; }
        [XmlElement(Order = 13)] public string? RecargoMonto { get; set; }
        [XmlElement(Order = 14)] public TablaSubRecargo44? TablaSubRecargo { get; set; }
        [XmlElement(Order = 15)] public OtraMonedaDetalle44? OtraMonedaDetalle { get; set; }
        [XmlElement(Order = 16)] public string MontoItem { get; set; } = string.Empty;

        public bool ShouldSerializeTablaCodigosItem() => TablaCodigosItem != null && TablaCodigosItem.CodigosItem.Count > 0;
        public bool ShouldSerializeIndicadorFacturacion() => !string.IsNullOrWhiteSpace(IndicadorFacturacion);
        public bool ShouldSerializeNombreItem() => !string.IsNullOrWhiteSpace(NombreItem);
        public bool ShouldSerializeIndicadorBienoServicio() => !string.IsNullOrWhiteSpace(IndicadorBienoServicio);
        public bool ShouldSerializeDescripcionItem() => !string.IsNullOrWhiteSpace(DescripcionItem);
        public bool ShouldSerializeCantidadItem() => !string.IsNullOrWhiteSpace(CantidadItem);
        public bool ShouldSerializeUnidadMedida() => !string.IsNullOrWhiteSpace(UnidadMedida);
        public bool ShouldSerializeFechaElaboracion() => !string.IsNullOrWhiteSpace(FechaElaboracion);
        public bool ShouldSerializeFechaVencimientoItem() => !string.IsNullOrWhiteSpace(FechaVencimientoItem);
        public bool ShouldSerializePrecioUnitarioItem() => !string.IsNullOrWhiteSpace(PrecioUnitarioItem);
        public bool ShouldSerializeDescuentoMonto() => !string.IsNullOrWhiteSpace(DescuentoMonto);
        public bool ShouldSerializeTablaSubDescuento() => TablaSubDescuento != null && TablaSubDescuento.SubDescuento.Count > 0;
        public bool ShouldSerializeRecargoMonto() => !string.IsNullOrWhiteSpace(RecargoMonto);
        public bool ShouldSerializeTablaSubRecargo() => TablaSubRecargo != null && TablaSubRecargo.SubRecargo.Count > 0;
        public bool ShouldSerializeOtraMonedaDetalle() => OtraMonedaDetalle != null;
        public bool ShouldSerializeMontoItem() => !string.IsNullOrWhiteSpace(MontoItem);
    }

    public class TablaCodigosItem44
    {
        [XmlElement("CodigosItem")]
        public List<CodigosItem44> CodigosItem { get; set; } = new();
    }

    public class CodigosItem44
    {
        [XmlElement(Order = 0)] public string? TipoCodigo { get; set; }
        [XmlElement(Order = 1)] public string? CodigoItem { get; set; }

        public bool ShouldSerializeTipoCodigo() => !string.IsNullOrWhiteSpace(TipoCodigo);
        public bool ShouldSerializeCodigoItem() => !string.IsNullOrWhiteSpace(CodigoItem);
    }

    public class TablaSubDescuento44
    {
        [XmlElement("SubDescuento")]
        public List<SubDescuento44> SubDescuento { get; set; } = new();
    }

    public class SubDescuento44
    {
        [XmlElement(Order = 0)] public string? TipoSubDescuento { get; set; }
        [XmlElement(Order = 1)] public string? SubDescuentoPorcentaje { get; set; }
        [XmlElement(Order = 2)] public string? MontoSubDescuento { get; set; }

        public bool ShouldSerializeTipoSubDescuento() => !string.IsNullOrWhiteSpace(TipoSubDescuento);
        public bool ShouldSerializeSubDescuentoPorcentaje() => !string.IsNullOrWhiteSpace(SubDescuentoPorcentaje);
        public bool ShouldSerializeMontoSubDescuento() => !string.IsNullOrWhiteSpace(MontoSubDescuento);
    }

    public class TablaSubRecargo44
    {
        [XmlElement("SubRecargo")]
        public List<SubRecargo44> SubRecargo { get; set; } = new();
    }

    public class SubRecargo44
    {
        [XmlElement(Order = 0)] public string? TipoSubRecargo { get; set; }
        [XmlElement(Order = 1)] public string? SubRecargoPorcentaje { get; set; }
        [XmlElement(Order = 2)] public string? MontoSubRecargo { get; set; }

        public bool ShouldSerializeTipoSubRecargo() => !string.IsNullOrWhiteSpace(TipoSubRecargo);
        public bool ShouldSerializeSubRecargoPorcentaje() => !string.IsNullOrWhiteSpace(SubRecargoPorcentaje);
        public bool ShouldSerializeMontoSubRecargo() => !string.IsNullOrWhiteSpace(MontoSubRecargo);
    }

    public class OtraMonedaDetalle44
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

    public class OtraMoneda44
    {
        [XmlElement(Order = 0)] public string? TipoMoneda { get; set; }
        [XmlElement(Order = 1)] public string? TipoCambio { get; set; }
        [XmlElement(Order = 2)] public string? MontoExentoOtraMoneda { get; set; }
        [XmlElement(Order = 3)] public string? MontoImpuestoAdicionalOtraMoneda { get; set; }
        [XmlElement(Order = 4)] public string? MontoTotalOtraMoneda { get; set; }

        public bool ShouldSerializeTipoMoneda() => !string.IsNullOrWhiteSpace(TipoMoneda);
        public bool ShouldSerializeTipoCambio() => !string.IsNullOrWhiteSpace(TipoCambio);
        public bool ShouldSerializeMontoExentoOtraMoneda() => !string.IsNullOrWhiteSpace(MontoExentoOtraMoneda);
        public bool ShouldSerializeMontoImpuestoAdicionalOtraMoneda() => !string.IsNullOrWhiteSpace(MontoImpuestoAdicionalOtraMoneda);
        public bool ShouldSerializeMontoTotalOtraMoneda() => !string.IsNullOrWhiteSpace(MontoTotalOtraMoneda);
    }

    public class TablaTelefonoEmisor44
    {
        [XmlElement("TelefonoEmisor")]
        public List<string> TelefonoEmisor { get; set; } = new();
    }

    public class TablaFormasPago44
    {
        [XmlElement("FormaDePago")]
        public List<FormaDePago44> FormaDePago { get; set; } = new();
    }

    public class FormaDePago44
    {
        [XmlElement(Order = 0)] public string? FormaPago { get; set; }
        [XmlElement(Order = 1)] public string? MontoPago { get; set; }

        public bool ShouldSerializeFormaPago() => !string.IsNullOrWhiteSpace(FormaPago);
        public bool ShouldSerializeMontoPago() => !string.IsNullOrWhiteSpace(MontoPago);
    }
}
