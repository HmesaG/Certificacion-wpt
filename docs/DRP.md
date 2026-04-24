# DRP - Plan de Recuperacion ante Desastres

Proyecto: Sistema e-CF DGII - Plataforma de Certificacion  
Repositorio: `Certificacion-wpt`  
Ambiente objetivo: Certificacion DGII  
Fecha base: 2026-04-21

## 1. Objetivo

Este documento define el plan minimo para recuperar el sistema ante fallas de servidor, perdida de archivos, corrupcion de base de datos, perdida de certificados, errores de despliegue o interrupcion del servicio.

El objetivo principal es restaurar la operacion del portal y de los flujos DGII preservando la separacion entre:

- ECF
- RFCE
- ACECF
- Simulacion

Este DRP no autoriza cambios funcionales en el flujo estabilizado. Cualquier cambio en generacion, firma, envio, almacenamiento, visualizacion, polling o endpoints DGII debe seguir las reglas de `AGENTS.md`.

## 2. Alcance

Incluye:

- API ASP.NET Core ubicada en `FacturacionDGII/FacturacionDGII.Api`
- UI estatica ubicada en `FacturacionDGII/FacturacionDGII.Api/wwwroot`
- Proyecto Core ubicado en `FacturacionDGII/FacturacionDGII.Core`
- Proyecto Infrastructure ubicado en `FacturacionDGII/FacturacionDGII.Infrastructure`
- Base de datos SQL Server configurada en `ConnectionStrings:DefaultConnection`
- Certificados digitales `.p12` o `.pfx`
- Variables de entorno y secretos
- Carpetas de almacenamiento operativo
- XSD oficiales DGII
- Scripts y archivos de simulacion

No incluye:

- Modificaciones de endpoints DGII
- Reglas nuevas de clasificacion ECF/RFCE
- Cambios al Excel de simulacion sin autorizacion previa
- Reprocesamiento masivo sin validacion funcional

## 3. Componentes Criticos

| Componente | Ruta / Configuracion | Criticidad |
|---|---|---|
| Codigo fuente | `FacturacionDGII/` | Alta |
| API y portal | `FacturacionDGII/FacturacionDGII.Api` | Alta |
| UI principal | `FacturacionDGII/FacturacionDGII.Api/wwwroot/index.html` | Alta |
| UI simulacion | `FacturacionDGII/FacturacionDGII.Api/wwwroot/simulacion-ecf.html` | Alta |
| Configuracion API | `FacturacionDGII/FacturacionDGII.Api/appsettings.json` | Alta |
| Configuracion produccion | `FacturacionDGII/FacturacionDGII.Api/appsettings.Production.json` | Alta |
| Base de datos | `ConnectionStrings:DefaultConnection` | Alta |
| Certificados | `Certificado/` y rutas por empresa | Critica |
| ECF firmados | `FacturacionDGII/FacturacionDGII.Api/StoredXMLs` | Critica |
| RFCE recibidos | `FacturacionDGII/FacturacionDGII.Api/StoredRFCEs` | Critica |
| ACECF | `StoredACECFs`, `StoredACECFsSigned` | Alta |
| XSD DGII | `XSD/` | Alta |
| Excel simulacion | `Documentos/Simulacion/...xlsx` | Alta |
| Scripts simulacion | `scripts/` | Media |
| Herramientas auxiliares | `tools/` | Media |

## 4. Objetivos de Recuperacion

| Escenario | RTO objetivo | RPO objetivo |
|---|---:|---:|
| Reinicio de API o servidor | 30 minutos | 0 a 15 minutos |
| Perdida de archivos generados | 2 horas | Ultimo backup disponible |
| Corrupcion de base de datos | 4 horas | Ultimo backup validado |
| Perdida de certificado | 4 a 8 horas | Depende de copia segura del certificado |
| Reinstalacion completa | 1 dia laboral | Ultimo backup completo |

