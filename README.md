# 🧾 DGII Certification - Sistema de Comprobantes Electrónicos

Sistema para generar, firmar y validar comprobantes electrónicos (ECF) para la DGII (República Dominicana).

---

## 📋 Tabla de Contenidos

- [Arquitectura](#arquitectura)
- [Requisitos](#requisitos)
- [Inicio Rápido](#inicio-rápido)
- [Comandos](#comandos)
- [Tipos de Comprobantes](#tipos-de-comprobantes)
- [Configuración por Ambiente](#configuración-por-ambiente)
- [Troubleshooting](#troubleshooting)

---

## 🏗️ Arquitectura

```
┌─────────────────────────────────────────────────────────────┐
│                    FLUJO PRINCIPAL                           │
├─────────────────────────────────────────────────────────────┤
│                                                              │
│  Excel ──▶ generate_modular.py ──▶ XML ──▶ firmar_y_validar_todos.py ──▶ DGII
│  (datos)      (generar)         (sin firma)    (firmar+validar)    (portal web)
│
│  generators/ (ecf_31.py, ecf_32.py, ...) - Cada tipo tiene su propio generator
│                                                              │
└─────────────────────────────────────────────────────────────┘
```

### Componentes

| Componente | Tecnología | Función |
|------------|------------|---------|
| `generate_modular.py` | Python | Generar XMLs con arquitectura modular |
| `generators/ecf_*.py` | Python | Generadores específicos por tipo de ECF |
| `firmar_y_validar_todos.py` | Python + C# | Firmar y validar todos los XMLs |
| `FacturacionDGII.Tools` | C# .NET 8 | Herramienta CLI para firmar y validar XSD |

### Estructura del Proyecto

```
Certificacion-wpt/
├── 📄 generate_modular.py          # ✅ Script principal para generar XMLs
├── 📄 firmar_y_validar_todos.py    # ✅ Firmar y validar todos los XMLs
├── 📄 run-tests.ps1                # Script para ejecutar tests
├── 📄 requirements.txt             # Dependencias Python
├── 📁 generators/                  # ✅ Generadores modulares por tipo
│   ├── ecf_31.py                   # Factura Crédito Fiscal
│   ├── ecf_32.py                   # Factura Consumo
│   ├── ecf_33.py                   # Nota de Débito
│   ├── ecf_34.py                   # Nota de Crédito
│   ├── ecf_41.py                   # Comprobante de Compras
│   ├── ecf_43.py                   # Nota de Entrega
│   ├── ecf_44.py                   # Gastos Menores
│   ├── ecf_45.py                   # Regímenes Especiales
│   ├── ecf_46.py                   # Comprobante de Retención
│   ├── ecf_47.py                   # Comprobante Exterior
│   ├── ecf_base.py                 # Clase base
│   └── factory.py                  # Factory para crear generators
├── 📁 Archive_Legacy/              # Scripts obsoletos (NO USAR)
├── 📁 Archive_Scripts/             # Scripts de debugging (NO USAR)
├── 📁 samples/                     # XMLs de ejemplo
├── 📁 GeneratedXMLs/               # XMLs generados
├── 📁 Certificado/                 # Certificados digitales .p12
├── 📁 XSD/                         # Esquemas XSD oficiales DGII
└── 📁 FacturacionDGII/             # Solución .NET
    ├── FacturacionDGII.Tools/      # CLI para firmar/validar
    └── FacturacionDGII.Tests/      # Tests unitarios
```

---

## 🛠️ Requisitos

| Software | Versión | Enlace |
|----------|---------|--------|
| Python | 3.8+ | [python.org](https://www.python.org/downloads/) |
| .NET SDK | 8.0+ | [dotnet.microsoft.com](https://dotnet.microsoft.com/download) |
| Certificado Digital | .p12 | Provisto por DGII |

---

## 🚀 Inicio Rápido

### 1. Clonar/Descargar el proyecto

```bash
cd e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt
```

### 2. Instalar dependencias Python

```bash
pip install -r requirements.txt
```

### 3. Configurar ambiente

```bash
# Copiar plantilla
copy .env.example .env

# Editar .env con tu configuración
notepad .env
```

### 4. Generar XMLs (COMANDO PRINCIPAL)

**Opción A: Script unificado (RECOMENDADO)**

```bash
# Windows - Ejecutar todo en un solo comando
generar_firmar_validar.bat
```

**Opción B: Comandos separados**

```bash
# Paso 1: Generar XMLs
python generate_modular.py

# Paso 2: Firmar y validar XMLs
python firmar_y_validar_todos.py
```

### 6. Comandos manuales (opcionales)

```bash
# Firmar un XML específico
dotnet run --project FacturacionDGII/FacturacionDGII.Tools -- sign GeneratedXMLs/130252181E310000000001.xml Certificado/cert.p12 password

# Validar un XML contra XSD
dotnet run --project FacturacionDGII/FacturacionDGII.Tools -- validate-xsd GeneratedXMLs/130252181E310000000001_signed.xml
```

### 7. Ejecutar tests

```powershell
.\run-tests.ps1
```

---

## 💻 Comandos

### ✅ Comandos Principales (USAR ESTOS)

| Comando | Descripción |
|---------|-------------|
| `python generate_modular.py` | **Generar todos los XMLs** desde Excel |
| `python firmar_y_validar_todos.py` | **Firmar y validar** todos los XMLs generados |

### 🔧 Comandos Manuales (opcionales)

| Comando | Descripción |
|---------|-------------|
| `dotnet run --project FacturacionDGII/FacturacionDGII.Tools -- sign <xml> <cert> <pass>` | Firmar un XML específico |
| `dotnet run --project FacturacionDGII/FacturacionDGII.Tools -- validate-xsd <xml>` | Validar XML contra XSD |

### 📁 Scripts Obsoletos (NO USAR - están en Archive_Legacy/)

| Script | Razón |
|--------|-------|
| `generate_and_send.py` | ❌ Lógica genérica con bugs de orden XSD |
| `generate_xmls.py` | ❌ Obsoleto, reemplazado por generate_modular.py |
| `validar_xmls.py` | ❌ Redundante con firmar_y_validar_todos.py |

---

## 📑 Tipos de Comprobantes

| Código | Tipo | Descripción |
|--------|------|-------------|
| **31** | e-CF | Factura de Crédito Fiscal Electrónica |
| **32** | e-CF | Factura de Consumo Electrónica |
| **33** | e-CF | Nota de Débito Electrónica |
| **34** | e-CF | Nota de Crédito Electrónica |
| **36** | e-CF | Comprobante de Exportaciones |
| **41** | e-CF | Comprobante de Compras |
| **43** | e-CF | Nota de Entrega |
| **44** | e-CF | Comprobante de Gastos Menores |
| **45** | e-CF | Comprobante de Pagos a Cuenta |
| **46** | e-CF | Comprobante de Retención |
| **47** | e-CF | Comprobante de Sustitución |

---

## ⚙️ Configuración por Ambiente

### Archivos .env

| Archivo | Ambiente | Uso |
|---------|----------|-----|
| `.env.test` | Test | Pruebas con certificado de test |
| `.env.cert` | Certificación | Certificación con certificado real |
| `.env.prod` | Producción | Producción (solo personal autorizado) |
| `.env.example` | Plantilla | Copiar para crear tu .env |

### Variables de Entorno

| Variable | Descripción | Ejemplo |
|----------|-------------|---------|
| `EXCEL_FILE` | Archivo Excel con datos | `130252181-17032026204438.xlsx` |
| `CERT_PATH` | Ruta del certificado | `Certificado\cert.p12` |
| `CERT_PASSWORD` | Password del certificado | `tu_password` |
| `DGII_ENV` | Ambiente DGII | `Test`, `Certification`, `Production` |
| `LOG_LEVEL` | Nivel de logging | `DEBUG`, `INFO`, `WARNING`, `ERROR` |
| `LOG_FILE` | Archivo de log | `dgii_generator.log` |

### Cambiar de ambiente

```bash
# Usar ambiente de test
copy .env.test .env

# Usar ambiente de certificación
copy .env.cert .env

# Usar ambiente de producción
copy .env.prod .env
```

---

## 🔧 Troubleshooting

### Errores Comunes

| Error | Causa | Solución |
|-------|-------|----------|
| `XML inválido según esquema XSD` | Campos obligatorios faltantes | Revisar columnas del Excel |
| `Certificate not found` | Ruta incorrecta del certificado | Verificar `CERT_PATH` en `.env` |
| `No RSA private key found` | Certificado sin clave privada exportable | Usar certificado con clave exportable |
| `Timeout al firmar XML` | Proceso lento o bloqueado | Reintentar, verificar antivirus |
| `pip install` falla | Python desactualizado | Actualizar a Python 3.8+ |
| `dotnet` no encontrado | .NET SDK no instalado | Instalar .NET 8.0 SDK |

### Validar XML antes de enviar

```bash
# 1. Validar estructura básica
dotnet run --project FacturacionDGII/FacturacionDGII.Tools -- validate archivo.xml

# 2. Validar contra XSD oficial
dotnet run --project FacturacionDGII/FacturacionDGII.Tools -- validate-xsd archivo.xml

# 3. Verificar firma
dotnet run --project FacturacionDGII/FacturacionDGII.Tools -- sign archivo.xml cert.p12 pass
```

### Logs

Los logs se guardan en:
- `dgii_generator.log` - Python (generación)
- `dgii_cert.log` - Certificación
- `dgii_test.log` - Test

Para ver logs en tiempo real:
```bash
# PowerShell
Get-Content dgii_generator.log -Wait -Tail 50

# CMD
type dgii_generator.log
```

---

## 📞 Soporte

Para problemas con:
- **Certificados**: Contactar DGII
- **Errores de validación**: Revisar logs y troubleshooting
- **Bugs del sistema**: Revisar tests con `.\run-tests.ps1`

---

## 📝 Notas Importantes

1. **Nunca commitear archivos `.env`** - Contienen secrets
2. **Validar siempre contra XSD** antes de enviar a DGII
3. **Mantener backups** de certificados en lugar seguro
4. **Usar ambiente Test** para desarrollo y pruebas
5. **Solo usar Producción** con autorización explícita

---

**Última actualización:** Marzo 2026  
**Versión:** 1.0.0
