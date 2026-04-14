# 🛠️ Herramientas del Proyecto — e-CF DGII

Este directorio contiene scripts Python y de shell auxiliares para el flujo de certificación.

---

## Estructura

```
tools/
├── python/
│   ├── generators/              # Generadores modulares de XML e-CF por tipo
│   ├── firmar_y_validar_todos.py  # Firma y valida todos los XMLs localmente
│   ├── generate_modular.py       # Generación modular por tipo de ECF
│   ├── generate_rfce.py          # Generación de RFCEs (Aprobación Comercial)
│   ├── generate_simulated_xmls.py # XMLs de simulación para pruebas
│   └── requirements.txt           # Dependencias Python (lxml, requests, openpyxl)
└── scripts/
    ├── generar_firmar_validar.bat  # Flujo completo en Windows (.bat)
    └── run-tests.ps1               # Tests de integración PowerShell
```

---

## Requisitos Python

```bash
cd tools/python
pip install -r requirements.txt
```

**Dependencias:**
- `lxml` — firma y manipulación XML
- `requests` — llamadas HTTP a DGII
- `openpyxl` — lectura del Excel de simulación

---

## Scripts disponibles

### `generate_modular.py`
Genera XMLs e-CF tipados (E31, E32, E33, E34, E41, E43, E44, E45, E47) desde el Excel de casos.
```bash
python tools/python/generate_modular.py
```

### `firmar_y_validar_todos.py`
Firma digitalmente todos los XMLs en `GeneratedXMLs/` y los valida contra XSD DGII.
```bash
python tools/python/firmar_y_validar_todos.py
```

### `generate_rfce.py`
Genera RFCEs (documentos de Aprobación Comercial) para responder a facturas recibidas.
```bash
python tools/python/generate_rfce.py
```

### `run-tests.ps1` (PowerShell)
Ejecuta el conjunto de pruebas de integración contra el ambiente de certificación DGII.
```powershell
.\tools\scripts\run-tests.ps1
```

---

> ⚠️ Estos scripts son auxiliares de desarrollo. El flujo principal de producción corre en el API .NET.
