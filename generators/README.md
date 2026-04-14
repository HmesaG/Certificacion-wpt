# 🏗️ Arquitectura Modular - Generadores DGII por Tipo

## 📋 Descripción

Cada tipo de comprobante electrónico (ECF) tiene su propio generador basado en el XSD correspondiente de la DGII.

## 📁 Estructura

```
generators/
├── __init__.py           # Paquete
├── ecf_base.py           # Clase base con lógica común
├── ecf_31.py             # Generador para ECF-31 (Crédito Fiscal)
├── ecf_32.py             # Generador para ECF-32 (Consumo)
├── factory.py            # Factory para crear generadores
└── (futuros)
    ├── ecf_33.py         # Nota de Débito
    ├── ecf_34.py         # Nota de Crédito
    ├── ecf_41.py         # Compras
    └── ...
```

## 🚀 Uso

### Generar XMLs

```bash
python generate_modular.py
```

Este script:
1. Lee el Excel
2. Agrupa por tipo de comprobante
3. Usa el generador específico para cada tipo
4. Guarda los XMLs en `GeneratedXMLs/`

### Agregar Nuevo Tipo

1. Crear `generators/ecf_XX.py`:

```python
import xml.etree.ElementTree as ET
from .ecf_base import ECFGenerator, create_element, format_date

class ECFXXGenerator(ECFGenerator):
    XSD_FILE = "e-CF XX v.1.0.xsd"
    TIPO_ECF = "XX"
    
    def _add_id_doc(self):
        iddoc = ET.SubElement(self.encabezado, "IdDoc")
        # Orden EXACTO según XSD
        create_element(iddoc, "TipoeCF", "XX")
        create_element(iddoc, "eNCF", self.row.get('ENCF'))
        # ... más campos según XSD
```

2. Registrar en `generators/factory.py`:

```python
GENERATORS = {
    '31': ECF31Generator,
    '32': ECF32Generator,
    'XX': ECFXXGenerator,  # Agregar nuevo
}
```

3. Exportar en `generators/__init__.py`:

```python
from .ecf_XX import ECFXXGenerator

__all__ = [
    'ECFGenerator',
    'ECF31Generator',
    'ECF32Generator',
    'ECFXXGenerator',
    'ECFGeneratorFactory',
]
```

## 📊 Tipos Soportados

| Tipo | Descripción | XSD | Estado |
|------|-------------|-----|--------|
| **31** | Factura Crédito Fiscal | e-CF 31 v.1.0.xsd | ✅ Implementado |
| **32** | Factura Consumo | e-CF 32 v.1.0.xsd | ✅ Implementado |
| **33** | Nota de Débito | e-CF 33 v.1.0.xsd | ⏳ Pendiente |
| **34** | Nota de Crédito | e-CF 34 v.1.0.xsd | ⏳ Pendiente |
| **41** | Comprobante Compras | e-CF 41 v.1.0.xsd | ⏳ Pendiente |
| **43** | Nota de Entrega | e-CF 43 v.1.0.xsd | ⏳ Pendiente |
| **44** | Gastos Menores | e-CF 44 v.1.0.xsd | ⏳ Pendiente |
| **45** | Regímenes Especiales | e-CF 45 v.1.0.xsd | ⏳ Pendiente |
| **46** | Comprobante Retención | e-CF 46 v.1.0.xsd | ⏳ Pendiente |
| **47** | Comprobante Exterior | e-CF 47 v.1.0.xsd | ⏳ Pendiente |

## 🔧 Clases

### ECFGenerator (Base)

Clase abstracta con métodos comunes:
- `_add_encabezado()` - Estructura base del encabezado
- `_add_emisor()` - Información del emisor (común)
- `_add_comprador()` - Información del comprador (común)
- `_add_totales()` - Totales (común)
- `_add_detalles_items()` - Items (común)
- `_add_fecha_hora_firma()` - Fecha de firma (común)
- `generate()` - Genera XML completo
- `save(output_dir)` - Guarda XML en archivo

### ECFXXGenerator (Específico)

Cada tipo implementa:
- `XSD_FILE` - Nombre del archivo XSD
- `TIPO_ECF` - Código del tipo
- `_add_id_doc()` - **CRÍTICO**: Orden exacto según XSD

## 📝 Consideraciones

### Orden de Elementos

El orden de los elementos en `IdDoc` es **CRÍTICO** y debe coincidir exactamente con el XSD.

Ejemplo ECF-31:
```xml
<IdDoc>
  <TipoeCF>31</TipoeCF>
  <eNCF>E310000000001</eNCF>
  <FechaVencimientoSecuencia>31-12-2026</FechaVencimientoSecuencia>
  <IndicadorEnvioDiferido>...</IndicadorEnvioDiferido>
  <IndicadorMontoGravado>...</IndicadorMontoGravado>
  <IndicadorServicioTodoIncluido>...</IndicadorServicioTodoIncluido>
  <TipoIngresos>01</TipoIngresos>
  <TipoPago>1</TipoPago>
  <!-- ... más campos ... -->
</IdDoc>
```

Ejemplo ECF-32 (NOTA: NO lleva FechaVencimientoSecuencia):
```xml
<IdDoc>
  <TipoeCF>32</TipoeCF>
  <eNCF>E320000000002</eNCF>
  <IndicadorEnvioDiferido>...</IndicadorEnvioDiferido>
  <IndicadorMontoGravado>...</IndicadorMontoGravado>
  <IndicadorServicioTodoIncluido>...</IndicadorServicioTodoIncluido>
  <TipoIngresos>01</TipoIngresos>
  <TipoPago>1</TipoPago>
  <!-- ... más campos ... -->
</IdDoc>
```

### Secciones Adicionales

Algunos tipos requieren secciones adicionales:
- **ECF-33, ECF-34**: `InformacionReferencia` (requerido)
- **Algunos tipos**: `Subtotales`, `DescuentosORecargos`, `Paginacion`

Estas secciones se implementan en `_add_secciones_adicionales()`.

## 🧪 Validación

Después de generar, firmar y validar:

```bash
# Firmar
dotnet run --project FacturacionDGII/FacturacionDGII.Tools -- sign GeneratedXMLs/130252181E310000000001.xml Certificado/cert.p12 password

# Validar contra XSD
dotnet run --project FacturacionDGII/FacturacionDGII.Tools -- validate-xsd GeneratedXMLs/130252181E310000000001_signed.xml
```

## 📚 Referencias

- XSDs en carpeta `XSD/`
- Documentación DGII: https://dgii.gov.do/fe/

---

**Última actualización:** Marzo 2026
**Versión:** 1.0.0
