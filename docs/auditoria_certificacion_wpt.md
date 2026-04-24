# 🔍 Auditoría Técnica — FacturacionDGII (Certificacion-wpt)
**Fecha:** 22 de abril de 2026  
**Auditor:** Antigravity AI  
**Scope:** Proyecto completo `e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt`

---

## Resumen Ejecutivo

El sistema es una plataforma .NET 8 para certificación electrónica ante la DGII (República Dominicana). El código demuestra un nivel de madurez intermedio-alto con arquitectura en capas bien definida y separación de flujos ECF/RFCE correctamente implementada. Sin embargo, se identificaron **23 hallazgos** distribuidos en 6 categorías: seguridad, arquitectura, calidad de código, deuda técnica, pruebas y operación.

| Severidad | Cantidad |
|-----------|----------|
| 🔴 Crítico | 3 |
| 🟠 Alto | 6 |
| 🟡 Medio | 9 |
| 🟢 Bajo | 5 |

---

## 1. Seguridad

### 🔴 HAL-001 — API Key vacía en `appsettings.json` (Crítico)
**Archivo:** `FacturacionDGII.Api/appsettings.json` líneas 9–11
```json
"Security": {
  "ApiKey": "",
  "AdminApiKey": "",
  "CertificatePasswordProtectionKey": ""
}
```
**Problema:** Las claves de seguridad están vacías en el archivo base de configuración. El middleware `ApiKeyProtectionMiddleware` detecta esto y en modo **Development** deja todas las rutas `/api` completamente abiertas sin autenticación (línea 46 del middleware).  
**Riesgo:** Si el servidor arranca en modo Development en cualquier entorno no aislado (ej. servidor de certificación accesible desde red), toda la API queda expuesta sin protección.  
**Recomendación:** Forzar que las claves vengan exclusivamente de variables de entorno (`.env.cert`, `.env.prod`) y fallar el arranque (`throw`) si están vacías en cualquier entorno que no sea Development local.

---

### 🔴 HAL-002 — Certificados almacenados en ruta absoluta de disco (Crítico)
**Archivo:** `EmpresasController.cs` línea 182–185
```csharp
var certPath = Path.Combine(certDirectory, certFileName);
await System.IO.File.WriteAllBytesAsync(certPath, certBytes);
empresa.CertificatePath = certPath; // ruta absoluta en BD
```
**Problema:** La ruta absoluta del certificado `.p12` se guarda en la base de datos. Si el servidor se migra o el path cambia, todos los certificados quedan inaccesibles. Además, la carpeta `CompanyData/Empresas/{RNC}/certificados/` dentro del proyecto no está en `.gitignore` de forma explícita, lo que podría exponer certificados en el repositorio.  
**Recomendación:** Almacenar rutas relativas al `ContentRootPath`. Agregar `CompanyData/` al `.gitignore` de forma explícita.

---

### 🔴 HAL-003 — `IsManualB2CNcf` con NCF hardcodeados (Crítico)
**Archivo:** `FacturacionController.cs` líneas 1142–1154
```csharp
return ncf.Equals("E320000000011", ...) || ncf.Equals("E320000000012", ...)
       || ncf.Equals("E320000000014", ...) || ncf.Equals("E320000000015", ...);
```
**Problema:** La lógica de clasificación de documentos B2C/RFCE está hardcodeada con NCF específicos de certificación. Si estos NCF cambian en producción o se agregan nuevos, el sistema silenciosamente los tratará como ECF normal.  
**Riesgo funcional y de certificación.** 
**Recomendación:** Mover este listado a configuración (`appsettings.json`) o determinar el canal por el `TipoeCF` (32 = B2C) en lugar de por NCF individuales.

---

### 🟠 HAL-004 — Contraseña del certificado en texto plano transitorio (Alto)
**Archivo:** `EmpresasController.cs` línea 155, `DgiiTokenService.cs` línea 90
```csharp
// Endpoint recibe password como FormData en texto claro
public async Task<IActionResult> UploadCertificado(int id, IFormFile archivo, [FromForm] string password)
```
**Problema:** La contraseña del certificado viaja como campo de formulario en la petición HTTP. Aunque luego se protege con `ICertificatePasswordProtector`, el log del servidor puede capturar la petición completa con la contraseña en texto plano.  
**Recomendación:** Asegurarse de que el logging de ASP.NET no registre cuerpos de formularios. Considerar envío de la contraseña en header o body JSON con HTTPS obligatorio.

