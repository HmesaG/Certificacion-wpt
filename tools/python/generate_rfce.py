#!/usr/bin/env python3
"""
Generador de RFCE (Reporte de Facturas de Consumo Electrónicas)
Lee la hoja 'RFCE' del Excel y genera los XMLs correspondientes
"""

import pandas as pd
import os
import logging
from dotenv import load_dotenv
from generators.rfce_32 import RFC32Generator

# Cargar configuración
load_dotenv()

logging.basicConfig(
    level=logging.INFO,
    format='%(asctime)s - %(name)s - %(levelname)s - %(message)s',
    handlers=[
        logging.FileHandler('rfce_generator.log', encoding='utf-8'),
        logging.StreamHandler()
    ]
)
logger = logging.getLogger(__name__)

# Configuración
EXCEL_FILE = os.getenv('EXCEL_FILE', '130252181-17032026204438.xlsx')
OUTPUT_DIR = 'GeneratedXMLs'
RFCE_SHEET = 'RFCE'

def main():
    logger.info("=" * 60)
    logger.info("GENERADOR DE RFCE - REPORTE FACTURAS DE CONSUMO")
    logger.info("=" * 60)
    
    # Leer Excel - Hoja RFCE
    logger.info(f"Leyendo hoja '{RFCE_SHEET}' del archivo: {EXCEL_FILE}")
    try:
        df = pd.read_excel(EXCEL_FILE, sheet_name=RFCE_SHEET, dtype=str)
        logger.info(f"{len(df)} registros encontrados")
    except Exception as e:
        logger.error(f"No se pudo leer la hoja RFCE: {str(e)}")
        return False
    
    # Generar XMLs
    logger.info(f"\nGenerando XMLs RFCE en: {OUTPUT_DIR}/")
    os.makedirs(OUTPUT_DIR, exist_ok=True)
    
    generated_files = []
    errores = []
    
    for idx, row in df.iterrows():
        encf = row.get('ENCF', f'RFCE32000000000{idx+1}')
        
        logger.debug(f"Procesando {encf}")
        
        try:
            # Crear generador RFCE
            generator = RFC32Generator(row)
            
            # Generar XML
            rfce_xml = generator.generate()
            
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
