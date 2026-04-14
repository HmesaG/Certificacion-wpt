"""
Script para depurar Excel de DGII
Extrae todos los datos del Excel y los guarda en JSON para análisis
"""

import pandas as pd
import json
from pathlib import Path

# Configuración
EXCEL_FILE = '130252181-17032026204438.xlsx'
OUTPUT_FILE = 'excel_debug_data.json'

def extract_excel_data():
    """Extrae datos del Excel para depuración"""
    
    print("=" * 60)
    print("EXTRAYENDO DATOS DEL EXCEL")
    print("=" * 60)
    
    # Leer Excel
    df = pd.read_excel(EXCEL_FILE, sheet_name='ECF', dtype=str)
    
    print(f"[OK] Archivo: {EXCEL_FILE}")
    print(f"[OK] Total filas: {len(df)}")
    print(f"[OK] Total columnas: {len(df.columns)}")
    print()
    
    # Extraer datos por fila
    all_data = []
    
    for idx, row in df.iterrows():
        caso = row.get('CasoPrueba', f'Fila_{idx+1}')
        encf = row.get('ENCF', 'N/A')
        
        # Datos principales
        data = {
            'fila': idx + 1,
            'caso': caso,
            'encf': encf,
            'tipocf': row.get('TipoeCF', ''),
            
            # Totales (CAMPOS CRÍTICOS)
            'totales': {
                'MontoGravadoTotal': row.get('MontoGravadoTotal', ''),
                'MontoGravadoI1': row.get('MontoGravadoI1', ''),
                'MontoGravadoI2': row.get('MontoGravadoI2', ''),
                'MontoGravadoI3': row.get('MontoGravadoI3', ''),
                'MontoExento': row.get('MontoExento', ''),
                'ITBIS1': row.get('ITBIS1', ''),
                'ITBIS2': row.get('ITBIS2', ''),
                'ITBIS3': row.get('ITBIS3', ''),
                'TotalITBIS': row.get('TotalITBIS', ''),
                'TotalITBIS1': row.get('TotalITBIS1', ''),
                'TotalITBIS2': row.get('TotalITBIS2', ''),
                'TotalITBIS3': row.get('TotalITBIS3', ''),
                'MontoTotal': row.get('MontoTotal', ''),
                'MontoPeriodo': row.get('MontoPeriodo', ''),
                'ValorPagar': row.get('ValorPagar', ''),
            },
            
            # Items (primer item)
            'item1': {
                'NombreItem': row.get('NombreItem[1]', ''),
                'CantidadItem': row.get('CantidadItem[1]', ''),
                'PrecioUnitarioItem': row.get('PrecioUnitarioItem[1]', ''),
                'MontoItem': row.get('MontoItem[1]', ''),
                'FechaElaboracion': row.get('FechaElaboracion[1]', ''),
                'FechaVencimientoItem': row.get('FechaVencimientoItem[1]', ''),
            }
        }
        
        all_data.append(data)
        
        # Mostrar resumen de cada fila
        print(f"Fila {idx+1}: {encf} (Tipo: {data['tipocf']})")
        print(f"  MontoGravadoI2: {data['totales']['MontoGravadoI2']}")
        print(f"  MontoExento: {data['totales']['MontoExento']}")
        print(f"  ITBIS2: {data['totales']['ITBIS2']}")
        print(f"  TotalITBIS2: {data['totales']['TotalITBIS2']}")
        print(f"  MontoPeriodo: {data['totales']['MontoPeriodo']}")
        print(f"  ValorPagar: {data['totales']['ValorPagar']}")
        print(f"  FechaElaboracion[1]: {data['item1']['FechaElaboracion']}")
        print(f"  FechaVencimientoItem[1]: {data['item1']['FechaVencimientoItem']}")
        print()
    
    # Guardar en JSON
    output_path = Path(OUTPUT_FILE)
    with open(output_path, 'w', encoding='utf-8') as f:
        json.dump(all_data, f, indent=2, ensure_ascii=False)
    
    print("=" * 60)
    print(f"[OK] Datos guardados en: {OUTPUT_FILE}")
    print("=" * 60)
    
    # Mostrar campos con problemas
    print()
    print("=" * 60)
    print("CAMPOS VACÍOS (#e) POR FILA")
    print("=" * 60)
    
    campos_criticos = [
        'MontoGravadoI2', 'MontoExento', 'ITBIS2', 'TotalITBIS2',
        'MontoPeriodo', 'ValorPagar', 'FechaElaboracion[1]', 
        'FechaVencimientoItem[1]'
    ]
    
    for idx, row in df.iterrows():
        encf = row.get('ENCF', f'Fila_{idx+1}')
        vacios = []
        
        for campo in campos_criticos:
            valor = row.get(campo, '')
            if pd.isna(valor) or valor == '#e' or valor == '':
                vacios.append(campo)
        
        if vacios:
            print(f"\n{encf}:")
            for campo in vacios:
                print(f"  ❌ {campo}: VACÍO")
    
    print()
    print("=" * 60)
    print("FIN DEL REPORTE")
    print("=" * 60)

if __name__ == "__main__":
    extract_excel_data()
