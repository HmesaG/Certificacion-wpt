using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace FacturacionDGII.Core.Models.ECF
{
    /// <summary>
    /// e-CF 46 - Comprobante de Turismo
    /// </summary>
    [XmlRoot("ECF")]
    public class Ecf46 : EcfBase
    {
        [XmlElement(Order = 0)]
        public Encabezado46 Encabezado { get; set; } = new();

        [XmlArray("DetallesItems", Order = 1)]
        [XmlArrayItem("Item")]
        public List<Item46> DetallesItems { get; set; } = new();
    }

    public class Encabezado46
    {
        [XmlElement(Order = 0)] public string Version { get; set; } = "1.0";
        [XmlElement(Order = 1)] public IdDoc46 IdDoc { get; set; } = new();
        [XmlElement(Order = 2)] public Emisor46 Emisor { get; set; } = new();
        [XmlElement(Order = 3)] public Comprador46 Comprador { get; set; } = new();
        [XmlElement(Order = 4)] public Totales46 Totales { get; set; } = new();
        [XmlElement(Order = 5)] public InformacionReferencia46? InformacionReferencia { get; set; }
    }

    public class IdDoc46
    {
        [XmlElement(Order = 0)] public string TipoeCF { get; set; } = "46";
        [XmlElement(Order = 1)] public string eNCF { get; set; } = string.Empty;
        [XmlElement(Order = 2)] public string FechaVencimientoSecuencia { get; set; } = string.Empty;
        [XmlElement(Order = 3)] public string? IndicadorEnvioDiferido { get; set; }
        [XmlElement(Order = 4)] public string TipoIngresos { get; set; } = "01";
        [XmlElement(Order = 5)] public string TipoPago { get; set; } = "1";
        [XmlElement(Order = 6)] public string? FechaLimitePago { get; set; }
        [XmlElement(Order = 7)] public string? TerminoPago { get; set; }

        public bool ShouldSerializeIndicadorEnvioDiferido() => !string.IsNullOrWhiteSpace(IndicadorEnvioDiferido);
        public bool ShouldSerializeTipoIngresos() => !string.IsNullOrWhiteSpace(TipoIngresos);
        public bool ShouldSerializeTipoPago() => !string.IsNullOrWhiteSpace(TipoPago);
        public bool ShouldSerializeFechaLimitePago() => !string.IsNullOrWhiteSpace(FechaLimitePago);
        public bool ShouldSerializeTerminoPago() => !string.IsNullOrWhiteSpace(TerminoPago);
    }

    public class Emisor46
    {
        [XmlElement(Order = 0)] public string RNCEmisor { get; set; } = "130252181";
        [XmlElement(Order = 1)] public string RazonSocialEmisor { get; set; } = "DOCUMENTOS ELECTRONICOS DE 02";
        [XmlElement(Order = 2)] public string? NombreComercial { get; set; } = "DOCUMENTOS ELECTRONICOS DE 02";
        [XmlElement(Order = 3)] public string DireccionEmisor { get; set; } = "AVE. ISABEL AGUIAR NO. 269, ZONA INDUSTRIAL DE HERRERA";
        [XmlElement(Order = 4)] public string? Municipio { get; set; } = "010100";
        [XmlElement(Order = 5)] public string? Provincia { get; set; } = "010000";
        [XmlElement(Order = 6)] public string? CorreoEmisor { get; set; } = "DOCUMENTOSELECTRONICOSDE0612345678969789+9000000000000000000000000000001@123.COM";
        [XmlElement(Order = 7)] public string? WebSite { get; set; } = "www.facturaelectronica.com";
        [XmlElement(Order = 8)] public string? CodigoVendedor { get; set; } = "AA0000000100000000010000000002000000000300000000050000000006";
        [XmlElement(Order = 9)] public string? NumeroFacturaInterna { get; set; } = "123456789016";
        [XmlElement(Order = 10)] public string? NumeroPedidoInterno { get; set; } = "123456789016";
        [XmlElement(Order = 11)] public string? ZonaVenta { get; set; }
        [XmlElement(Order = 12)] public string FechaEmision { get; set; } = string.Empty;

        public bool ShouldSerializeNombreComercial() => !string.IsNullOrWhiteSpace(NombreComercial);
        public bool ShouldSerializeMunicipio() => !string.IsNullOrWhiteSpace(Municipio);
        public bool ShouldSerializeProvincia() => !string.IsNullOrWhiteSpace(Provincia);
        public bool ShouldSerializeCorreoEmisor() => !string.IsNullOrWhiteSpace(CorreoEmisor);
        public bool ShouldSerializeWebSite() => !string.IsNullOrWhiteSpace(WebSite);
        public bool ShouldSerializeCodigoVendedor() => !string.IsNullOrWhiteSpace(CodigoVendedor);
        public bool ShouldSerializeNumeroFacturaInterna() => !string.IsNullOrWhiteSpace(NumeroFacturaInterna);
        public bool ShouldSerializeNumeroPedidoInterno() => !string.IsNullOrWhiteSpace(NumeroPedidoInterno);
        public bool ShouldSerializeZonaVenta() => !string.IsNullOrWhiteSpace(ZonaVenta);
    }

    public class Comprador46
    {
        [XmlElement(Order = 0)] public string? RNCComprador { get; set; }
        [XmlElement(Order = 1)] public string RazonSocialComprador { get; set; } = string.Empty;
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

        public bool ShouldSerializeRNCComprador() => !string.IsNullOrWhiteSpace(RNCComprador);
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

    public class Totales46
    {
        [XmlElement(Order = 0)] public string? MontoGravadoTotal { get; set; }
        [XmlElement(Order = 1)] public string? MontoGravadoI3 { get; set; }
        [XmlElement(Order = 2)] public string? ITBIS3 { get; set; }
        [XmlElement(Order = 3)] public string? TotalITBIS { get; set; }
        [XmlElement(Order = 4)] public string? TotalITBIS3 { get; set; }
        [XmlElement(Order = 5)] public string MontoTotal { get; set; } = string.Empty;
        [XmlElement(Order = 6)] public string? MontoNoFacturable { get; set; }
        [XmlElement(Order = 7)] public string? MontoPeriodo { get; set; }
        [XmlElement(Order = 8)] public string? SaldoAnterior { get; set; }
        [XmlElement(Order = 9)] public string? MontoAvancePago { get; set; }
        [XmlElement(Order = 10)] public string? ValorPagar { get; set; }

        public bool ShouldSerializeMontoGravadoTotal() => !string.IsNullOrWhiteSpace(MontoGravadoTotal);
        public bool ShouldSerializeMontoGravadoI3() => !string.IsNullOrWhiteSpace(MontoGravadoI3);
        public bool ShouldSerializeITBIS3() => !string.IsNullOrWhiteSpace(ITBIS3);
        public bool ShouldSerializeTotalITBIS() => !string.IsNullOrWhiteSpace(TotalITBIS);
        public bool ShouldSerializeTotalITBIS3() => !string.IsNullOrWhiteSpace(TotalITBIS3);
        public bool ShouldSerializeMontoNoFacturable() => !string.IsNullOrWhiteSpace(MontoNoFacturable);
        public bool ShouldSerializeMontoPeriodo() => !string.IsNullOrWhiteSpace(MontoPeriodo);
        public bool ShouldSerializeSaldoAnterior() => !string.IsNullOrWhiteSpace(SaldoAnterior);
        public bool ShouldSerializeMontoAvancePago() => !string.IsNullOrWhiteSpace(MontoAvancePago);
        public bool ShouldSerializeValorPagar() => !string.IsNullOrWhiteSpace(ValorPagar);
    }

    public class Item46
    {
        [XmlElement(Order = 0)] public int NumeroLinea { get; set; }
        [XmlElement(Order = 1)] public TablaCodigosItem46? TablaCodigosItem { get; set; }
        [XmlElement(Order = 2)] public string IndicadorFacturacion { get; set; } = string.Empty;
        [XmlElement(Order = 3)] public string NombreItem { get; set; } = string.Empty;
        [XmlElement(Order = 4)] public string IndicadorBienoServicio { get; set; } = "1";
        [XmlElement(Order = 5)] public string? DescripcionItem { get; set; }
        [XmlElement(Order = 6)] public string CantidadItem { get; set; } = string.Empty;
        [XmlElement(Order = 7)] public string? UnidadMedida { get; set; }
        [XmlElement(Order = 8)] public string? FechaElaboracion { get; set; }
        [XmlElement(Order = 9)] public string? FechaVencimientoItem { get; set; }
        [XmlElement(Order = 10)] public string PrecioUnitarioItem { get; set; } = string.Empty;
        [XmlElement(Order = 11)] public string? DescuentoMonto { get; set; }
        [XmlElement(Order = 12)] public string? RecargoMonto { get; set; }
        [XmlElement(Order = 13)] public string MontoItem { get; set; } = string.Empty;

        public bool ShouldSerializeIndicadorFacturacion() => !string.IsNullOrWhiteSpace(IndicadorFacturacion);
        public bool ShouldSerializeIndicadorBienoServicio() => !string.IsNullOrWhiteSpace(IndicadorBienoServicio);
        public bool ShouldSerializeDescripcionItem() => !string.IsNullOrWhiteSpace(DescripcionItem);
        public bool ShouldSerializeCantidadItem() => !string.IsNullOrWhiteSpace(CantidadItem);
        public bool ShouldSerializeUnidadMedida() => !string.IsNullOrWhiteSpace(UnidadMedida);
        public bool ShouldSerializeFechaElaboracion() => !string.IsNullOrWhiteSpace(FechaElaboracion);
        public bool ShouldSerializeFechaVencimientoItem() => !string.IsNullOrWhiteSpace(FechaVencimientoItem);
        public bool ShouldSerializePrecioUnitarioItem() => !string.IsNullOrWhiteSpace(PrecioUnitarioItem);
        public bool ShouldSerializeDescuentoMonto() => !string.IsNullOrWhiteSpace(DescuentoMonto);
        public bool ShouldSerializeRecargoMonto() => !string.IsNullOrWhiteSpace(RecargoMonto);
        public bool ShouldSerializeMontoItem() => !string.IsNullOrWhiteSpace(MontoItem);
    }

    public class InformacionReferencia46
    {
        [XmlElement(Order = 0)] public string? NCFModificado { get; set; }
        [XmlElement(Order = 1)] public string? RNCOtroContribuyente { get; set; }
        [XmlElement(Order = 2)] public string? FechaNCFModificado { get; set; }
        [XmlElement(Order = 3)] public string? CodigoModificacion { get; set; }

        public bool ShouldSerializeNCFModificado() => !string.IsNullOrWhiteSpace(NCFModificado);
        public bool ShouldSerializeRNCOtroContribuyente() => !string.IsNullOrWhiteSpace(RNCOtroContribuyente);
        public bool ShouldSerializeFechaNCFModificado() => !string.IsNullOrWhiteSpace(FechaNCFModificado);
        public bool ShouldSerializeCodigoModificacion() => !string.IsNullOrWhiteSpace(CodigoModificacion);
    }

    public class TablaCodigosItem46
    {
        public List<CodigosItem46> CodigosItem { get; set; } = new();
    }

    public class CodigosItem46
    {
        public string TipoCodigo { get; set; } = string.Empty;
        public string CodigoItem { get; set; } = string.Empty;
    }
}
