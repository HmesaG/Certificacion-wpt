using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace FacturacionDGII.Core.Models.ECF
{
    /// <summary>
    /// e-CF 41 - Comprobante de Compras Electrónico
    /// </summary>
    [XmlRoot("ECF")]
    public class Ecf41 : EcfBase
    {
        [XmlElement(Order = 0)]
        public Encabezado41 Encabezado { get; set; } = new();

        [XmlArray("DetallesItems", Order = 1)]
        [XmlArrayItem("Item")]
        public List<Item41> DetallesItems { get; set; } = new();
    }

    public class Encabezado41
    {
        [XmlElement(Order = 0)] public string Version { get; set; } = "1.0";
        [XmlElement(Order = 1)] public IdDoc41 IdDoc { get; set; } = new();
        [XmlElement(Order = 2)] public Emisor41 Emisor { get; set; } = new();
        [XmlElement(Order = 3)] public Comprador41 Comprador { get; set; } = new();
        [XmlElement(Order = 4)] public Totales41 Totales { get; set; } = new();
        [XmlElement(Order = 5)] public OtraMoneda41? OtraMoneda { get; set; }
    }

    public class IdDoc41
    {
        [XmlElement(Order = 0)] public string TipoeCF { get; set; } = "41";
        [XmlElement(Order = 1)] public string eNCF { get; set; } = string.Empty;
        [XmlElement(Order = 2)] public string FechaVencimientoSecuencia { get; set; } = string.Empty;
        [XmlElement(Order = 3)] public string? IndicadorMontoGravado { get; set; }
        [XmlElement(Order = 4)] public string? TipoPago { get; set; }
        [XmlElement(Order = 5)] public string? FechaLimitePago { get; set; }
        [XmlElement(Order = 6)] public string? TerminoPago { get; set; }
        [XmlElement(Order = 7)] public TablaFormasPago41? TablaFormasPago { get; set; }
        [XmlElement(Order = 8)] public string? TipoCuentaPago { get; set; }
        [XmlElement(Order = 9)] public string? NumeroCuentaPago { get; set; }
        [XmlElement(Order = 10)] public string? BancoPago { get; set; }
        [XmlElement(Order = 11)] public string? TotalPaginas { get; set; }

        public bool ShouldSerializeIndicadorMontoGravado() => !string.IsNullOrWhiteSpace(IndicadorMontoGravado);
        public bool ShouldSerializeTipoPago() => !string.IsNullOrWhiteSpace(TipoPago);
        public bool ShouldSerializeFechaLimitePago() => !string.IsNullOrWhiteSpace(FechaLimitePago);
        public bool ShouldSerializeTerminoPago() => !string.IsNullOrWhiteSpace(TerminoPago);
        public bool ShouldSerializeTablaFormasPago() => TablaFormasPago != null && TablaFormasPago.FormaDePago.Count > 0;
        public bool ShouldSerializeTipoCuentaPago() => !string.IsNullOrWhiteSpace(TipoCuentaPago);
        public bool ShouldSerializeNumeroCuentaPago() => !string.IsNullOrWhiteSpace(NumeroCuentaPago);
        public bool ShouldSerializeBancoPago() => !string.IsNullOrWhiteSpace(BancoPago);
        public bool ShouldSerializeTotalPaginas() => !string.IsNullOrWhiteSpace(TotalPaginas);
    }

    public class Emisor41
    {
        [XmlElement(Order = 0)] public string RNCEmisor { get; set; } = string.Empty;
        [XmlElement(Order = 1)] public string RazonSocialEmisor { get; set; } = string.Empty;
        [XmlElement(Order = 2)] public string? NombreComercial { get; set; }
        [XmlElement(Order = 3)] public string? Sucursal { get; set; }
        [XmlElement(Order = 4)] public string DireccionEmisor { get; set; } = string.Empty;
        [XmlElement(Order = 5)] public string? Municipio { get; set; }
        [XmlElement(Order = 6)] public string? Provincia { get; set; }
        [XmlElement(Order = 7)] public TablaTelefonoEmisor41? TablaTelefonoEmisor { get; set; }
        [XmlElement(Order = 8)] public string? CorreoEmisor { get; set; }
        [XmlElement(Order = 9)] public string? WebSite { get; set; }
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

    public class Comprador41
    {
        [XmlElement(Order = 0)] public string RNCComprador { get; set; } = string.Empty;
        [XmlElement(Order = 1)] public string RazonSocialComprador { get; set; } = string.Empty;
        [XmlElement(Order = 2)] public string? ContactoComprador { get; set; }
        [XmlElement(Order = 3)] public string? CorreoComprador { get; set; }
        [XmlElement(Order = 4)] public string? DireccionComprador { get; set; }
        [XmlElement(Order = 5)] public string? MunicipioComprador { get; set; }
        [XmlElement(Order = 6)] public string? ProvinciaComprador { get; set; }
        [XmlElement(Order = 7)] public string? CodigoInternoComprador { get; set; }
        [XmlElement(Order = 8)] public string? ResponsablePago { get; set; }
        [XmlElement(Order = 9)] public string? InformacionAdicionalComprador { get; set; }

        public bool ShouldSerializeContactoComprador() => !string.IsNullOrWhiteSpace(ContactoComprador);
        public bool ShouldSerializeCorreoComprador() => !string.IsNullOrWhiteSpace(CorreoComprador);
        public bool ShouldSerializeDireccionComprador() => !string.IsNullOrWhiteSpace(DireccionComprador);
        public bool ShouldSerializeMunicipioComprador() => !string.IsNullOrWhiteSpace(MunicipioComprador);
        public bool ShouldSerializeProvinciaComprador() => !string.IsNullOrWhiteSpace(ProvinciaComprador);
        public bool ShouldSerializeCodigoInternoComprador() => !string.IsNullOrWhiteSpace(CodigoInternoComprador);
        public bool ShouldSerializeResponsablePago() => !string.IsNullOrWhiteSpace(ResponsablePago);
        public bool ShouldSerializeInformacionAdicionalComprador() => !string.IsNullOrWhiteSpace(InformacionAdicionalComprador);
    }

    public class Totales41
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
        [XmlElement(Order = 12)] public string? MontoTotal { get; set; }
        [XmlElement(Order = 13)] public string? MontoPeriodo { get; set; }
        [XmlElement(Order = 14)] public string? SaldoAnterior { get; set; }
        [XmlElement(Order = 15)] public string? MontoAvancePago { get; set; }
        [XmlElement(Order = 16)] public string? ValorPagar { get; set; }
        [XmlElement(Order = 17)] public string? TotalITBISRetenido { get; set; }
        [XmlElement(Order = 18)] public string? TotalISRRetencion { get; set; }
        [XmlElement(Order = 19)] public string? TotalITBISPercepcion { get; set; }
        [XmlElement(Order = 20)] public string? TotalISRPercepcion { get; set; }

        public bool ShouldSerializeMontoGravadoTotal() => !string.IsNullOrWhiteSpace(MontoGravadoTotal);
        public bool ShouldSerializeMontoGravadoI1() => !string.IsNullOrWhiteSpace(MontoGravadoI1);
        public bool ShouldSerializeMontoGravadoI2() => !string.IsNullOrWhiteSpace(MontoGravadoI2);
        public bool ShouldSerializeMontoGravadoI3() => !string.IsNullOrWhiteSpace(MontoGravadoI3);
        public bool ShouldSerializeMontoExento() => !string.IsNullOrWhiteSpace(MontoExento);
        public bool ShouldSerializeITBIS1() => !string.IsNullOrWhiteSpace(ITBIS1);
        public bool ShouldSerializeITBIS2() => !string.IsNullOrWhiteSpace(ITBIS2);
        public bool ShouldSerializeITBIS3() => !string.IsNullOrWhiteSpace(ITBIS3);
        public bool ShouldSerializeTotalITBIS() => !string.IsNullOrWhiteSpace(TotalITBIS);
        public bool ShouldSerializeTotalITBIS1() => !string.IsNullOrWhiteSpace(TotalITBIS1);
        public bool ShouldSerializeTotalITBIS2() => !string.IsNullOrWhiteSpace(TotalITBIS2);
        public bool ShouldSerializeTotalITBIS3() => !string.IsNullOrWhiteSpace(TotalITBIS3);
        public bool ShouldSerializeMontoPeriodo() => !string.IsNullOrWhiteSpace(MontoPeriodo);
        public bool ShouldSerializeSaldoAnterior() => !string.IsNullOrWhiteSpace(SaldoAnterior);
        public bool ShouldSerializeMontoAvancePago() => !string.IsNullOrWhiteSpace(MontoAvancePago);
        public bool ShouldSerializeValorPagar() => !string.IsNullOrWhiteSpace(ValorPagar);
        public bool ShouldSerializeTotalITBISRetenido() => !string.IsNullOrWhiteSpace(TotalITBISRetenido);
        public bool ShouldSerializeTotalISRRetencion() => !string.IsNullOrWhiteSpace(TotalISRRetencion);
        public bool ShouldSerializeTotalITBISPercepcion() => !string.IsNullOrWhiteSpace(TotalITBISPercepcion);
        public bool ShouldSerializeTotalISRPercepcion() => !string.IsNullOrWhiteSpace(TotalISRPercepcion);
    }

    public class Item41
    {
        [XmlElement(Order = 0)] public int NumeroLinea { get; set; }
        [XmlElement(Order = 1)] public TablaCodigosItem41? TablaCodigosItem { get; set; }
        [XmlElement(Order = 2)] public string? IndicadorFacturacion { get; set; }
        [XmlElement(Order = 3)] public Retencion41 Retencion { get; set; } = new();
        [XmlElement(Order = 4)] public string? NombreItem { get; set; }
        [XmlElement(Order = 5)] public string? IndicadorBienoServicio { get; set; }
        [XmlElement(Order = 6)] public string? DescripcionItem { get; set; }
        [XmlElement(Order = 7)] public string? CantidadItem { get; set; }
        [XmlElement(Order = 8)] public string? UnidadMedida { get; set; }
        [XmlElement(Order = 9)] public string? FechaElaboracion { get; set; }
        [XmlElement(Order = 10)] public string? FechaVencimientoItem { get; set; }
        [XmlElement(Order = 11)] public string? PrecioUnitarioItem { get; set; }
        [XmlElement(Order = 12)] public string? DescuentoMonto { get; set; }
        [XmlElement(Order = 13)] public TablaSubDescuento41? TablaSubDescuento { get; set; }
        [XmlElement(Order = 14)] public string? RecargoMonto { get; set; }
        [XmlElement(Order = 15)] public TablaSubRecargo41? TablaSubRecargo { get; set; }
        [XmlElement(Order = 16)] public OtraMonedaDetalle41? OtraMonedaDetalle { get; set; }
        [XmlElement(Order = 17)] public string? MontoItem { get; set; }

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

    public class Retencion41
    {
        [XmlElement(Order = 0)] public string IndicadorAgenteRetencionoPercepcion { get; set; } = "1";
        [XmlElement(Order = 1)] public string? MontoITBISRetenido { get; set; }
        [XmlElement(Order = 2)] public string? MontoISRRetenido { get; set; }

        public bool ShouldSerializeMontoITBISRetenido() => !string.IsNullOrWhiteSpace(MontoITBISRetenido);
        public bool ShouldSerializeMontoISRRetenido() => !string.IsNullOrWhiteSpace(MontoISRRetenido);
    }

    public class TablaCodigosItem41
    {
        [XmlElement("CodigosItem")]
        public List<CodigosItem41> CodigosItem { get; set; } = new();
    }

    public class CodigosItem41
    {
        [XmlElement(Order = 0)] public string? TipoCodigo { get; set; }
        [XmlElement(Order = 1)] public string? CodigoItem { get; set; }

        public bool ShouldSerializeTipoCodigo() => !string.IsNullOrWhiteSpace(TipoCodigo);
        public bool ShouldSerializeCodigoItem() => !string.IsNullOrWhiteSpace(CodigoItem);
    }

    public class TablaSubDescuento41
    {
        [XmlElement("SubDescuento")]
        public List<SubDescuento41> SubDescuento { get; set; } = new();
    }

    public class SubDescuento41
    {
        [XmlElement(Order = 0)] public string? TipoSubDescuento { get; set; }
        [XmlElement(Order = 1)] public string? SubDescuentoPorcentaje { get; set; }
        [XmlElement(Order = 2)] public string? MontoSubDescuento { get; set; }

        public bool ShouldSerializeTipoSubDescuento() => !string.IsNullOrWhiteSpace(TipoSubDescuento);
        public bool ShouldSerializeSubDescuentoPorcentaje() => !string.IsNullOrWhiteSpace(SubDescuentoPorcentaje);
        public bool ShouldSerializeMontoSubDescuento() => !string.IsNullOrWhiteSpace(MontoSubDescuento);
    }

    public class TablaSubRecargo41
    {
        [XmlElement("SubRecargo")]
        public List<SubRecargo41> SubRecargo { get; set; } = new();
    }

    public class SubRecargo41
    {
        [XmlElement(Order = 0)] public string? TipoSubRecargo { get; set; }
        [XmlElement(Order = 1)] public string? SubRecargoPorcentaje { get; set; }
        [XmlElement(Order = 2)] public string? MontoSubRecargo { get; set; }

        public bool ShouldSerializeTipoSubRecargo() => !string.IsNullOrWhiteSpace(TipoSubRecargo);
        public bool ShouldSerializeSubRecargoPorcentaje() => !string.IsNullOrWhiteSpace(SubRecargoPorcentaje);
        public bool ShouldSerializeMontoSubRecargo() => !string.IsNullOrWhiteSpace(MontoSubRecargo);
    }

    public class OtraMonedaDetalle41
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

    public class OtraMoneda41
    {
        [XmlElement(Order = 0)] public string? TipoMoneda { get; set; }
        [XmlElement(Order = 1)] public string? TipoCambio { get; set; }
        [XmlElement(Order = 2)] public string? MontoTotalOtraMoneda { get; set; }

        public bool ShouldSerializeTipoMoneda() => !string.IsNullOrWhiteSpace(TipoMoneda);
        public bool ShouldSerializeTipoCambio() => !string.IsNullOrWhiteSpace(TipoCambio);
        public bool ShouldSerializeMontoTotalOtraMoneda() => !string.IsNullOrWhiteSpace(MontoTotalOtraMoneda);
    }

    public class TablaFormasPago41
    {
        [XmlElement("FormaDePago")]
        public List<FormaDePago41> FormaDePago { get; set; } = new();
    }

    public class FormaDePago41
    {
        [XmlElement(Order = 0)] public string? FormaPago { get; set; }
        [XmlElement(Order = 1)] public string? MontoPago { get; set; }

        public bool ShouldSerializeFormaPago() => !string.IsNullOrWhiteSpace(FormaPago);
        public bool ShouldSerializeMontoPago() => !string.IsNullOrWhiteSpace(MontoPago);
    }

    public class TablaTelefonoEmisor41
    {
        [XmlElement("TelefonoEmisor")]
        public List<string> TelefonoEmisor { get; set; } = new();
    }
}
