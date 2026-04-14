#!/usr/bin/env python3
"""
Generador de XMLs para DGII - Versión Modular por Tipo de Comprobante
Cada tipo de ECF usa su propio generador según el XSD correspondiente
"""

import pandas as pd
import os
import logging
from dotenv import load_dotenv
from generators import ECFGeneratorFactory

# Cargar configuración
load_dotenv()

logging.basicConfig(
    level=logging.INFO,
    format='%(asctime)s - %(name)s - %(levelname)s - %(message)s',
    handlers=[
        logging.FileHandler('dgii_generator.log', encoding='utf-8'),
        logging.StreamHandler()
    ]
)
logger = logging.getLogger(__name__)

# Configuración
EXCEL_FILE = os.getenv('EXCEL_FILE', r'e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt\Documentos\Simulacion\130252181-20032026171029-Simulacion-BackUp.xlsx')
OUTPUT_DIR = 'GeneratedXMLs'

def is_empty(val):
    """Verifica si un valor está vacío"""
    if pd.isna(val) or val == "nan" or val == "#e" or str(val).strip() == "":
        return True
    return False

def main():
    logger.info("=" * 60)
    logger.info("GENERADOR DE XMLs PARA DGII - ARQUITECTURA MODULAR")
    logger.info("=" * 60)
    
    # Leer Excel
    logger.info(f"Leyendo archivo: {EXCEL_FILE}")
    try:
        df = pd.read_excel(EXCEL_FILE, sheet_name='ECF', dtype=str)
        logger.info(f"{len(df)} registros encontrados")
    except Exception as e:
        logger.error(f"No se pudo leer el Excel: {str(e)}")
        return
    
    # Agrupar por tipo de comprobante
    tipos_count = df['TipoeCF'].value_counts()
    logger.info("Comprobantes por tipo:")
    for tipocf, count in tipos_count.items():
        logger.info(f"  ECF-{tipocf}: {count}")
    
    # Generar XMLs
    logger.info(f"\nGenerando XMLs en: {OUTPUT_DIR}/")
    os.makedirs(OUTPUT_DIR, exist_ok=True)
    
    generated_files = []
    errores = []
    
    for idx, row in df.iterrows():
        tipocf = row.get('TipoeCF', '31')
        encf = row.get('ENCF', f'E{tipocf}000000000001')
        
        if is_empty(encf):
            encf = f'E{tipocf}000000000001'
        
        logger.debug(f"Procesando {encf} (Tipo: {tipocf})")
        
        try:
            # Crear generador específico para este tipo
            generator = ECFGeneratorFactory.create(tipocf, row)
            
            # Generar XML
            ecf_xml = generator.generate()
            
            # Guardar XML
            filepath = generator.save(OUTPUT_DIR)
            generated_files.append(filepath)
            
        except Exception as e:
            logger.error(f"Error generando {encf}: {str(e)}")
            errores.append({
                'fila': idx + 1,
                'encf': encf,
                'error': str(e)
            })
    
    # Resumen
    logger.info("=" * 60)
    logger.info("RESUMEN")
    logger.info("=" * 60)
    logger.info(f"Total procesados: {len(df)}")
    logger.info(f"✓ Generados: {len(generated_files)}")
    logger.info(f"✗ Errores: {len(errores)}")
    
    if errores:
        logger.warning("\nERRORES:")
        for err in errores:
            logger.warning(f"  {err['encf']} (Fila {err['fila']}): {err['error']}")
    
    logger.info("=" * 60)
    logger.info("FIN DEL PROCESO")
    logger.info("=" * 60)
    
    return len(errores) == 0

if __name__ == "__main__":
    exito = main()
    exit(0 if exito else 1)