RTO: tiempo maximo aceptable para restaurar servicio.  
RPO: perdida maxima aceptable de datos.

## 5. Politica de Backups

### 5.1 Backup diario obligatorio

Respaldar diariamente:

- Base de datos SQL Server
- `FacturacionDGII/FacturacionDGII.Api/StoredXMLs`
- `FacturacionDGII/FacturacionDGII.Api/StoredRFCEs`
- `FacturacionDGII/FacturacionDGII.Api/StoredACECFs`
- `FacturacionDGII/FacturacionDGII.Api/StoredACECFsSigned`
- `FacturacionDGII/FacturacionDGII.Api/CompanyData`
- `Documentos/Simulacion`
- `XSD`
- archivos `.env.*` reales fuera del repositorio
- certificados `.p12` / `.pfx` fuera del repositorio

### 5.2 Backup semanal completo

Respaldar semanalmente:

- Repositorio completo sin `bin`, `obj`, `.codex-temp-build`, `tmp` ni caches
- Paquete de despliegue publicado
- Scripts operativos
- Documentacion de recuperacion

### 5.3 Retencion recomendada

- Backups diarios: 14 dias
- Backups semanales: 8 semanas
- Backups mensuales: 12 meses

### 5.4 Ubicacion segura

Mantener al menos:

- 1 copia local cifrada
- 1 copia externa cifrada
- 1 copia offline o en almacenamiento con versionado

Los certificados y claves maestras deben guardarse en un gestor de secretos o repositorio seguro separado del codigo.

## 6. Secretos y Variables Criticas

Variables requeridas o recomendadas:

```powershell
$env:DgiiConfig__CertificatePath = "C:\ruta\al\certificado.p12"
$env:DGII_CERTIFICATE_PASSWORD = "password_del_certificado"
$env:DgiiConfig__CertificatePasswordEnvVar = "DGII_CERTIFICATE_PASSWORD"
$env:Security__ApiKey = "api_key_larga_y_unica"
$env:Security__AdminApiKey = "admin_api_key_larga_y_unica"
$env:Security__CertificatePasswordProtectionKey = "clave_maestra_larga_y_unica"
$env:ConnectionStrings__DefaultConnection = "cadena_sql_server"
```

Puntos criticos:

- `Security__CertificatePasswordProtectionKey` debe conservarse para poder reutilizar contrasenas protegidas entre servidores.
- La contrasena real del certificado no debe guardarse en git.
- Los archivos `.env.cert`, `.env.prod` y `.env.test` contienen informacion local y deben permanecer fuera de commits.

## 7. Procedimiento de Recuperacion Completa

### 7.1 Preparar servidor

1. Instalar .NET 8 SDK o runtime, segun el modo de despliegue.
2. Instalar o conectar SQL Server.
3. Crear usuario de servicio con permisos minimos necesarios.
4. Crear carpetas operativas del API si no existen.
5. Restaurar certificados en una ruta segura fuera del repositorio si aplica.

### 7.2 Restaurar codigo

1. Clonar o copiar el repositorio validado.
2. Verificar que existan:
   - `FacturacionDGII/`
   - `XSD/`
   - `docs/`
   - `scripts/`
   - `tools/`
3. No restaurar carpetas generadas como `bin`, `obj` o `.codex-temp-build`.

### 7.3 Restaurar base de datos

1. Restaurar el ultimo backup valido de SQL Server.
2. Verificar conectividad con la cadena `ConnectionStrings__DefaultConnection`.
3. Confirmar que las tablas esperadas existan.
4. Ejecutar migraciones solo si el despliegue documentado lo requiere.

### 7.4 Restaurar archivos operativos

Restaurar desde backup:

