import os
import xml.etree.ElementTree as ET
from datetime import datetime
import sys

def main():
    try:
        # Config
        src_dir = r"e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt\FacturacionDGII\FacturacionDGII.Api\StoredXMLs"
        dst_dir = r"e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt\FacturacionDGII\FacturacionDGII.Api\StoredXMLsSimulated"

        print(f"Starting script...")
        if not os.path.exists(dst_dir):
            os.makedirs(dst_dir)

        today_str = datetime.now().strftime("%d-%m-%Y")
        rnc_emisor = "130252181"

        files = [f for f in os.listdir(src_dir) if f.endswith(".xml")]

        for filename in files:
            try:
                src_path = os.path.join(src_dir, filename)
                tree = ET.parse(src_path)
                root = tree.getroot()
                
                # Remove Signature if it exists
                for sig in root.findall("{http://www.w3.org/2000/09/xmldsig#}Signature"):
                    root.remove(sig)
                
                encabezado = root.find("Encabezado")
                new_encf = None
                if encabezado is not None:
                    id_doc = encabezado.find("IdDoc")
                    tipo_ecf = id_doc.findtext("TipoeCF") if id_doc is not None else "31"
                    
                    if id_doc is not None:
                        encf_elem = id_doc.find("eNCF")
                        if encf_elem is not None:
                            original_encf = encf_elem.text
                            prefix = original_encf[:3]
                            suffix_str = original_encf[-3:]
                            suffix = int(suffix_str)
                            new_suffix = suffix + 100
                            new_encf = f"{prefix}0000000{new_suffix}"
                            encf_elem.text = new_encf
                        
                        # Update Date
                        emisor = encabezado.find("Emisor")
                        if emisor is not None:
                            fecha_em = emisor.find("FechaEmision")
                            if fecha_em is not None:
                                fecha_em.text = today_str
                    
                    # Totals
                    totales = encabezado.find("Totales")
                    if totales is not None:
                        m_total_elem = totales.find("MontoTotal")
                        if m_total_elem is not None:
                            val = float(m_total_elem.text)
                            new_val = round(val * 1.15, 2)
                            
                            # Keep 2 high and 4 low for type 32
                            if tipo_ecf == "32":
                                if filename in ["130252181E320000000002.xml", "130252181E320000000006.xml"]:
                                    print(f"Keeping {filename} (tipo 32) high: {new_val}")
                                else:
                                    if new_val >= 250000:
                                        new_val = 249000.00
                                        print(f"Adjusting {filename} (tipo 32) TO 249k for RFCE.")
                            
                            m_total_elem.text = f"{new_val:.2f}"
                            
                            # Items
                            dets = root.find("DetallesItems")
                            if dets is not None:
                                for item in dets.findall("Item"):
                                    m_item = item.find("MontoItem")
                                    if m_item is not None:
                                        m_item.text = m_total_elem.text
                                        prec = item.find("PrecioUnitarioItem")
                                        if prec is not None: prec.text = m_total_elem.text
                                        cant = item.find("CantidadItem")
                                        if cant is not None: cant.text = "1.00"
                                        break # Just first item

                if not new_encf:
                    new_encf = filename.replace(".xml", "_sim")

                new_filename = f"{rnc_emisor}{new_encf}.xml"
                dst_path = os.path.join(dst_dir, new_filename)
                tree.write(dst_path, encoding="utf-8", xml_declaration=True)
                print(f"Generated: {new_filename}")
            except Exception as e:
                print(f"Failed to process {filename}: {e}")

        print("Finished successfully.")
    except Exception as e:
        print(f"GLOBAL ERROR: {e}")

if __name__ == "__main__":
    main()
