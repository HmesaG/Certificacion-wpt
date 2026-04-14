"""
Generador para RFCE-32 (Reporte de Facturas de Consumo Electrónicas ≤250Mil)
XSD: RFCE 32 v.1.0.xsd
Nota: Este es un REPORTE consolidado, NO una factura individual
"""

import xml.etree.ElementTree as ET
from .ecf_base import ECFGenerator, create_element, format_date, indent_xml
import os


class RFC32Generator(ECFGenerator):
    """Generador para RFCE-32 - Reporte de Facturas de Consumo"""
    
    XSD_FILE = "RFCE 32 v.1.0.xsd"
    TIPO_ECF = "RFCE32"
    
    def generate(self):
        """Genera el XML completo para RFCE"""
        self.ecf = ET.Element("RFCE")  # Nota: Elemento raíz es RFCE, no ECF
        self._add_encabezado()
        self._add_fecha_hora_firma()
        return self.ecf
    
    def _add_encabezado(self):
        """Encabezado para RFCE-32 según XSD"""
        enc = ET.SubElement(self.ecf, "Encabezado")
        ET.SubElement(enc, "Version").text = "1.0"
        self._add_id_doc(enc)
        self._add_emisor(enc)
        self._add_comprador(enc)
        self._add_totales(enc)
        self._add_codigo_seguridad(enc)
    
    def _add_id_doc(self, enc):
        """IdDoc para RFCE-32 - ESTRUCTURA SIMPLIFICADA"""
        iddoc = ET.SubElement(enc, "IdDoc")
        
        # Orden EXACTO según XSD RFCE 32 v.1.0.xsd
        create_element(iddoc, "TipoeCF", self.row.get('TipoeCF'), default_val="32")
        create_element(iddoc, "eNCF", self.row.get('ENCF'))
        create_element(iddoc, "TipoIngresos", self.row.get('TipoIngresos'), default_val="01", pad_zero=2)
        create_element(iddoc, "TipoPago", self.row.get('TipoPago'), default_val="1")
        
        # TablaFormasPago (opcional)
        self._add_tabla_formas_pago(iddoc)
    
    def _add_tabla_formas_pago(self, iddoc):
        """Agrega TablaFormasPago si hay datos"""
        formas_pago = []
        
        for i in range(1, 8):
            forma = self.row.get(f'FormaPago[{i}]')
            monto = self.row.get(f'MontoPago[{i}]')
            
            if not is_empty(forma) and not is_empty(monto):
                formas_pago.append({'forma': forma, 'monto': monto})
        
        if formas_pago:
            tabla = ET.SubElement(iddoc, "TablaFormasPago")
            for fp in formas_pago:
                forma_de_pago = ET.SubElement(tabla, "FormaDePago")
                create_element(forma_de_pago, "FormaPago", fp['forma'])
                create_element(forma_de_pago, "MontoPago", fp['monto'])
    
    def _add_emisor(self, enc):
        """Emisor para RFCE-32 - SIMPLIFICADO"""
        emisor = ET.SubElement(enc, "Emisor")
        create_element(emisor, "RNCEmisor", self.row.get('RNCEmisor'), default_val="130252181")
        create_element(emisor, "RazonSocialEmisor", self.row.get('RazonSocialEmisor'))
        create_element(emisor, "FechaEmision", format_date(self.row.get('FechaEmision')))
    
    def _add_comprador(self, enc):
        """Comprador para RFCE-32 - SIMPLIFICADO"""
        comprador = ET.SubElement(enc, "Comprador")
        create_element(comprador, "RNCComprador", self.row.get('RNCComprador'))
        create_element(comprador, "IdentificadorExtranjero", self.row.get('IdentificadorExtranjero'))
        create_element(comprador, "RazonSocialComprador", self.row.get('RazonSocialComprador'))
    
    def _add_totales(self, enc):
        """Totales para RFCE-32 según XSD"""
        totales = ET.SubElement(enc, "Totales")
        
        create_element(totales, "MontoGravadoTotal", self.row.get('MontoGravadoTotal'))
        create_element(totales, "MontoGravadoI1", self.row.get('MontoGravadoI1'))
        create_element(totales, "MontoGravadoI2", self.row.get('MontoGravadoI2'))
        create_element(totales, "MontoGravadoI3", self.row.get('MontoGravadoI3'))
        create_element(totales, "MontoExento", self.row.get('MontoExento'))
        create_element(totales, "TotalITBIS", self.row.get('TotalITBIS'))
        create_element(totales, "TotalITBIS1", self.row.get('TotalITBIS1'))
        create_element(totales, "TotalITBIS2", self.row.get('TotalITBIS2'))
        create_element(totales, "TotalITBIS3", self.row.get('TotalITBIS3'))
        create_element(totales, "MontoImpuestoAdicional", self.row.get('MontoImpuestoAdicional'))
        
        # ImpuestosAdicionales (opcional)
        self._add_impuestos_adicionales(totales)
        
        create_element(totales, "MontoTotal", self.row.get('MontoTotal'))
        create_element(totales, "MontoNoFacturable", self.row.get('MontoNoFacturable'))
        create_element(totales, "MontoPeriodo", self.row.get('MontoPeriodo'))
    
    def _add_impuestos_adicionales(self, totales):
        """Agrega ImpuestosAdicionales si hay datos"""
        impuestos = []
        
        for i in range(1, 5):
            tipo = self.row.get(f'TipoImpuesto[{i}]')
            monto_isc_especifico = self.row.get(f'MontoImpuestoSelectivoConsumoEspecifico[{i}]')
            monto_isc_advalorem = self.row.get(f'MontoImpuestoSelectivoConsumoAdvalorem[{i}]')
            otros = self.row.get(f'OtrosImpuestosAdicionales[{i}]')
            
            if not is_empty(tipo):
                impuestos.append({
                    'tipo': tipo,
                    'isc_especifico': monto_isc_especifico,
                    'isc_advalorem': monto_isc_advalorem,
                    'otros': otros
                })
        
        if impuestos:
            imp_adic = ET.SubElement(totales, "ImpuestosAdicionales")
            for imp in impuestos:
                imp_item = ET.SubElement(imp_adic, "ImpuestoAdicional")
                create_element(imp_item, "TipoImpuesto", imp['tipo'])
                create_element(imp_item, "MontoImpuestoSelectivoConsumoEspecifico", imp['isc_especifico'])
                create_element(imp_item, "MontoImpuestoSelectivoConsumoAdvalorem", imp['isc_advalorem'])
                create_element(imp_item, "OtrosImpuestosAdicionales", imp['otros'])
    
    def _add_codigo_seguridad(self, enc):
        """Agrega CodigoSeguridadeCF (requerido)"""
        codigo = self.row.get('CodigoSeguridadeCF', '')
        if is_empty(codigo):
            # Generar código temporal si no existe
            import random
            codigo = f"{random.randint(10000000, 99999999)}"
        
        ET.SubElement(enc, "CodigoSeguridadeCF").text = codigo
    
    def _add_detalles_items(self):
        """RFCE-32 NO lleva DetallesItems - es un reporte consolidado"""
        pass
    
    def _add_secciones_adicionales(self):
        """RFCE-32 NO lleva secciones adicionales"""
        pass
    
    def save(self, output_dir):
        """Guarda el XML en un archivo"""
        xml_str = indent_xml(self.ecf)
        
        rnc_emisor = self.row.get('RNCEmisor', "130252181")
        if is_empty(rnc_emisor):
            rnc_emisor = "130252181"
        
        encf_field = self.row.get('ENCF', '')
        if is_empty(encf_field):
            encf_field = f"E320000000001"
        
        # Nombre de archivo diferente para RFCE
        filename = f"{rnc_emisor}{encf_field}_RFCE.xml"
        filepath = os.path.join(output_dir, filename)
        
        os.makedirs(output_dir, exist_ok=True)
        
        with open(filepath, "w", encoding="utf-8") as f:
            f.write(xml_str)
        
        print(f"RFCE guardado: {filename}")
        return filepath


def is_empty(val):
    """Verifica si un valor está vacío"""
    if val is None or pd.isna(val) or val == "nan" or val == "#e" or str(val).strip() == "":
        return True
    return False


# Importar pandas para is_empty
import pandas as pd