---

### 🟠 HAL-005 — Proxy WPT desactivado con `[NonAction]` pero el código existe (Alto)
**Archivo:** `FacturacionController.cs` líneas 1186–1231
```csharp
[NonAction]
public async Task<IActionResult> ProxyWpt([FromBody] WptProxyRequest request)
```
**Problema:** Existe un método proxy que retransmite peticiones HTTP arbitrarias a cualquier URL que le pase el cliente. Está desactivado con `[NonAction]`, pero el código permanece en el archivo y la clase `WptProxyRequest` está expuesta públicamente. Si se activa por error (alguien le añade `[HttpPost]`), se convierte en un SSRF de impacto alto.  
**Recomendación:** Eliminar completamente el método y la clase `WptProxyRequest`, o moverlos a un archivo separado claramente marcado como "legacy/desactivado".

---

### 🟠 HAL-006 — Sin CORS configurado explícitamente (Alto)
**Archivo:** `Program.cs`  
**Problema:** No se configura ninguna política CORS. Por defecto ASP.NET bloquea las peticiones cross-origin, pero la UI en `wwwroot` hace peticiones al mismo origen, por lo que funciona. El riesgo aparece si se expone la API a un frontend externo o si se decide separar la UI.  
**Recomendación:** Definir una política CORS explícita y restrictiva en `Program.cs` aunque sea solo para el origen local.

---

## 2. Arquitectura

### 🟠 HAL-007 — `FacturacionController.cs` tiene 1,242 líneas (Alto)
**Archivo:** `FacturacionController.cs` (~49 KB)  
**Problema:** El controlador concentra lógica de negocio, orquestación, parseo de XML, manejo de archivos, serialización/deserialización y construcción de entidades. Esto viola el principio de responsabilidad única (SRP) y dificulta el mantenimiento y las pruebas unitarias.  
**Impacto:** El test `FacturacionControllerTests.cs` tiene solo **1,802 bytes** — prácticamente sin cobertura.  
**Recomendación:** Extraer `SendLocalDocumentAsync`, `NormalizeStoredXml`, `ParseDgiiResponse`, `BuildInternalTotalsWarning` y similares a un servicio de aplicación (`EcfOrchestrationService`).

---

### 🟠 HAL-008 — `ExcelMappingService.cs` tiene 50,699 bytes (Alto)
**Archivo:** `FacturacionDGII.Infrastructure/Services/ExcelMappingService.cs`  
**Problema:** El servicio de mapeo de Excel es el archivo más grande de la infraestructura. Procesar el Excel de 5,215 columnas de la DGII en memoria puede causar picos de RAM en servidores con recursos limitados.  
**Recomendación:** Evaluar procesamiento por streaming con EPPlus o documentar el límite de filas/columnas soportado. Considerar el DLL `WPTEcfXmlGenerator` referenciado en conversaciones previas como alternativa.

---

### 🟡 HAL-009 — `EcfDocument` sin columna de auditoría `UpdatedAt` (Medio)
**Archivo:** `Core/Models/EcfDocument.cs`  
**Problema:** El modelo solo tiene `CreatedAt`. No hay `UpdatedAt`, lo que impide saber cuándo cambió el estado de un documento (ej. de "Enviado" a "Aceptado"). Para auditoría fiscal esto es relevante.  
**Recomendación:** Agregar `UpdatedAt` con actualización automática vía EF Core `SaveChangesAsync` override.

---

### 🟡 HAL-010 — `SendLogEntry` sin `EmpresaId` directo (Medio)
**Archivo:** `FacturacionController.cs` líneas 248–258
```csharp
// We need to filter logs by company too. 
// Since SendLogEntry doesn't have EmpresaId directly yet, we filter by NCF's company
```
El comentario en el propio código documenta la deuda.  
**Recomendación:** Agregar `EmpresaId` a `SendLogEntry` para filtrado directo.

---

### 🟡 HAL-011 — Doble registro de `StoredXMLs`/`StoredRFCEs` en raíz y en API (Medio)
**Hallazgo estructural:**
```
/Certificacion-wpt/StoredXMLs/       ← carpeta en raíz del repo
/Certificacion-wpt/StoredRFCEs/      ← carpeta en raíz del repo
/FacturacionDGII.Api/StoredXMLs/     ← carpeta real de la app
/FacturacionDGII.Api/StoredRFCEs/    ← carpeta real de la app
```
Existen carpetas duplicadas en la raíz del repositorio que no son usadas por la aplicación pero generan confusión sobre dónde residen los XMLs activos.  
**Recomendación:** Eliminar las carpetas de la raíz del repo o documentar claramente que son de archivo.

