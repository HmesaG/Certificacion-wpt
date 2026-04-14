using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace FacturacionDGII.Core.Models.ECF
{
    /// <summary>
    /// Clase base para todos los tipos de Comprobantes Fiscales Electrónicos (eCF)
    /// </summary>
    public abstract class EcfBase
    {
        [XmlElement(Order = 999)]
        public string FechaHoraFirma { get; set; } = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
    }

    /// <summary>
    /// Versión del eCF
    /// </summary>
    public class VersionType
    {
        [XmlText]
        public string Value { get; set; } = "1.0";
    }

    /// <summary>
    /// Información del documento
    /// </summary>
    public class IdDoc
    {
        public string TipoeCF { get; set; } = string.Empty;
        public string eNCF { get; set; } = string.Empty;
        public string FechaVencimientoSecuencia { get; set; } = string.Empty;
        public string IndicadorEnvioDiferido { get; set; } = string.Empty;
        public string IndicadorMontoGravado { get; set; } = string.Empty;
        public string IndicadorServicioTodoIncluido { get; set; } = string.Empty;
        public string TipoIngresos { get; set; } = string.Empty;
        public string TipoPago { get; set; } = string.Empty;
        public string FechaLimitePago { get; set; } = string.Empty;
        public string TerminoPago { get; set; } = string.Empty;
        public string FechaDesde { get; set; } = string.Empty;
        public string FechaHasta { get; set; } = string.Empty;
        public string TotalPaginas { get; set; } = string.Empty;
    }

    /// <summary>
    /// Información del Emisor
    /// </summary>
    public class Emisor
    {
        public string RNCEmisor { get; set; } = string.Empty;
        public string RazonSocialEmisor { get; set; } = string.Empty;
        public string NombreComercial { get; set; } = string.Empty;
        public string Sucursal { get; set; } = string.Empty;
        public string DireccionEmisor { get; set; } = string.Empty;
        public string Municipio { get; set; } = string.Empty;
        public string Provincia { get; set; } = string.Empty;
        public string CorreoEmisor { get; set; } = string.Empty;
        public string WebSite { get; set; } = string.Empty;
        public string ActividadEconomica { get; set; } = string.Empty;
        public string CodigoVendedor { get; set; } = string.Empty;
        public string NumeroFacturaInterna { get; set; } = string.Empty;
        public string NumeroPedidoInterno { get; set; } = string.Empty;
        public string ZonaVenta { get; set; } = string.Empty;
        public string RutaVenta { get; set; } = string.Empty;
        public string InformacionAdicionalEmisor { get; set; } = string.Empty;
        public string FechaEmision { get; set; } = string.Empty;
    }

    /// <summary>
    /// Información del Comprador
    /// </summary>
    public class Comprador
    {
        public string RNCComprador { get; set; } = string.Empty;
        public string IdentificadorExtranjero { get; set; } = string.Empty;
        public string RazonSocialComprador { get; set; } = string.Empty;
        public string ContactoComprador { get; set; } = string.Empty;
        public string CorreoComprador { get; set; } = string.Empty;
        public string DireccionComprador { get; set; } = string.Empty;
        public string MunicipioComprador { get; set; } = string.Empty;
        public string ProvinciaComprador { get; set; } = string.Empty;
        public string FechaEntrega { get; set; } = string.Empty;
        public string ContactoEntrega { get; set; } = string.Empty;
        public string DireccionEntrega { get; set; } = string.Empty;
        public string TelefonoAdicional { get; set; } = string.Empty;
        public string FechaOrdenCompra { get; set; } = string.Empty;
        public string NumeroOrdenCompra { get; set; } = string.Empty;
        public string CodigoInternoComprador { get; set; } = string.Empty;
        public string ResponsablePago { get; set; } = string.Empty;
        public string InformacionAdicionalComprador { get; set; } = string.Empty;
    }

    /// <summary>
    /// Totales del eCF
    /// </summary>
    public class Totales
    {
        public string MontoGravadoTotal { get; set; } = string.Empty;
        public string MontoGravadoI1 { get; set; } = string.Empty;
        public string MontoGravadoI2 { get; set; } = string.Empty;
        public string MontoGravadoI3 { get; set; } = string.Empty;
        public string MontoExento { get; set; } = string.Empty;
        public string ITBIS1 { get; set; } = string.Empty;
        public string ITBIS2 { get; set; } = string.Empty;
        public string ITBIS3 { get; set; } = string.Empty;
        public string TotalITBIS { get; set; } = string.Empty;
        public string TotalITBIS1 { get; set; } = string.Empty;
        public string TotalITBIS2 { get; set; } = string.Empty;
        public string TotalITBIS3 { get; set; } = string.Empty;
        public string MontoImpuestoAdicional { get; set; } = string.Empty;
        public string MontoTotal { get; set; } = string.Empty;
        public string MontoNoFacturable { get; set; } = string.Empty;
        public string MontoPeriodo { get; set; } = string.Empty;
        public string SaldoAnterior { get; set; } = string.Empty;
        public string MontoAvancePago { get; set; } = string.Empty;
        public string ValorPagar { get; set; } = string.Empty;
        public string TotalITBISRetenido { get; set; } = string.Empty;
        public string TotalISRRetencion { get; set; } = string.Empty;
        public string TotalITBISPercepcion { get; set; } = string.Empty;
        public string TotalISRPercepcion { get; set; } = string.Empty;
    }

    /// <summary>
    /// Item del detalle
    /// </summary>
    public class Item
    {
        public int NumeroLinea { get; set; }
        public string IndicadorFacturacion { get; set; } = string.Empty;
        public string NombreItem { get; set; } = string.Empty;
        public string IndicadorBienoServicio { get; set; } = string.Empty;
        public string DescripcionItem { get; set; } = string.Empty;
        public string CantidadItem { get; set; } = string.Empty;
        public string UnidadMedida { get; set; } = string.Empty;
        public string FechaElaboracion { get; set; } = string.Empty;
        public string FechaVencimientoItem { get; set; } = string.Empty;
        public string PrecioUnitarioItem { get; set; } = string.Empty;
        public string DescuentoMonto { get; set; } = string.Empty;
        public string RecargoMonto { get; set; } = string.Empty;
        public string MontoItem { get; set; } = string.Empty;
    }

    /// <summary>
    /// Forma de pago
    /// </summary>
    public class FormaDePago
    {
        public string FormaPago { get; set; } = string.Empty;
        public string MontoPago { get; set; } = string.Empty;
    }

    /// <summary>
    /// Tabla de formas de pago
    /// </summary>
    public class TablaFormasPago
    {
        public List<FormaDePago> FormaDePago { get; set; } = new();
    }

    /// <summary>
    /// Teléfono del emisor
    /// </summary>
    public class TablaTelefonoEmisor
    {
        public List<string> TelefonoEmisor { get; set; } = new();
    }

    /// <summary>
    /// Impuesto adicional
    /// </summary>
    public class ImpuestoAdicional
    {
        public string TipoImpuesto { get; set; } = string.Empty;
        public string TasaImpuestoAdicional { get; set; } = string.Empty;
        public string MontoImpuestoSelectivoConsumoEspecifico { get; set; } = string.Empty;
        public string MontoImpuestoSelectivoConsumoAdvalorem { get; set; } = string.Empty;
        public string OtrosImpuestosAdicionales { get; set; } = string.Empty;
    }

    /// <summary>
    /// Tabla de impuestos adicionales
    /// </summary>
    public class ImpuestosAdicionales
    {
        public List<ImpuestoAdicional> ImpuestoAdicional { get; set; } = new();
    }

    /// <summary>
    /// Otra moneda
    /// </summary>
    public class OtraMoneda
    {
        public string TipoMoneda { get; set; } = string.Empty;
        public string TipoCambio { get; set; } = string.Empty;
        public string MontoGravadoTotalOtraMoneda { get; set; } = string.Empty;
        public string MontoGravado1OtraMoneda { get; set; } = string.Empty;
        public string MontoGravado2OtraMoneda { get; set; } = string.Empty;
        public string MontoGravado3OtraMoneda { get; set; } = string.Empty;
        public string MontoExentoOtraMoneda { get; set; } = string.Empty;
        public string TotalITBISOtraMoneda { get; set; } = string.Empty;
        public string TotalITBIS1OtraMoneda { get; set; } = string.Empty;
        public string TotalITBIS2OtraMoneda { get; set; } = string.Empty;
        public string TotalITBIS3OtraMoneda { get; set; } = string.Empty;
        public string MontoImpuestoAdicionalOtraMoneda { get; set; } = string.Empty;
        public string MontoTotalOtraMoneda { get; set; } = string.Empty;
    }

    /// <summary>
    /// Información adicional para transporte
    /// </summary>
    public class Transporte
    {
        public string Conductor { get; set; } = string.Empty;
        public string DocumentoTransporte { get; set; } = string.Empty;
        public string Ficha { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;
        public string RutaTransporte { get; set; } = string.Empty;
        public string ZonaTransporte { get; set; } = string.Empty;
        public string NumeroAlbaran { get; set; } = string.Empty;
    }

    /// <summary>
    /// Informaciones adicionales
    /// </summary>
    public class InformacionesAdicionales
    {
        public string FechaEmbarque { get; set; } = string.Empty;
        public string NumeroEmbarque { get; set; } = string.Empty;
        public string NumeroContenedor { get; set; } = string.Empty;
        public string NumeroReferencia { get; set; } = string.Empty;
        public string PesoBruto { get; set; } = string.Empty;
        public string PesoNeto { get; set; } = string.Empty;
        public string UnidadPesoBruto { get; set; } = string.Empty;
        public string UnidadPesoNeto { get; set; } = string.Empty;
        public string CantidadBulto { get; set; } = string.Empty;
        public string UnidadBulto { get; set; } = string.Empty;
        public string VolumenBulto { get; set; } = string.Empty;
        public string UnidadVolumen { get; set; } = string.Empty;
    }

    /// <summary>
    /// Encabezado común para eCF 31, 32, 33, 34
    /// </summary>
    public class Encabezado
    {
        public string Version { get; set; } = "1.0";
        public IdDoc IdDoc { get; set; } = new();
        public Emisor Emisor { get; set; } = new();
        public Comprador Comprador { get; set; } = new();
        public Totales Totales { get; set; } = new();
        public InformacionesAdicionales? InformacionesAdicionales { get; set; }
        public Transporte? Transporte { get; set; }
        public OtraMoneda? OtraMoneda { get; set; }
    }
}