- `FacturacionDGII/FacturacionDGII.Api/StoredXMLs`
- `FacturacionDGII/FacturacionDGII.Api/StoredRFCEs`
- `FacturacionDGII/FacturacionDGII.Api/StoredACECFs`
- `FacturacionDGII/FacturacionDGII.Api/StoredACECFsSigned`
- `FacturacionDGII/FacturacionDGII.Api/CompanyData`
- `Documentos/Simulacion`

Mantener separadas las carpetas de ECF y RFCE. No mezclar documentos entre flujos.

### 7.5 Restaurar configuracion

1. Configurar variables de entorno.
2. Confirmar `DgiiConfig__Environment`.
3. Confirmar endpoints DGII contra documentacion aprobada.
4. Confirmar rutas de almacenamiento:
   - `DgiiConfig:StoragePath`
   - `DgiiConfig:RfceStoragePath`
   - `DgiiConfig:AcecfStoragePath`
   - `DgiiConfig:AcecfSignedStoragePath`
5. Confirmar configuracion de simulacion si aplica:
   - `Simulation:Enabled`
   - `Simulation:ScriptsPath`
   - `Simulation:GeneratedXmlsPath`
   - `Simulation:ExcelSimulationPath`

### 7.6 Compilar y validar

Desde la raiz del repositorio:

```powershell
dotnet restore FacturacionDGII/FacturacionDGII.sln
dotnet build FacturacionDGII/FacturacionDGII.sln --no-restore
dotnet test FacturacionDGII/FacturacionDGII.Tests/FacturacionDGII.Tests.csproj --no-build
```

Si la API esta ejecutandose y bloquea archivos de `bin`, compilar usando una salida temporal y limpiar despues.

### 7.7 Levantar servicio

```powershell
cd FacturacionDGII/FacturacionDGII.Api
dotnet run
```

Validar portal:

- `/index.html`
- `/simulacion-ecf.html` si simulacion esta habilitada
- `/empresas.html`
- `/aprobaciones-comerciales.html`

## 8. Validaciones Posteriores a la Recuperacion

### 8.1 Validacion tecnica

- La API inicia sin errores criticos.
- La base de datos conecta correctamente.
- El portal carga los recursos estaticos.
- Las rutas `/api/*` exigen API key fuera de desarrollo.
- Los endpoints administrativos exigen `Security:AdminApiKey` o respaldo configurado.
- El token DGII puede obtenerse con semilla y certificado.

### 8.2 Validacion funcional ECF

- La seccion ECF se mantiene separada de RFCE.
- Los documentos ECF se listan desde su flujo correspondiente.
- Los ECF se guardan en `StoredXMLs`.
- El polling consulta estados sin cambiar reglas operativas.
- Si DGII indica que un ECF debe ir por resumen B2C, el mensaje se muestra como informacion y no se redirige automaticamente.

### 8.3 Validacion funcional RFCE

- La seccion RFCE permanece separada.
- Los RFCE se guardan en `StoredRFCEs`.
- El envio RFCE solo se realiza desde su flujo dedicado.
- No existen listas manuales de NCF que mezclen ECF y RFCE.

### 8.4 Validacion simulacion

Antes de corregir o regenerar simulacion, seguir la clausula operativa de `AGENTS.md`.

Validar sin modificar:

- Existe el Excel configurado.
- Existe `scripts/`.
- Existe `GeneratedXMLs/`.
- `Simulation:Enabled` tiene el valor esperado.

## 9. Escenarios de Incidente

### 9.1 API no inicia

Acciones:

1. Revisar variables de entorno.
2. Revisar cadena de conexion.
3. Revisar permisos sobre carpetas de almacenamiento.
4. Revisar si hay puerto ocupado.
5. Ejecutar `dotnet build`.
6. Revisar logs del host.

No hacer:

- Cambiar endpoints DGII sin autorizacion.
- Modificar flujos ECF/RFCE para "salir del paso".

### 9.2 Base de datos corrupta o inaccesible

Acciones:

