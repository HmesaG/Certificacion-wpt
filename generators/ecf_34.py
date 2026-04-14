"""
Generador para ECF-34 (Nota de Crédito Electrónica)
XSD: e-CF 34 v.1.0.xsd
"""

import xml.etree.ElementTree as ET
from .ecf_base import ECFGenerator, create_element, format_date


class ECF34Generator(ECFGenerator):
    """Generador para ECF-34 - Nota de Crédito"""
    
    XSD_FILE = "e-CF 34 v.1.0.xsd"
    TIPO_ECF = "34"
    
    def _add_id_doc(self):
        """IdDoc para ECF-34 según XSD"""
        iddoc = ET.SubElement(self.encabezado, "IdDoc")

        # Orden EXACTO según XSD e-CF 34 v.1.0.xsd
        create_element(iddoc, "TipoeCF", "34")
        create_element(iddoc, "eNCF", self.row.get('ENCF'))
        create_element(iddoc, "IndicadorNotaCredito", self.row.get('IndicadorNotaCredito'), default_val="1")
        create_element(iddoc, "IndicadorEnvioDiferido", self.row.get('IndicadorEnvioDiferido'))
        create_element(iddoc, "IndicadorMontoGravado", self.row.get('IndicadorMontoGravado'))
        create_element(iddoc, "IndicadorServicioTodoIncluido", self.row.get('IndicadorServicioTodoIncluido'))
        create_element(iddoc, "TipoIngresos", self.row.get('TipoIngresos'), pad_zero=2)
        create_element(iddoc, "TipoPago", self.row.get('TipoPago'), default_val="1")
        create_element(iddoc, "FechaLimitePago", format_date(self.row.get('FechaLimitePago')))
        create_element(iddoc, "FechaDesde", format_date(self.row.get('FechaDesde')))
        create_element(iddoc, "FechaHasta", format_date(self.row.get('FechaHasta')))
        create_element(iddoc, "TotalPaginas", self.row.get('TotalPaginas'))
    
    def _add_secciones_adicionales(self):
        """Agrega InformacionReferencia (requerido para ECF-34)"""
        info_ref = ET.SubElement(self.ecf, "InformacionReferencia")
        create_element(info_ref, "NCFModificado", self.row.get('NCFModificado'))
        create_element(info_ref, "RNCOtroContribuyente", self.row.get('RNCOtroContribuyente'))
        create_element(info_ref, "FechaNCFModificado", format_date(self.row.get('FechaNCFModificado')))
        create_element(info_ref, "CodigoModificacion", self.row.get('CodigoModificacion'))
        create_element(info_ref, "RazonModificacion", self.row.get('RazonModificacion'))