---

## 3. Calidad de Código

### 🟡 HAL-012 — Catch genérico `catch (Exception)` sin re-lanzar ni loguear (Medio)
**Archivos:** `FacturacionController.cs` líneas 339, 397, 1227
```csharp
catch (Exception)
{
    return ApiErrorResponses.BadRequest(this, "No se pudo procesar...");
}
```
**Problema:** Los bloques `catch (Exception)` sin logging ni re-throw silencian excepciones inesperadas. La causa raíz del error nunca queda registrada.  
**Recomendación:** Loguear con `_logger.LogError(ex, ...)` antes de retornar el error HTTP.

---

### 🟡 HAL-013 — `dynamic` para parsear JSON de DGII (Medio)
**Archivos:** `ECFService.cs` líneas 482–491, `DgiiTokenService.cs` línea 166
```csharp
dynamic? json = string.IsNullOrWhiteSpace(rawBody) ? null : JsonConvert.DeserializeObject(rawBody);
string? trackId = json?.trackId?.ToString();
```
**Problema:** Uso de `dynamic` para deserializar respuestas de DGII. Esto evita el compilador como red de seguridad ante cambios en la API y puede lanzar `RuntimeBinderException` silenciosas.  
**Recomendación:** Crear DTOs tipados (`DgiiEcfResponse`, `DgiiTokenResponse`) y usar `JsonConvert.DeserializeObject<T>()`.

---

### 🟡 HAL-014 — Reflection extensivo en `ECFService` y `FacturacionController` (Medio)
**Archivos:** `ECFService.cs` (`GetDecimalProperty`, `SetStringPropertyIfMissing`), `FacturacionController.cs` (`GetNestedString`)  
**Problema:** Se usa `Type.GetProperty()` intensivamente en cada operación de serialización para acceder a propiedades de modelos ECF. En documentos con muchos campos (ECF-31 tiene 27,812 bytes de modelo) esto genera GC pressure.  
**Recomendación:** Considerar diccionarios de acceso precompilados o Expression Trees si el volumen de documentos es alto. Al menos marcar estos métodos con un comentario de rendimiento.

---

### 🟡 HAL-015 — `SendSelected` con delay hardcodeado de 3 segundos (Medio)
**Archivo:** `FacturacionController.cs` línea 570
```csharp
await Task.Delay(TimeSpan.FromSeconds(3));
```
**Problema:** El throttling entre envíos está hardcodeado en el controlador. No es configurable.  
**Recomendación:** Mover a `DgiiOptions.SendDelaySeconds` o similar.

---

### 🟢 HAL-016 — `WptProxyRequest` como clase pública en el mismo archivo del controlador (Bajo)
**Archivo:** `FacturacionController.cs` líneas 1234–1240  
**Problema:** Una clase de request de un endpoint desactivado está definida en el mismo archivo que el controlador principal. Contamina el namespace.  
**Recomendación:** Mover a un archivo aparte o eliminar.

---

### 🟢 HAL-017 — `SendSelectedRequest` como inner class pública del controlador (Bajo)
**Archivo:** `FacturacionController.cs` línea 1061  
**Problema:** La clase de request para `send-selected` está anidada dentro del controlador como clase `sealed` pero de acceso `public`. Los DTOs deben vivir en su propio espacio de nombres.  
**Recomendación:** Mover a `Models/Requests/` o a la capa Core.

---

## 4. Deuda Técnica

### 🟠 HAL-018 — `appsettings.json` con ruta absoluta de Excel de simulación (Alto)
**Archivo:** `appsettings.json` línea 46
```json
"ExcelSimulationPath": "../../Documentos/Simulacion/130252181-20032026171029-Simulacion-BackUp.xlsx"
```
**Problema:** La ruta relativa al Excel de simulación es frágil (depende del directorio de trabajo), incluye fecha y prefijo RNC en el nombre del archivo, y el archivo está en `.gitignore` (no versionado), lo que significa que en un servidor limpio el path apuntaría a un archivo inexistente.  
**Recomendación:** Documentar claramente en el README el paso de configuración manual post-deploy. Considerar un path configurable por entorno.