1. Detener API.
2. Respaldar estado actual antes de tocarlo.
3. Restaurar ultimo backup valido.
4. Verificar migraciones.
5. Levantar API.
6. Validar listados y estados.

### 9.3 Certificado perdido o invalido

Acciones:

1. Restaurar certificado desde copia segura.
2. Restaurar contrasena desde gestor de secretos.
3. Confirmar `DgiiConfig__CertificatePath`.
4. Confirmar `DgiiConfig__CertificatePasswordEnvVar`.
5. Validar autenticacion DGII.

### 9.4 Perdida de XMLs o RFCEs

Acciones:

1. Detener procesos de envio/polling si hay riesgo de duplicidad.
2. Restaurar carpetas desde backup.
3. Confirmar que ECF y RFCE sigan separados.
4. Comparar contra base de datos.
5. Reanudar servicio.

### 9.5 Error en simulacion

Acciones:

1. Preparar informe previo segun `AGENTS.md`.
2. Identificar Excel, hoja, fila, columna o dato.
3. Esperar autorizacion expresa.
4. Aplicar cambio solo en el Excel si la naturaleza del caso lo permite.

## 10. Checklist de Recuperacion

Antes de restaurar:

- [ ] Incidente clasificado.
- [ ] Backup actual tomado si el sistema aun es accesible.
- [ ] Responsable asignado.
- [ ] Ventana de recuperacion comunicada.

Durante la restauracion:

- [ ] Codigo restaurado.
- [ ] Base de datos restaurada.
- [ ] Certificados restaurados.
- [ ] Variables de entorno configuradas.
- [ ] Carpetas operativas restauradas.
- [ ] Build ejecutado.
- [ ] Tests ejecutados o excepcion documentada.

Despues de restaurar:

- [ ] API inicia correctamente.
- [ ] Portal carga correctamente.
- [ ] ECF validado sin mezclar con RFCE.
- [ ] RFCE validado sin mezclar con ECF.
- [ ] Polling validado.
- [ ] Simulacion validada solo en modo lectura, salvo autorizacion.
- [ ] Evidencia guardada.

## 11. Limpieza Permitida Durante Recuperacion

Se pueden limpiar carpetas regenerables:

- `.codex-temp-build/`
- `FacturacionDGII/FacturacionDGII.Api/.codex-temp-build/`
- `FacturacionDGII/**/bin/`
- `FacturacionDGII/**/obj/`
- `FacturacionDGII/FacturacionDGII.Api/tmp/`
- `scripts/__pycache__/`
- `tools/python/generators/generators/__pycache__/`

No limpiar sin backup y autorizacion:

- `StoredXMLs`
- `StoredRFCEs`
- `StoredACECFs`
- `StoredACECFsSigned`
- `CompanyData`
- `Documentos/Simulacion`
- `Certificado`
- archivos `.env.*` reales

## 12. Evidencia Minima a Registrar

Para cada recuperacion documentar:

- Fecha y hora del incidente.
- Causa probable.
- Responsable.
- Backup usado.
- Version de commit o paquete restaurado.
- Variables configuradas sin exponer secretos.
- Pruebas realizadas.
- Resultado final.
- Pendientes.

## 13. Contactos y Responsables

Completar en el ambiente real:

| Rol | Responsable | Contacto |
|---|---|---|
| Responsable tecnico | Pendiente | Pendiente |
| Responsable funcional DGII | Pendiente | Pendiente |
| Responsable base de datos | Pendiente | Pendiente |
| Responsable infraestructura | Pendiente | Pendiente |
| Responsable certificados/secretos | Pendiente | Pendiente |

## 14. Frecuencia de Prueba del DRP

Recomendado:

- Prueba parcial mensual: restaurar backup en ambiente aislado.
- Prueba completa trimestral: levantar API, DB, certificados de prueba y portal.
- Revision del documento despues de cada cambio relevante.

Cada prueba debe validar que no se altero la separacion ECF/RFCE.

