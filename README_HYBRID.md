# Solucion Hibrida Python + C# para DGII

## Arquitectura

Esta solucion separa responsabilidades por herramienta:

| Tecnologia | Responsabilidad principal |
|------------|---------------------------|
| Python | Leer Excel y generar XMLs e-CF |
| C#/.NET | Firmar, validar XSD y generar RFCE desde XML almacenado |
| API Web | Visualizar documentos, descargar XMLs y operar RFCE |

## Flujo oficial

```text
Excel -> generate_modular.py -> XMLs sin firma
XMLs  -> firmar_y_validar_todos.py -> XMLs firmados y validados
Portal/API -> descarga o envio segun el tipo de documento
```

## Scripts vigentes

### 1. Generar XMLs desde Excel

```bash
python generate_modular.py
```

Genera los XMLs base en `GeneratedXMLs/` usando los generadores de `generators/ecf_*.py`.

### 2. Firmar y validar todos los XMLs

```bash
python firmar_y_validar_todos.py
```

Firma cada XML y lo valida contra su XSD correspondiente.

### 3. Ejecutar todo el flujo

```bash
generar_firmar_validar.bat
```

Es la opcion recomendada para correr el proceso completo.

## RFCE

El RFCE para e-CF 32 se maneja actualmente de dos formas:

1. Desde la API/UI, generando el resumen a partir del XML almacenado.
2. De forma puntual con `generate_rfce.py`, si se necesita trabajar desde la hoja `RFCE` del Excel.

Archivos clave:

- `XSD/RFCE 32 v.1.0.xsd`
- `FacturacionDGII/FacturacionDGII.Infrastructure/Services/ECFService.cs`
- `FacturacionDGII/FacturacionDGII.Api/Controllers/FacturacionController.cs`
- `FacturacionDGII/FacturacionDGII.Api/wwwroot/index.html`

## Comandos utiles

```bash
# Firmar un XML especifico
dotnet run --project FacturacionDGII/FacturacionDGII.Tools -- sign archivo.xml cert.p12 password

# Validar un XML contra XSD
dotnet run --project FacturacionDGII/FacturacionDGII.Tools -- validate-xsd archivo.xml

# Ejecutar tests
powershell -ExecutionPolicy Bypass -File .\run-tests.ps1
```

## Scripts obsoletos

No usar estos scripts como flujo principal:

- `generate_and_send.py`
- `generate_xmls.py`
- `validar_xmls.py`

Fueron reemplazados por la arquitectura modular y por el flujo `generate_modular.py` + `firmar_y_validar_todos.py`.

## Nota de validacion

La generacion de RFCE desde C# ya incluye `FechaHoraFirma` para cumplir el XSD `RFCE 32 v.1.0.xsd`, y cuenta con prueba automatizada en `FacturacionDGII.Tests`.