---

### 🟡 HAL-019 — Logs de MSBuild y de restauración dentro del repo (Medio)
**Archivos encontrados en `FacturacionDGII/`:**
- `api-pathwalk.log` (653 KB)
- `api-restore.log` (747 KB)
- `infra-pathwalk.log` (380 KB)
- `msbuild.log` (496 KB)
- `tests-restore.log` (840 KB)

Estos archivos de diagnóstico están dentro de la carpeta del proyecto y serían commiteados si no estuvieran en `.gitignore`. El `.gitignore` los cubre con `*.log`, pero su presencia indica que se generan habitualmente en el directorio de trabajo.  
**Recomendación:** Redirigir la salida de estos comandos a un directorio temporal fuera del repo (`$env:TEMP`).

---

### 🟡 HAL-020 — `sim_excel_test_*` directorio temporal en la raíz del repo (Medio)
**Encontrado:** `sim_excel_test_n8p2v50r/` en la raíz  
**Problema:** Directorio temporal de prueba de simulación en la raíz. Aunque cubierto por `.gitignore` (patrón `sim_excel_test_*/`), su presencia indica que los procesos de simulación generan artefactos en el directorio del repo en lugar de en un directorio temporal del sistema.  
**Recomendación:** Los scripts de simulación deben usar `Path.GetTempPath()` para directorios temporales.

---

### 🟢 HAL-021 — `Archive_Legacy` y `Archive_Scripts` sin documentación de propósito (Bajo)
**Hallazgo:** Existen dos directorios de archivo en la raíz del repo. El `.gitignore` los excluye con `Archive_*/`, por lo que no se versiona su contenido, pero tampoco hay un `README` que explique qué contienen o por qué existen.  
**Recomendación:** Agregar un `README.md` mínimo dentro de cada directorio de archivo.

---

## 5. Cobertura de Pruebas

### 🟠 HAL-022 — Cobertura de pruebas insuficiente para certificación (Alto)

| Archivo de Test | Tamaño | Área cubierta |
|---|---|---|
| `ECFServiceTests.cs` | 14,236 bytes | Generación XML, XSD, RFCE |
| `RfceDocumentServiceTests.cs` | 8,293 bytes | Servicio RFCE |
| `FileSystemStorageServiceTests.cs` | 2,249 bytes | Storage |
| `FacturacionControllerTests.cs` | **1,802 bytes** | ⚠️ Prácticamente vacío |

**Problema:** El controlador principal (1,242 líneas, 49 KB) tiene tests de **1,802 bytes**, lo que corresponde aproximadamente a 1–2 tests básicos. Los flujos críticos — envío de ECF, polling de estado, resolución de empresa por RNC, envío de RFCE generado — no tienen tests automatizados.  
**Recomendación:** Como mínimo para certificación, cubrir:
- `SendLocalDocumentAsync` (éxito y fallo)
- `ResolveEmpresaIdForEcfAsync` (conflicto de RNC)
- `ProcessStatusResponse` (parseo JSON y fallback por keywords)
- `IsManualB2CNcf` (todos los NCF hardcodeados)

---

### 🟡 HAL-023 — Sin tests de integración con DGII (Medio)
**Problema:** No hay tests de integración que validen el flujo completo contra el ambiente de certificación DGII (semilla → token → envío → polling). El flujo depende de certificados reales y endpoints externos, pero podría usarse un mock/WireMock para simular las respuestas DGII.  
**Recomendación:** Agregar al menos tests de contrato (contract tests) para los endpoints DGII usando respuestas JSON grabadas.

---

## 6. Operación y Configuración

### 🟢 HAL-024 — `PollingIntervalMinutes: 1` demasiado agresivo para producción (Bajo)
**Archivo:** `appsettings.json` línea 26
```json
"PollingIntervalMinutes": 1
```
**Problema:** El background service hace polling de estado cada 1 minuto para todos los documentos en estado "Enviado". En un escenario con muchas empresas y muchos documentos pendientes, esto puede generar una carga significativa en la API de DGII y posibles throttling/bloqueos.  
**Recomendación:** Para producción, considerar entre 5–15 minutos. El valor es configurable, pero no está documentado en el README.

---

