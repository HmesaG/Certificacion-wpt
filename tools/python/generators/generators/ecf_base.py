"""
Generador de XMLs para DGII - Arquitectura por Tipo de Comprobante
Cada tipo de ECF tiene su propio generador según el XSD correspondiente
"""

import pandas as pd
import xml.etree.ElementTree as ET
from xml.dom import minidom
import datetime
import os
import logging
from dotenv import load_dotenv

# Cargar configuración
load_dotenv()

logging.basicConfig(
    level=logging.INFO,
    format='%(asctime)s - %(name)s - %(levelname)s - %(message)s'
)
logger = logging.getLogger(__name__)


def is_empty(val):
    """Verifica si un valor está vacío"""
    if val is None:
        return True
    val_str = str(val).strip().lower()
    if val_str in ["", "nan", "#e", "none", "null"]:
        return True
    return False


def format_date(val):
    """Formatea fecha a DD-MM-YYYY"""
    if is_empty(val):
        return None
    val_str = str(val).strip()
    if ' ' in val_str:
        val_str = val_str.split(' ')[0]
    if '-' in val_str:
        parts = val_str.split('-')
        if len(parts) == 3 and len(parts[0]) == 4:
            return f"{parts[2]}-{parts[1]}-{parts[0]}"
    return val_str


def create_element(parent, name, value, pad_zero=0, default_val=None, decimals=None):
    """Crea un elemento XML solo si tiene valor"""
    if is_empty(value):
        if default_val is not None:
            value = default_val
        else:
            return None

    el = ET.SubElement(parent, name)
    
    # Manejar formatos numéricos si se requiere
    if decimals is not None:
        try:
            num = float(value)
            str_val = f"{num:.{decimals}f}"
        except:
            str_val = str(value).strip()
    else:
        str_val = str(value).strip()

    if pad_zero > 0 and str_val.isdigit():
        el.text = str_val.zfill(pad_zero)
    else:
        el.text = str_val
    return el


def create_integer_rate_element(parent, name, value, default_val=None):
    """Crea elementos de tasa entera como ITBIS1, ITBIS2 e ITBIS3."""
    if is_empty(value):
        if default_val is not None:
            value = default_val
        else:
            return None

    el = ET.SubElement(parent, name)
    try:
        num = float(value)
        el.text = str(int(num)) if num.is_integer() else str(value).strip()
    except Exception:
        el.text = str(value).strip()
    return el


def indent_xml(elem):
    """Formatea XML con indentación"""
    rough_string = ET.tostring(elem, 'utf-8')
    reparsed = minidom.parseString(rough_string)
    return reparsed.toprettyxml(indent="  ")


