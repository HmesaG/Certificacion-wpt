"""
Generador para ECF-43 (Nota de Entrega Electrónica)
XSD: e-CF 43 v.1.0.xsd
"""

import xml.etree.ElementTree as ET
from .ecf_base import ECFGenerator, create_element, format_date, is_empty


class ECF43Generator(ECFGenerator):
    """Generador para ECF-43 - Nota de Entrega"""

    XSD_FILE = "e-CF 43 v.1.0.xsd"
    TIPO_ECF = "43"

    def _add_id_doc(self):
        """IdDoc para ECF-43 según XSD"""
        iddoc = ET.SubElement(self.encabezado, "IdDoc")
        create_element(iddoc, "TipoeCF", "43")
        create_element(iddoc, "eNCF", self.row.get('ENCF'))
        create_element(
            iddoc,
            "FechaVencimientoSecuencia",
            format_date(self.row.get('FechaVencimientoSecuencia')),
            default_val="31-12-2026",
        )
        create_element(iddoc, "TipoPago", self.row.get('TipoPago'), default_val="1")
        create_element(iddoc, "TotalPaginas", self.row.get('TotalPaginas'))

    def _add_emisor(self):
        """Agrega información del emisor con valores base para DGII."""
        emisor = ET.SubElement(self.encabezado, "Emisor")
        create_element(emisor, "RNCEmisor", self.row.get('RNCEmisor'), default_val="130252181")
        create_element(emisor, "RazonSocialEmisor", self.row.get('RazonSocialEmisor'), default_val="DOCUMENTOS ELECTRONICOS DE 02")
        create_element(emisor, "NombreComercial", self.row.get('NombreComercial'), default_val="DOCUMENTOS ELECTRONICOS DE 02")
        create_element(emisor, "Sucursal", self.row.get('Sucursal'))
        create_element(emisor, "DireccionEmisor", self.row.get('DireccionEmisor'), default_val="AVE. ISABEL AGUIAR NO. 269, ZONA INDUSTRIAL DE HERRERA")
        create_element(emisor, "Municipio", self.row.get('Municipio'), pad_zero=6, default_val="010100")
        create_element(emisor, "Provincia", self.row.get('Provincia'), pad_zero=6, default_val="010000")
        create_element(emisor, "CorreoEmisor", self.row.get('CorreoEmisor'))
        create_element(emisor, "WebSite", self.row.get('WebSite'), default_val="www.facturaelectronica.com")
        create_element(emisor, "FechaEmision", format_date(self.row.get('FechaEmision')))

    def _add_detalles_items(self):
        """Agrega los items del ECF-43 con el orden esperado por el XSD."""
        detalles = ET.SubElement(self.ecf, "DetallesItems")
        items_found = 0

        for i in range(1, 63):
            nome_col = f"NombreItem[{i}]"
            if nome_col in self.row and not is_empty(self.row[nome_col]):
                items_found += 1
                item = ET.SubElement(detalles, "Item")
                create_element(item, "NumeroLinea", str(items_found))
                create_element(item, "IndicadorFacturacion", self.row.get(f"IndicadorFacturacion[{i}]"), default_val="1")
                create_element(item, "NombreItem", self.row[nome_col])
                create_element(item, "IndicadorBienoServicio", self.row.get(f"IndicadorBienoServicio[{i}]"), default_val="2")
                create_element(item, "CantidadItem", self.row.get(f"CantidadItem[{i}]"), default_val="1")
                create_element(item, "UnidadMedida", self.row.get(f"UnidadMedida[{i}]"), default_val="43")
                create_element(item, "PrecioUnitarioItem", self.row.get(f"PrecioUnitarioItem[{i}]"), default_val="0")
                create_element(item, "MontoItem", self.row.get(f"MontoItem[{i}]"), default_val="0")

    def _add_comprador(self):
        """ECF-43 NO lleva sección Comprador según XSD."""
        pass
