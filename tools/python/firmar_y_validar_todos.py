"""
Script para firmar TODOS los XMLs y validar contra XSD
"""

import subprocess
import os
from pathlib import Path

CERT_PATH = r'Certificado\20240703-1500447-A5GFP98SJ.p12'
CERT_PASS = 'Wpt2025001phil'
XML_DIR = 'GeneratedXMLs'

def sign_and_validate_all():
    """Firma y valida todos los XMLs"""
    
    print("=" * 60)
    print("FIRMANDO Y VALIDANDO TODOS LOS XMLs")
    print("=" * 60)
    print()
    
    # Obtener lista de XMLs (excluir los ya firmados)
    xml_files = [f for f in Path(XML_DIR).glob('*.xml') 
                 if '_signed' not in f.stem and f.stem != '130252181E310000000008_signed']
    
    print(f"Total XMLs a firmar: {len(xml_files)}")
    print()
    
    resultados = []
    
    for xml_file in xml_files:
        print(f"Procesando: {xml_file.name}")
        
        # Firmar
        cmd_sign = [
            'dotnet', 'run',
            '--project', 'FacturacionDGII/FacturacionDGII.Tools',
            '--', 'sign',
            str(xml_file),
            CERT_PATH,
            CERT_PASS
        ]
        
        result = subprocess.run(cmd_sign, capture_output=True, text=True)
        
        if result.returncode != 0:
            print(f"  [ERROR] Firma fallida: {result.stderr[:100]}")
            resultados.append({
                'archivo': xml_file.name,
                'estado': 'ERROR_FIRMA',
                'mensaje': result.stderr[:100]
            })
            continue
        
        # Buscar archivo firmado
        signed_file = xml_file.parent / f"{xml_file.stem}_signed.xml"
        
        if not signed_file.exists():
            print(f"  [ERROR] No se encontró archivo firmado")
            resultados.append({
                'archivo': xml_file.name,
                'estado': 'ERROR_NO_FIRMADO',
                'mensaje': 'No se generó archivo _signed.xml'
            })
            continue
        
        # Validar contra XSD
        cmd_validate = [
            'dotnet', 'run',
            '--project', 'FacturacionDGII/FacturacionDGII.Tools',
            '--', 'validate-xsd',
            str(signed_file)
        ]
        
        result = subprocess.run(cmd_validate, capture_output=True, text=True)
        
        if '[OK]' in result.stdout:
            print(f"  [OK] XML válido")
            resultados.append({
                'archivo': xml_file.name,
                'firmado': signed_file.name,
                'estado': 'OK',
                'mensaje': 'XML válido según XSD'
            })
        else:
            print(f"  [ERROR] Validación XSD fallida")
            resultados.append({
                'archivo': xml_file.name,
                'firmado': signed_file.name,
                'estado': 'ERROR_XSD',
                'mensaje': result.stdout[:200]
            })
        
        print()
    
    # Resumen
    print("=" * 60)
    print("RESUMEN")
    print("=" * 60)
    
    ok_count = sum(1 for r in resultados if r['estado'] == 'OK')
    error_count = len(resultados) - ok_count
    
    print(f"Total procesados: {len(resultados)}")
    print(f"[OK] Válidos: {ok_count}")
    print(f"[ERROR] Errores: {error_count}")
    print()
    
    if error_count > 0:
        print("=" * 60)
        print("ERRORES DETALLADOS")
        print("=" * 60)
        for r in resultados:
            if r['estado'] != 'OK':
                print(f"\n{r['archivo']}:")
                print(f"  Estado: {r['estado']}")
                print(f"  Mensaje: {r['mensaje'][:100]}")
    
    print()
    print("=" * 60)
    print("FIN DEL PROCESO")
    print("=" * 60)
    
    return error_count == 0

if __name__ == "__main__":
    exito = sign_and_validate_all()
    exit(0 if exito else 1)