class ECFGenerator:
    """Clase base para generadores de ECF"""
    
    XSD_FILE = None
    TIPO_ECF = None
    
    def __init__(self, row):
        self.row = row
        self.ecf = None
        self.encabezado = None
    
    def generate(self):
        """Genera el XML completo"""
        self.ecf = ET.Element("ECF")
        self._add_encabezado()
        self._add_detalles_items()
        self._add_secciones_adicionales()
        self._add_fecha_hora_firma()
        return self.ecf
    
    def _add_encabezado(self):
        """Agrega el encabezado según el tipo de ECF"""
        self.encabezado = ET.SubElement(self.ecf, "Encabezado")
        ET.SubElement(self.encabezado, "Version").text = "1.0"
        self._add_id_doc()
        self._add_emisor()
        self._add_comprador()
        self._add_totales()
    
    def _add_id_doc(self):
        """Agrega IdDoc - DEBE SER IMPLEMENTADO POR CADA TIPO"""
        raise NotImplementedError
    
    def _add_emisor(self):
        """Agrega información del emisor"""
        emisor = ET.SubElement(self.encabezado, "Emisor")
        create_element(emisor, "RNCEmisor", self.row.get('RNCEmisor'), default_val="130252181")
        create_element(emisor, "RazonSocialEmisor", self.row.get('RazonSocialEmisor'), default_val="PHILIPS DIONISIO CONTRERAS REYNOSO")
        create_element(emisor, "NombreComercial", self.row.get('NombreComercial'))
        create_element(emisor, "Sucursal", self.row.get('Sucursal'))
        create_element(emisor, "DireccionEmisor", self.row.get('DireccionEmisor'))
        create_element(emisor, "Municipio", self.row.get('Municipio'), pad_zero=6)
        create_element(emisor, "Provincia", self.row.get('Provincia'), pad_zero=6)
        create_element(emisor, "CorreoEmisor", self.row.get('CorreoEmisor'))
        create_element(emisor, "WebSite", self.row.get('WebSite'))
        create_element(emisor, "ActividadEconomica", self.row.get('ActividadEconomica'))
        create_element(emisor, "CodigoVendedor", self.row.get('CodigoVendedor'))
        create_element(emisor, "NumeroFacturaInterna", self.row.get('NumeroFacturaInterna'))
        create_element(emisor, "NumeroPedidoInterno", self.row.get('NumeroPedidoInterno'))
        create_element(emisor, "ZonaVenta", self.row.get('ZonaVenta'))
        create_element(emisor, "RutaVenta", self.row.get('RutaVenta'))
        create_element(emisor, "InformacionAdicionalEmisor", self.row.get('InformacionAdicionalEmisor'))
        create_element(emisor, "FechaEmision", format_date(self.row.get('FechaEmision')))
    
    def _add_comprador(self):
        """Agrega información del comprador"""
        comprador = ET.SubElement(self.encabezado, "Comprador")
        create_element(comprador, "RNCComprador", self.row.get('RNCComprador'))
        create_element(comprador, "RazonSocialComprador", self.row.get('RazonSocialComprador'))
        create_element(comprador, "ContactoComprador", self.row.get('ContactoComprador'))
        create_element(comprador, "CorreoComprador", self.row.get('CorreoComprador'))
        create_element(comprador, "DireccionComprador", self.row.get('DireccionComprador'))
        create_element(comprador, "MunicipioComprador", self.row.get('MunicipioComprador'), pad_zero=6)
        create_element(comprador, "ProvinciaComprador", self.row.get('ProvinciaComprador'), pad_zero=6)
        create_element(comprador, "FechaEntrega", format_date(self.row.get('FechaEntrega')))
        create_element(comprador, "FechaOrdenCompra", format_date(self.row.get('FechaOrdenCompra')))
        create_element(comprador, "NumeroOrdenCompra", self.row.get('NumeroOrdenCompra'))
        create_element(comprador, "CodigoInternoComprador", self.row.get('CodigoInternoComprador'))
        create_element(comprador, "ResponsablePago", self.row.get('ResponsablePago'))
    
    def _add_totales(self):
        """Agrega totales - COMÚN PARA TODOS LOS TIPOS"""
        totales = ET.SubElement(self.encabezado, "Totales")
        create_element(totales, "MontoGravadoTotal", self.row.get('MontoGravadoTotal'), decimals=2)
        create_element(totales, "MontoGravadoI1", self.row.get('MontoGravadoI1'), decimals=2)
        create_element(totales, "MontoGravadoI2", self.row.get('MontoGravadoI2'), decimals=2)
        create_element(totales, "MontoGravadoI3", self.row.get('MontoGravadoI3'), decimals=2)
        create_element(totales, "MontoExento", self.row.get('MontoExento'), decimals=2)
        create_integer_rate_element(totales, "ITBIS1", self.row.get('ITBIS1'))
        create_integer_rate_element(totales, "ITBIS2", self.row.get('ITBIS2'))
        create_integer_rate_element(totales, "ITBIS3", self.row.get('ITBIS3'))
        create_element(totales, "TotalITBIS", self.row.get('TotalITBIS'), decimals=2)
        create_element(totales, "TotalITBIS1", self.row.get('TotalITBIS1'), decimals=2)
        create_element(totales, "TotalITBIS2", self.row.get('TotalITBIS2'), decimals=2)
        create_element(totales, "TotalITBIS3", self.row.get('TotalITBIS3'), decimals=2)
        create_element(totales, "MontoImpuestoAdicional", self.row.get('MontoImpuestoAdicional'), decimals=2)
        create_element(totales, "MontoTotal", self.row.get('MontoTotal'), decimals=2)
        create_element(totales, "MontoNoFacturable", self.row.get('MontoNoFacturable'), decimals=2)
        create_element(totales, "MontoPeriodo", self.row.get('MontoPeriodo'), decimals=2)
        create_element(totales, "SaldoAnterior", self.row.get('SaldoAnterior'), decimals=2)
        create_element(totales, "MontoAvancePago", self.row.get('MontoAvancePago'), decimals=2)
        create_element(totales, "ValorPagar", self.row.get('ValorPagar'), decimals=2)
        create_element(totales, "TotalITBISRetenido", self.row.get('TotalITBISRetenido'), decimals=2)
        create_element(totales, "TotalISRRetencion", self.row.get('TotalISRRetencion'), decimals=2)
    
    def _add_detalles_items(self):
        """Agrega detalles de items - COMÚN PARA TODOS LOS TIPOS"""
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
                create_element(item, "IndicadorBienoServicio", self.row.get(f"IndicadorBienoServicio[{i}]"), default_val="1")
                create_element(item, "CantidadItem", self.row.get(f"CantidadItem[{i}]"), default_val="1")
                create_element(item, "UnidadMedida", self.row.get(f"UnidadMedida[{i}]"))
                create_element(item, "PrecioUnitarioItem", self.row.get(f"PrecioUnitarioItem[{i}]"), default_val="0.00", decimals=2)
                create_element(item, "MontoItem", self.row.get(f"MontoItem[{i}]"), default_val="0.00", decimals=2)
                create_element(item, "FechaElaboracion", format_date(self.row.get(f"FechaElaboracion[{i}]")))
                create_element(item, "FechaVencimientoItem", format_date(self.row.get(f"FechaVencimientoItem[{i}]")))
    
    def _add_secciones_adicionales(self):
        """Agrega secciones adicionales (Subtotales, InformacionReferencia, etc.)"""
        # Implementar en clases hijas si es necesario
        pass
    
    def _add_fecha_hora_firma(self):
        """Agrega FechaHoraFirma"""
        ET.SubElement(self.ecf, "FechaHoraFirma").text = datetime.datetime.now().strftime("%d-%m-%Y %H:%M:%S")
    
    def save(self, output_dir):
        """Guarda el XML en un archivo"""
        xml_str = indent_xml(self.ecf)
        rnc_emisor = self.row.get('RNCEmisor', "130252181")
        if is_empty(rnc_emisor):
            rnc_emisor = "130252181"
        
        encf_field = self.row.get('ENCF', '')
        if is_empty(encf_field):
            encf_field = f"E{self.TIPO_ECF}000000000001"
        
        filename = f"{rnc_emisor}{encf_field}.xml"
        filepath = os.path.join(output_dir, filename)
        
        os.makedirs(output_dir, exist_ok=True)
        
        with open(filepath, "w", encoding="utf-8") as f:
            f.write(xml_str)
        
        logger.info(f"XML guardado: {filename}")
        return filepath
