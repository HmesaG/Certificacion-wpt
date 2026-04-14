"""
Generador para ECF-46 (Comprobante de Retención Electrónico)
XSD: e-CF 46 v.1.0.xsd
"""

import xml.etree.ElementTree as ET
from .ecf_base import ECFGenerator, create_element, format_date


class ECF46Generator(ECFGenerator):
    """Generador para ECF-46 - Comprobante de Turismo"""
    
    XSD_FILE = "e-CF 46 v.1.0.xsd"
    TIPO_ECF = "46"
    
    def _add_id_doc(self):
        """IdDoc para ECF-46 según XSD"""
        iddoc = ET.SubElement(self.encabezado, "IdDoc")
        
        # Orden EXACTO según XSD e-CF 46 v.1.0.xsd
        create_element(iddoc, "TipoeCF", "46")
        create_element(iddoc, "eNCF", self.row.get('ENCF'))
        create_element(iddoc, "FechaVencimientoSecuencia", format_date(self.row.get('FechaVencimientoSecuencia')), default_val="31-12-2026")
        create_element(iddoc, "IndicadorEnvioDiferido", self.row.get('IndicadorEnvioDiferido'))
        create_element(iddoc, "TipoIngresos", self.row.get('TipoIngresos'), default_val="01", pad_zero=2)
        create_element(iddoc, "TipoPago", self.row.get('TipoPago'), default_val="1")
        create_element(iddoc, "FechaLimitePago", format_date(self.row.get('FechaLimitePago')))
        create_element(iddoc, "TerminoPago", self.row.get('TerminoPago'))

    def _add_emisor(self):
        """Emisor para ECF-46 con datos maestros del ambiente DGII"""
        emisor = ET.SubElement(self.encabezado, "Emisor")
        create_element(emisor, "RNCEmisor", self.row.get('RNCEmisor'), default_val="130252181")
        create_element(emisor, "RazonSocialEmisor", self.row.get('RazonSocialEmisor'), default_val="DOCUMENTOS ELECTRONICOS DE 02")
        create_element(emisor, "NombreComercial", self.row.get('NombreComercial'), default_val="DOCUMENTOS ELECTRONICOS DE 02")
        create_element(emisor, "DireccionEmisor", self.row.get('DireccionEmisor'), default_val="AVE. ISABEL AGUIAR NO. 269, ZONA INDUSTRIAL DE HERRERA")
        create_element(emisor, "Municipio", self.row.get('Municipio'), pad_zero=6, default_val="010100")
        create_element(emisor, "Provincia", self.row.get('Provincia'), pad_zero=6, default_val="010000")
        create_element(emisor, "CorreoEmisor", self.row.get('CorreoEmisor'), default_val="DOCUMENTOSELECTRONICOSDE0612345678969789+9000000000000000000000000000001@123.COM")
        create_element(emisor, "WebSite", self.row.get('WebSite'), default_val="www.facturaelectronica.com")
        create_element(emisor, "CodigoVendedor", self.row.get('CodigoVendedor'), default_val="AA0000000100000000010000000002000000000300000000050000000006")
        create_element(emisor, "NumeroFacturaInterna", self.row.get('NumeroFacturaInterna'), default_val="123456789016")
        create_element(emisor, "NumeroPedidoInterno", self.row.get('NumeroPedidoInterno'), default_val="123456789016")
        create_element(emisor, "FechaEmision", format_date(self.row.get('FechaEmision')))

    def _add_comprador(self):
        """Comprador para ECF-46 según XSD"""
        comprador = ET.SubElement(self.encabezado, "Comprador")
        create_element(comprador, "RNCComprador", self.row.get('RNCComprador'))
        create_element(comprador, "RazonSocialComprador", self.row.get('RazonSocialComprador'))
        create_element(comprador, "ContactoComprador", self.row.get('ContactoComprador'))
        create_element(comprador, "CorreoComprador", self.row.get('CorreoComprador'))
        create_element(comprador, "DireccionComprador", self.row.get('DireccionComprador'))
        create_element(comprador, "MunicipioComprador", self.row.get('MunicipioComprador'), pad_zero=6)
        create_element(comprador, "ProvinciaComprador", self.row.get('ProvinciaComprador'), pad_zero=6)
        create_element(comprador, "FechaEntrega", format_date(self.row.get('FechaEntrega')))
        create_element(comprador, "ContactoEntrega", self.row.get('ContactoEntrega'))
        create_element(comprador, "DireccionEntrega", self.row.get('DireccionEntrega'))
        create_element(comprador, "TelefonoAdicional", self.row.get('TelefonoAdicional'))
        create_element(comprador, "FechaOrdenCompra", format_date(self.row.get('FechaOrdenCompra')))
        create_element(comprador, "NumeroOrdenCompra", self.row.get('NumeroOrdenCompra'))
        create_element(comprador, "CodigoInternoComprador", self.row.get('CodigoInternoComprador'))
        create_element(comprador, "ResponsablePago", self.row.get('ResponsablePago'))
        create_element(comprador, "InformacionAdicionalComprador", self.row.get('InformacionAdicionalComprador'))
