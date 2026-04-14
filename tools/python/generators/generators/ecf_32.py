"""
Generador para ECF-32 (Factura de Consumo Electrónica)
XSD: e-CF 32 v.1.0.xsd
"""

import xml.etree.ElementTree as ET
from .ecf_base import ECFGenerator, create_element, format_date


class ECF32Generator(ECFGenerator):
    """Generador para ECF-32 - Factura de Consumo"""
    
    XSD_FILE = "e-CF 32 v.1.0.xsd"
    TIPO_ECF = "32"
    
    def _add_id_doc(self):
        """IdDoc para ECF-32 según XSD - NO lleva FechaVencimientoSecuencia"""
        iddoc = ET.SubElement(self.encabezado, "IdDoc")
        
        # Orden EXACTO según XSD e-CF 32 v.1.0.xsd
        # NOTA: ECF-32 NO lleva FechaVencimientoSecuencia
        create_element(iddoc, "TipoeCF", "32")
        create_element(iddoc, "eNCF", self.row.get('ENCF'))
        create_element(iddoc, "IndicadorEnvioDiferido", self.row.get('IndicadorEnvioDiferido'))
        create_element(iddoc, "IndicadorMontoGravado", self.row.get('IndicadorMontoGravado'))
        create_element(iddoc, "IndicadorServicioTodoIncluido", self.row.get('IndicadorServicioTodoIncluido'))
        create_element(iddoc, "TipoIngresos", self.row.get('TipoIngresos'), default_val="01", pad_zero=2)
        create_element(iddoc, "TipoPago", self.row.get('TipoPago'), default_val="1")
        create_element(iddoc, "FechaLimitePago", format_date(self.row.get('FechaLimitePago')))
        create_element(iddoc, "TerminoPago", self.row.get('TerminoPago'))
        create_element(iddoc, "TipoCuentaPago", self.row.get('TipoCuentaPago'))
        create_element(iddoc, "NumeroCuentaPago", self.row.get('NumeroCuentaPago'))
        create_element(iddoc, "BancoPago", self.row.get('BancoPago'))
        create_element(iddoc, "FechaDesde", format_date(self.row.get('FechaDesde')))
        create_element(iddoc, "FechaHasta", format_date(self.row.get('FechaHasta')))
        create_element(iddoc, "TotalPaginas", self.row.get('TotalPaginas'))
