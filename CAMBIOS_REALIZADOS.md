# 🔄 Limpieza y Consolidación del Proyecto - Marzo 2026

## Resumen de Cambios

Se ha realizado una **consolidación completa** del proyecto para eliminar código duplicado y establecer un flujo único y claro.

---

## 📁 Archivos Movidos a Archive_Legacy/

Los siguientes archivos fueron movidos a `Archive_Legacy/` porque son **OBSOLETOS**:

| Archivo | Razón para archivar |
|---------|---------------------|
| `generate_and_send.py` | ❌ Lógica genérica con bugs de orden XSD. No maneja las diferencias entre tipos de ECF. |
| `generate_xmls.py` | ❌ Obsoleto. Reemplazado por `generate_modular.py` con arquitectura modular. |
| `validar_xmls.py` | ❌ Redundante. `firmar_y_validar_todos.py` ya hace firma + validación. |

---

## ✅ Scripts Oficiales (ÚNICOS)

### 1. `generate_modular.py` - Generador de XMLs

**Función:** Genera todos los XMLs desde el Excel usando arquitectura modular.

**Uso:**
```bash
python generate_modular.py
```

**Características:**
- Usa `generators/ecf_*.py` para cada tipo de comprobante
- Cada generator tiene el orden exacto de elementos según su XSD
- Maneja 10 tipos de ECF: 31, 32, 33, 34, 41, 43, 44, 45, 46, 47

**Genera:** `GeneratedXMLs/*.xml` (sin firma)

---

### 2. `firmar_y_validar_todos.py` - Firmar y Validar

**Función:** Firma todos los XMLs generados y los valida contra el XSD correspondiente.

**Uso:**
```bash
python firmar_y_validar_todos.py
```

**Características:**
- Firma usando `FacturacionDGII.Tools` (C# .NET 8)
- Valida contra XSD específico del tipo de ECF
- Genera reporte detallado de errores

**Genera:** `GeneratedXMLs/*_signed.xml` (firmados y válidos)

---

### 3. `generar_firmar_validar.bat` - Script Unificado (RECOMENDADO)

**Función:** Ejecuta todo el flujo en un solo comando.

**Uso:**
```bash
generar_firmar_validar.bat
```

**Características:**
- Ejecuta `generate_modular.py`
- Luego ejecuta `firmar_y_validar_todos.py`
- Manejo de errores integrado
- Ideal para usuarios que quieren un solo comando

---

## 🏗️ Arquitectura Modular (`generators/`)

Cada tipo de ECF tiene su propio generator:

```
generators/
├── ecf_base.py           # Clase base ECFGenerator
├── factory.py            # Factory para crear generators
├── ecf_31.py             # Factura Crédito Fiscal ✅
├── ecf_32.py             # Factura Consumo ✅
├── ecf_33.py             # Nota de Débito ✅
├── ecf_34.py             # Nota de Crédito ✅
├── ecf_41.py             # Comprobante de Compras ✅
├── ecf_43.py             # Nota de Entrega ✅
├── ecf_44.py             # Gastos Menores ✅
├── ecf_45.py             # Regímenes Especiales ✅
├── ecf_46.py             # Comprobante de Retención ✅
└── ecf_47.py             # Comprobante Exterior ✅
```

### Correcciones por Tipo (bugs de orden XSD):

| Tipo | Corrección realizada |
|------|---------------------|
| **ECF-31** | Se agregó `_add_detalles_items()` con orden correcto (Fechas antes de PrecioUnitarioItem) |
| **ECF-34** | Se agregó `IndicadorNotaCredito` en IdDoc |
| **ECF-41** | Se agregó `Retencion` antes de `NombreItem` |
| **ECF-43** | Se omitió `Comprador` (no existe en XSD) |
| **ECF-44** | Se corrigió orden de IdDoc (IndicadorEnvioDiferido, TipoIngresos, etc.) |
| **ECF-47** | Se agregó `Retencion` antes de `NombreItem` |

---

## 📊 Flujo del Proyecto (ÚNICO)

```
┌─────────────────────────────────────────────────────────────┐
│                    FLUJO OFICIAL                             │
├─────────────────────────────────────────────────────────────┤
│                                                              │
│  1. Excel ──▶ generate_modular.py ──▶ XMLs sin firma        │
│                                                              │
│  2. XMLs ──▶ firmar_y_validar_todos.py ──▶ XMLs firmados    │
│                                              + válidos XSD   │
│                                                              │
│  3. XMLs firmados ──▶ Portal Web DGII (subida manual)       │
│                                                              │
└─────────────────────────────────────────────────────────────┘
```

**Comando único (recomendado):**
```bash
generar_firmar_validar.bat
```

---

## 📝 Estado de Validación

**Todos los XMLs (25/25) están válidos según sus XSD correspondientes:**

- ✅ ECF-31: 4 XMLs válidos
- ✅ ECF-32: 6 XMLs válidos
- ✅ ECF-33: 1 XML válido
- ✅ ECF-34: 2 XMLs válidos
- ✅ ECF-41: 2 XMLs válidos
- ✅ ECF-43: 2 XMLs válidos
- ✅ ECF-44: 2 XMLs válidos
- ✅ ECF-45: 2 XMLs válidos
- ✅ ECF-46: 2 XMLs válidos
- ✅ ECF-47: 2 XMLs válidos

---

## 🚀 Cómo Usar el Proyecto (Guía Rápida)

### Opción A: Script Unificado (RECOMENDADO)

```bash
# Un solo comando para todo
generar_firmar_validar.bat
```

### Opción B: Comandos Separados

```bash
# Paso 1: Generar XMLs
python generate_modular.py

# Paso 2: Firmar y validar
python firmar_y_validar_todos.py
```

### Opción C: Comandos Manuales (avanzado)

```bash
# Generar
python generate_modular.py

# Firmar un XML específico
dotnet run --project FacturacionDGII/FacturacionDGII.Tools -- sign GeneratedXMLs/archivo.xml Certificado/cert.p12 password

# Validar un XML específico
dotnet run --project FacturacionDGII/FacturacionDGII.Tools -- validate-xsd GeneratedXMLs/archivo_signed.xml
```

---

## 📌 Notas Importantes

1. **NO usar scripts en Archive_Legacy/** - Están obsoletos y tienen bugs
2. **Siempre validar contra XSD** antes de enviar a DGII
3. **Los XMLs firmados** están en `GeneratedXMLs/*_signed.xml`
4. **El envío a DGII** se hace manualmente vía portal web (no hay API pública documentada)

---

## 📞 Troubleshooting

### Error: "XML inválido según esquema XSD"

**Causa:** El orden de los elementos no coincide con el XSD.

**Solución:** Usar `generate_modular.py` que tiene el orden correcto para cada tipo.

### Error: "Certificate not found"

**Causa:** Ruta incorrecta del certificado.

**Solución:** Verificar que `CERT_PATH` en `.env` apunte al archivo `.p12` correcto.

### Error: "No RSA private key found"

**Causa:** Certificado sin clave privada exportable.

**Solución:** Usar un certificado con clave privada exportable.

---

**Fecha de consolidación:** Marzo 2026  
**Responsable:** Equipo de Desarrollo  
**Estado:** ✅ COMPLETADO Y VALIDADO