### 🟢 HAL-025 — Sin documentación de runbook de despliegue (Bajo)
**Hallazgo:** Existe `docs/DRP.md` con plan de recuperación ante desastres, y `SESSIONS.md` con historial de trabajo, pero no hay un runbook de despliegue (`DEPLOYMENT.md`) que documente:
- Pasos para configurar un servidor nuevo
- Cómo cargar el Excel de simulación
- Cómo registrar la primera empresa
- Cómo verificar que el sistema está operativo

**Recomendación:** Crear `DEPLOYMENT.md` con el paso a paso de instalación en servidor limpio.

---

## Plan de Acción Priorizado

### Fase 1 — Crítico (antes de producción)
| # | Hallazgo | Acción |
|---|---|---|
| 1 | HAL-001 | Forzar arranque fallido si `ApiKey` está vacío fuera de Development |
| 2 | HAL-002 | Guardar rutas relativas de certificados; agregar `CompanyData/` al `.gitignore` |
| 3 | HAL-003 | Mover NCF B2C hardcodeados a `appsettings.json` o inferir por `TipoeCF` |

### Fase 2 — Alto (sprint de calidad)
| # | Hallazgo | Acción |
|---|---|---|
| 4 | HAL-004 | Validar que el logging no capture form bodies |
| 5 | HAL-005 | Eliminar `ProxyWpt` y `WptProxyRequest` del codebase |
| 6 | HAL-006 | Agregar política CORS explícita |
| 7 | HAL-007 | Extraer lógica de orquestación del controlador a un servicio |
| 8 | HAL-022 | Ampliar tests del `FacturacionController` con flujos críticos |
| 9 | HAL-018 | Documentar y externalizar el path del Excel de simulación |

### Fase 3 — Medio (mejora continua)
| # | Hallazgo | Acción |
|---|---|---|
| 10 | HAL-009 | Agregar `UpdatedAt` al modelo `EcfDocument` con migración |
| 11 | HAL-010 | Agregar `EmpresaId` a `SendLogEntry` |
| 12 | HAL-012 | Agregar logging en todos los `catch (Exception)` sin re-throw |
| 13 | HAL-013 | Reemplazar `dynamic` por DTOs tipados para respuestas DGII |
| 14 | HAL-015 | Externalizar el delay de `SendSelected` a configuración |
| 15 | HAL-019 | Redirigir logs de build a directorio temporal externo |
| 16 | HAL-023 | Agregar tests de contrato con mocks para endpoints DGII |

### Fase 4 — Bajo (polish)
| # | Hallazgo | Acción |
|---|---|---|
| 17 | HAL-011 | Eliminar carpetas `StoredXMLs`/`StoredRFCEs` duplicadas en raíz |
| 18 | HAL-016/017 | Mover DTOs/clases de request a sus propios archivos |
| 19 | HAL-020 | Usar `Path.GetTempPath()` en scripts de simulación |
| 20 | HAL-021 | Agregar README a carpetas `Archive_*` |
| 21 | HAL-024 | Documentar `PollingIntervalMinutes` en README con valor recomendado para producción |
| 22 | HAL-025 | Crear `DEPLOYMENT.md` con runbook completo |

---

## Fortalezas del Sistema (para preservar)

> [!NOTE]
> Los siguientes aspectos están bien implementados y no deben modificarse.

- ✅ **Separación ECF / RFCE** — Flujos completamente independientes, carpetas separadas, endpoints distintos. Conforme con AGENTS.md.
- ✅ **Polly HTTP resiliente** — Retry exponencial (2s, 4s, 8s) + Circuit Breaker (5 fallos / 60s) correctamente configurado.
- ✅ **Multi-empresa** — Arquitectura correcta con `EmpresaId` nullable para compatibilidad hacia atrás.
- ✅ **Token cache thread-safe** — `ConcurrentDictionary` + `SemaphoreSlim` por empresa. Patrón correcto de double-check locking.
- ✅ **Protección de contraseñas de certificado** — `ICertificatePasswordProtector` para cifrado en reposo.
- ✅ **XSD validation** — Validación contra esquemas XSD oficiales de la DGII para 11 tipos de e-CF.
- ✅ **Middleware ApiKey** — Protección configurable de todas las rutas `/api`.
- ✅ **Polling inteligente** — Agrupado por empresa para optimizar la obtención de tokens.
- ✅ **`SendSelected` con throttling** — Delay entre envíos para no saturar la API DGII.
- ✅ **Soft delete de empresas** — `Activa = false` en lugar de borrado físico.
