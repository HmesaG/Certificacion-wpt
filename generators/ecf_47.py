"""
Generador para ECF-47 (Comprobante para Pagos al Exterior Electrónico)
XSD: e-CF 47 v.1.0.xsd
"""

import xml.etree.ElementTree as ET
from .ecf_base import ECFGenerator, create_element, format_date, is_empty


class ECF47Generator(ECFGenerator):
    """Generador para ECF-47 - Comprobante para Pagos al Exterior"""

    XSD_FILE = "e-CF 47 v.1.0.xsd"
    TIPO_ECF = "47"

    def _add_id_doc(self):
        """IdDoc para ECF-47 según XSD"""
        iddoc = ET.SubElement(self.encabezado, "IdDoc")

        # Orden EXACTO según XSD e-CF 47 v.1.0.xsd
        create_element(iddoc, "TipoeCF", "47")
        create_element(iddoc, "eNCF", self.row.get('ENCF'))
        create_element(iddoc, "FechaVencimientoSecuencia", format_date(self.row.get('FechaVencimientoSecuencia')), default_val="31-12-2026")
        create_element(iddoc, "IndicadorMontoGravado", self.row.get('IndicadorMontoGravado'))
        create_element(iddoc, "FechaLimitePago", format_date(self.row.get('FechaLimitePago')))
        create_element(iddoc, "TerminoPago", self.row.get('TerminoPago'))
        create_element(iddoc, "TipoCuentaPago", self.row.get('TipoCuentaPago'))
        create_element(iddoc, "NumeroCuentaPago", self.row.get('NumeroCuentaPago'))
        create_element(iddoc, "BancoPago", self.row.get('BancoPago'))
        create_element(iddoc, "TotalPaginas", self.row.get('TotalPaginas'))

    def _add_emisor(self):
        """Emisor para ECF-47 según XSD"""
        emisor = ET.SubElement(self.encabezado, "Emisor")
        create_element(emisor, "RNCEmisor", self.row.get('RNCEmisor'), default_val="130252181")
        create_element(emisor, "RazonSocialEmisor", self.row.get('RazonSocialEmisor'), default_val="DOCUMENTOS ELECTRONICOS DE 02")
        create_element(emisor, "NombreComercial", self.row.get('NombreComercial'), default_val="DOCUMENTOS ELECTRONICOS DE 02")
        create_element(emisor, "Sucursal", self.row.get('Sucursal'))
        create_element(emisor, "DireccionEmisor", self.row.get('DireccionEmisor'), default_val="AVE. ISABEL AGUIAR NO. 269, ZONA INDUSTRIAL DE HERRERA")
        create_element(emisor, "Municipio", self.row.get('Municipio'), pad_zero=6, default_val="010100")
        create_element(emisor, "Provincia", self.row.get('Provincia'), pad_zero=6, default_val="010000")
        create_element(emisor, "CorreoEmisor", self.row.get('CorreoEmisor'), default_val="DOCUMENTOSELECTRONICOSDE0612345678969789+9000000000000000000000000000001@123.COM")
        create_element(emisor, "WebSite", self.row.get('WebSite'), default_val="www.facturaelectronica.com")
        create_element(emisor, "NumeroFacturaInterna", self.row.get('NumeroFacturaInterna'), default_val="123456789016")
        create_element(emisor, "NumeroPedidoInterno", self.row.get('NumeroPedidoInterno'), default_val="123456789016")
        create_element(emisor, "InformacionAdicionalEmisor", self.row.get('InformacionAdicionalEmisor'))
        create_element(emisor, "FechaEmision", format_date(self.row.get('FechaEmision')))

    def _add_comprador(self):
        """Comprador para ECF-47 según XSD"""
        comprador = ET.SubElement(self.encabezado, "Comprador")
        create_element(comprador, "IdentificadorExtranjero", self.row.get('IdentificadorExtranjero'))
        create_element(comprador, "RazonSocialComprador", self.row.get('RazonSocialComprador'))

    def _add_detalles_items(self):
        """Agrega detalles de items con Retencion (requerido para ECF-47)"""
        detalles = ET.SubElement(self.ecf, "DetallesItems")
        items_found = 0

        for i in range(1, 63):
            nome_col = f"NombreItem[{i}]"
            if nome_col in self.row and not is_empty(self.row[nome_col]):
                items_found += 1
                item = ET.SubElement(detalles, "Item")

                # Orden EXACTO según XSD e-CF 47 v.1.0.xsd
                create_element(item, "NumeroLinea", str(items_found))
                create_element(item, "IndicadorFacturacion",
                              self.row.get(f"IndicadorFacturacion[{i}]"), default_val="1")

                # Retencion (REQUERIDO para ECF-47)
                retencion = ET.SubElement(item, "Retencion")
                create_element(retencion, "IndicadorAgenteRetencionoPercepcion",
                              self.row.get(f"IndicadorAgenteRetencionoPercepcion[{i}]"), default_val="1")
                create_element(retencion, "MontoITBISRetenido", self.row.get(f"MontoITBISRetenido[{i}]"))
                create_element(retencion, "MontoISRRetenido", self.row.get(f"MontoISRRetenido[{i}]"))

                create_element(item, "NombreItem", self.row[nome_col])
                create_element(item, "IndicadorBienoServicio",
                              self.row.get(f"IndicadorBienoServicio[{i}]"), default_val="2")
                create_element(item, "CantidadItem", self.row.get(f"CantidadItem[{i}]"), default_val="1.00")
                create_element(item, "UnidadMedida", self.row.get(f"UnidadMedida[{i}]"), default_val="43")
                create_element(item, "FechaElaboracion", format_date(self.row.get(f"FechaElaboracion[{i}]")))
                create_element(item, "FechaVencimientoItem", format_date(self.row.get(f"FechaVencimientoItem[{i}]")))
                create_element(item, "PrecioUnitarioItem", self.row.get(f"PrecioUnitarioItem[{i}]"), default_val="0")
                create_element(item, "DescuentoMonto", self.row.get(f"DescuentoMonto[{i}]"))
                create_element(item, "RecargoMonto", self.row.get(f"RecargoMonto[{i}]"))
                create_element(item, "MontoItem", self.row.get(f"MontoItem[{i}]"), default_val="0")
