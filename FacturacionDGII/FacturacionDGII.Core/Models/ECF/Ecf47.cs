using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace FacturacionDGII.Core.Models.ECF
{
    /// <summary>
    /// e-CF 47 - Comprobante para Pagos al Exterior Electrónico
    /// </summary>
    [XmlRoot("ECF")]
    public class Ecf47 : EcfBase
    {
        [XmlElement(Order = 0)]
        public Encabezado47 Encabezado { get; set; } = new();

        [XmlArray("DetallesItems", Order = 1)]
        [XmlArrayItem("Item")]
        public List<Item47> DetallesItems { get; set; } = new();
    }

    public class Encabezado47
    {
        [XmlElement(Order = 0)] public string Version { get; set; } = "1.0";
        [XmlElement(Order = 1)] public IdDoc47 IdDoc { get; set; } = new();
        [XmlElement(Order = 2)] public Emisor47 Emisor { get; set; } = new();
        [XmlElement(Order = 3)] public Comprador47? Comprador { get; set; }
        [XmlElement(Order = 4)] public Transporte47? Transporte { get; set; }
        [XmlElement(Order = 5)] public Totales47 Totales { get; set; } = new();
        [XmlElement(Order = 6)] public OtraMoneda47? OtraMoneda { get; set; }
    }

    public class IdDoc47
    {
        [XmlElement(Order = 0)] public string TipoeCF { get; set; } = "47";
        [XmlElement(Order = 1)] public string eNCF { get; set; } = string.Empty;
        [XmlElement(Order = 2)] public string FechaVencimientoSecuencia { get; set; } = string.Empty;
        [XmlElement(Order = 3)] public string? TipoPago { get; set; }
        [XmlElement(Order = 4)] public string? FechaLimitePago { get; set; }
        [XmlElement(Order = 5)] public string? TerminoPago { get; set; }
        [XmlElement(Order = 6)] public TablaFormasPago47? TablaFormasPago { get; set; }
        [XmlElement(Order = 7)] public string? TipoCuentaPago { get; set; }
        [XmlElement(Order = 8)] public string? NumeroCuentaPago { get; set; }
        [XmlElement(Order = 9)] public string? BancoPago { get; set; }
        [XmlElement(Order = 10)] public string? FechaDesde { get; set; }
        [XmlElement(Order = 11)] public string? FechaHasta { get; set; }
        [XmlElement(Order = 12)] public string? TotalPaginas { get; set; }

        public bool ShouldSerializeTipoPago() => !string.IsNullOrWhiteSpace(TipoPago);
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

    public class Emisor47
    {
        [XmlElement(Order = 0)] public string RNCEmisor { get; set; } = "130252181";
        [XmlElement(Order = 1)] public string RazonSocialEmisor { get; set; } = "DOCUMENTOS ELECTRONICOS DE 02";
        [XmlElement(Order = 2)] public string? NombreComercial { get; set; } = "DOCUMENTOS ELECTRONICOS DE 02";
        [XmlElement(Order = 3)] public string? Sucursal { get; set; }
        [XmlElement(Order = 4)] public string DireccionEmisor { get; set; } = "AVE. ISABEL AGUIAR NO. 269, ZONA INDUSTRIAL DE HERRERA";
        [XmlElement(Order = 5)] public string? Municipio { get; set; } = "010100";
        [XmlElement(Order = 6)] public string? Provincia { get; set; } = "010000";
        [XmlElement(Order = 7)] public string? CorreoEmisor { get; set; } = "DOCUMENTOSELECTRONICOSDE0612345678969789+9000000000000000000000000000001@123.COM";
        [XmlElement(Order = 8)] public string? WebSite { get; set; } = "www.facturaelectronica.com";
        [XmlElement(Order = 9)] public string? NumeroFacturaInterna { get; set; } = "123456789016";
        [XmlElement(Order = 10)] public string? NumeroPedidoInterno { get; set; } = "123456789016";
        [XmlElement(Order = 11)] public string? InformacionAdicionalEmisor { get; set; }
        [XmlElement(Order = 12)] public string FechaEmision { get; set; } = string.Empty;

        public bool ShouldSerializeNombreComercial() => !string.IsNullOrWhiteSpace(NombreComercial);
        public bool ShouldSerializeSucursal() => !string.IsNullOrWhiteSpace(Sucursal);
        public bool ShouldSerializeMunicipio() => !string.IsNullOrWhiteSpace(Municipio);
        public bool ShouldSerializeProvincia() => !string.IsNullOrWhiteSpace(Provincia);
        public bool ShouldSerializeCorreoEmisor() => !string.IsNullOrWhiteSpace(CorreoEmisor);
        public bool ShouldSerializeWebSite() => !string.IsNullOrWhiteSpace(WebSite);
        public bool ShouldSerializeNumeroFacturaInterna() => !string.IsNullOrWhiteSpace(NumeroFacturaInterna);
        public bool ShouldSerializeNumeroPedidoInterno() => !string.IsNullOrWhiteSpace(NumeroPedidoInterno);
        public bool ShouldSerializeInformacionAdicionalEmisor() => !string.IsNullOrWhiteSpace(InformacionAdicionalEmisor);
    }

    public class Comprador47
    {
        [XmlElement(Order = 0)] public string? IdentificadorExtranjero { get; set; }
        [XmlElement(Order = 1)] public string? RazonSocialComprador { get; set; }

        public bool ShouldSerializeIdentificadorExtranjero() => !string.IsNullOrWhiteSpace(IdentificadorExtranjero);
        public bool ShouldSerializeRazonSocialComprador() => !string.IsNullOrWhiteSpace(RazonSocialComprador);
    }

    public class Transporte47
    {
        [XmlElement(Order = 0)] public string? PaisDestino { get; set; }

        public bool ShouldSerializePaisDestino() => !string.IsNullOrWhiteSpace(PaisDestino);
    }

    public class Totales47
    {
        [XmlElement(Order = 0)] public string? MontoExento { get; set; }
        [XmlElement(Order = 1)] public string MontoTotal { get; set; } = string.Empty;
        [XmlElement(Order = 2)] public string? MontoPeriodo { get; set; }
        [XmlElement(Order = 3)] public string? SaldoAnterior { get; set; }
        [XmlElement(Order = 4)] public string? MontoAvancePago { get; set; }
        [XmlElement(Order = 5)] public string? ValorPagar { get; set; }
        [XmlElement(Order = 6)] public string? TotalISRRetencion { get; set; }

        public bool ShouldSerializeMontoExento() => !string.IsNullOrWhiteSpace(MontoExento);
        public bool ShouldSerializeMontoPeriodo() => !string.IsNullOrWhiteSpace(MontoPeriodo);
        public bool ShouldSerializeSaldoAnterior() => !string.IsNullOrWhiteSpace(SaldoAnterior);
        public bool ShouldSerializeMontoAvancePago() => !string.IsNullOrWhiteSpace(MontoAvancePago);
        public bool ShouldSerializeValorPagar() => !string.IsNullOrWhiteSpace(ValorPagar);
        public bool ShouldSerializeTotalISRRetencion() => !string.IsNullOrWhiteSpace(TotalISRRetencion);
    }

    public class OtraMoneda47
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

    public class TablaFormasPago47
    {
        [XmlElement("FormaDePago")]
        public List<FormaDePago47> FormaDePago { get; set; } = new();
    }

    public class FormaDePago47
    {
        [XmlElement(Order = 0)] public string FormaPago { get; set; } = string.Empty;
        [XmlElement(Order = 1)] public string MontoPago { get; set; } = string.Empty;
    }

    public class Item47
    {
        [XmlElement(Order = 0)] public int NumeroLinea { get; set; }
        [XmlElement(Order = 1)] public TablaCodigosItem47? TablaCodigosItem { get; set; }
        [XmlElement(Order = 2)] public string IndicadorFacturacion { get; set; } = string.Empty;
        [XmlElement(Order = 3)] public Retencion47 Retencion { get; set; } = new();
        [XmlElement(Order = 4)] public string NombreItem { get; set; } = string.Empty;
        [XmlElement(Order = 5)] public string IndicadorBienoServicio { get; set; } = "2";
        [XmlElement(Order = 6)] public string? DescripcionItem { get; set; }
        [XmlElement(Order = 7)] public string CantidadItem { get; set; } = "1.00";
        [XmlElement(Order = 8)] public string? UnidadMedida { get; set; } = "43";
        [XmlElement(Order = 9)] public string PrecioUnitarioItem { get; set; } = string.Empty;
        [XmlElement(Order = 10)] public OtraMonedaDetalle47? OtraMonedaDetalle { get; set; }
        [XmlElement(Order = 11)] public string MontoItem { get; set; } = string.Empty;

        public bool ShouldSerializeIndicadorFacturacion() => !string.IsNullOrWhiteSpace(IndicadorFacturacion);
        public bool ShouldSerializeRetencion() => Retencion != null;
        public bool ShouldSerializeNombreItem() => !string.IsNullOrWhiteSpace(NombreItem);
        public bool ShouldSerializeIndicadorBienoServicio() => !string.IsNullOrWhiteSpace(IndicadorBienoServicio);
        public bool ShouldSerializeDescripcionItem() => !string.IsNullOrWhiteSpace(DescripcionItem);
        public bool ShouldSerializeCantidadItem() => !string.IsNullOrWhiteSpace(CantidadItem);
        public bool ShouldSerializeUnidadMedida() => !string.IsNullOrWhiteSpace(UnidadMedida);
        public bool ShouldSerializePrecioUnitarioItem() => !string.IsNullOrWhiteSpace(PrecioUnitarioItem);
        public bool ShouldSerializeMontoItem() => !string.IsNullOrWhiteSpace(MontoItem);
    }

    public class Retencion47
    {
        [XmlElement(Order = 0)] public string IndicadorAgenteRetencionoPercepcion { get; set; } = "1";
        [XmlElement(Order = 1)] public string MontoISRRetenido { get; set; } = string.Empty;

        public bool ShouldSerializeIndicadorAgenteRetencionoPercepcion() => !string.IsNullOrWhiteSpace(IndicadorAgenteRetencionoPercepcion);
        public bool ShouldSerializeMontoISRRetenido() => !string.IsNullOrWhiteSpace(MontoISRRetenido);
    }

    public class TablaCodigosItem47
    {
        public List<CodigosItem47> CodigosItem { get; set; } = new();
    }

    public class CodigosItem47
    {
        public string TipoCodigo { get; set; } = string.Empty;
        public string CodigoItem { get; set; } = string.Empty;
    }

    public class OtraMonedaDetalle47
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
}
