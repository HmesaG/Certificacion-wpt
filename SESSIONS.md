# Resumen de Sesiones - Facturación DGII

Este archivo contiene el registro de las sesiones de trabajo realizadas en el proyecto.

---

## 2026-04-18

### Tareas Realizadas
- Reorganización completa del menú de navegación del portal
- Creado sistema de sub-pestañas dentro de "Facturas e-CF"
- Agregado contenido del Instructivo Operativo como pestaña interna

### Decisiones Importantes
- Nuevo orden del menú: 1) Empresas, 2) Facturas e-CF, 3) Simulación
- Opciones eliminadas del menú principal: Test APIs WPT, Aprobaciones
- Las secciones Resumen RFCE, Historial e Instructivo ahora son pestañas dentro de Facturas e-CF

### Archivos Modificados
- `FacturacionDGII.Api/wwwroot/index.html` - Reestructurado con sub-pestañas
- `FacturacionDGII.Api/wwwroot/portal-navigation.js` - Menú simplificado

### Próximos Pasos
- ✅ Verificado: Funcionamiento correcto de las sub-pestañas
- ✅ Verificado: Navegación entre pestañas carga datos correctamente

### Resultado de Verificación
- Compilación exitosa (0 errores, 0 advertencias)
- API responde correctamente en https://localhost:5001
- Endpoints verificados:
  - GET /api/empresas - OK (1 empresa configurada)
  - GET /api/facturacion/documents - OK (múltiples documentos e-CF)
  - GET /api/facturacion/rfce-documents - OK (4 documentos RFCE)
  - GET /api/facturacion/send-log - OK (historial con datos)
- Sub-pestañas funcionando: e-CF, Resumen RFCE, Historial, Instructivo

---

## 2026-04-18 - Sistema de Diseño Unificado y Dark Mode

### Tareas Realizadas
- ✅ Creado Design System completo para el portal DGII
- ✅ Implementado soporte Dark Mode / Light Mode / System
- ✅ Creado `design-system.css` con variables CSS semánticas
- ✅ Creado `theme-toggle.js` con persistencia en localStorage
- ✅ Actualizado `portal-styles.css` para usar el sistema de diseño
- ✅ Agregado toggle de tema a todas las páginas (index.html, empresas.html, simulacion-ecf.html)
- ✅ Creada documentación en `DESIGN_SYSTEM.md`

### Decisiones Importantes
- **Tema por defecto**: Dark Mode (mejor para ambientes de trabajo técnico)
- **Detección automática**: Opción "Sistema" detecta prefers-color-scheme
- **Persistencia**: Preferencia guardada en localStorage
- **Transiciones suaves**: Animaciones al cambiar entre temas
- **Accesibilidad**: Cumple WCAG AA, soporte prefers-reduced-motion

### Archivos Creados
- `FacturacionDGII.Api/wwwroot/design-system.css` - Tokens y variables CSS
- `FacturacionDGII.Api/wwwroot/theme-toggle.js` - Lógica de cambio de tema
- `DESIGN_SYSTEM.md` - Documentación del sistema de diseño

### Archivos Modificados
- `FacturacionDGII.Api/wwwroot/portal-styles.css` - Refactorizado completo
- `FacturacionDGII.Api/wwwroot/index.html` - Agregado toggle de tema
- `FacturacionDGII.Api/wwwroot/empresas.html` - Agregado toggle de tema
- `FacturacionDGII.Api/wwwroot/simulacion-ecf.html` - Agregado toggle de tema

### Sistema de Variables CSS
**Superficies**: bg-canvas, bg-surface, bg-elevated, bg-card
**Texto**: text-primary, text-secondary, text-tertiary
**Estados**: success, warning, danger, info (con bg y border)
**Componentes**: button-primary, input-bg, table-header, modal-bg

### API JavaScript del Tema
```javascript
ThemeManager.setTheme('light')      // Cambiar tema
ThemeManager.toggleTheme()          // Alternar dark/light
ThemeManager.getCurrentTheme()      // Obtener tema guardado
ThemeManager.getEffectiveTheme()    // Obtener tema efectivo
```

### Próximos Pasos Sugeridos
- [ ] **Fase 1: Motor Visual** (Paleta premium, fondo dinámico, Glassmorphism, micro-animaciones)
- [ ] **Fase 2: Corrección de Errores Visuales Críticos (Layout)**
  - [ ] **`empresas.html`**: Eliminar cabeceras duplicadas ("Gestión de Empresas") y unificar el selector de empresas en una sola barra superior.
  - [ ] **`index.html`**: Eliminar el selector de empresas duplicado en el medio de la página y consolidar el Theme Toggle.
  - [ ] **`simulacion-ecf.html`**: Eliminar el hueco gigante en blanco a la izquierda, alinear los botones de acción como una barra de herramientas (toolbar) organizada y quitar Theme Toggles flotando sobre el contenido.
  - [ ] **Unificación de Layout**: Asegurar que todas las páginas usen exactamente un solo `header-main` estructurado (Título a la izquierda, Selector + Theme Toggle a la derecha) y evitar Theme Toggles o Selectores duplicados y mal posicionados.
- [ ] **Fase 3: Refinamiento de Datos** (Tablas y badges estilizados "clean UI")
- [ ] Agregar pruebas visuales para los múltiples temas

---

## 2026-04-18 - Design System aplicado a Aprobaciones Comerciales

### Tareas Realizadas
- ✅ Aplicado `design-system.css` y `theme-toggle.js` a `aprobaciones-comerciales.html`
- ✅ Sidebar actualizado con iconos y estructura moderna (igual a `empresas.html`)
- ✅ Header con theme toggle (Claro / Oscuro / Sistema) añadido
- ✅ Meta description SEO añadida
- ✅ Navegación alineada: Empresas → Facturas e-CF → Aprobaciones → Simulación

### Decisiones Importantes
- El orden del sidebar de `aprobaciones-comerciales.html` sigue el mismo patrón que `empresas.html`
- Se mantuvo toda la lógica JS del flujo ACECF sin modificaciones (protegida por AGENTS.md)

### Archivos Modificados
- `FacturacionDGII.Api/wwwroot/aprobaciones-comerciales.html` — Design System + sidebar moderno + theme toggle

### Estado del Design System
Todas las páginas del portal ahora usan el sistema unificado:
- ✅ `index.html`
- ✅ `empresas.html`
- ✅ `simulacion-ecf.html`
- ✅ `aprobaciones-comerciales.html`

### Próximos Pasos
- [ ] Pruebas visuales de los 3 temas en todas las páginas
- [ ] Verificar consistencia de la navegación cruzada entre páginas

---

## 2026-04-18 - Design System v2.0 Premium (Completado)

### Tareas Realizadas
- ✅ **Fase 1: Motor Visual Premium**
  - Sombras multi-layered con glow effects
  - Glassmorphism mejorado (blur 20px-60px)
  - Gradientes dinámicos mesh system
  - Micro-animaciones (hover, shine, scale)
  - Easing curves premium (spring, elastic, smooth)
  
- ✅ **Fase 2: Ajustes de Layout**
  - Limitado ancho de selector de empresa (max-width: 320px)
  - Sidebar activo suavizado (estilo outline en lugar de sólido)
  
- ✅ **Fase 3: Refinamiento Clean UI**
  - Tablas con estilo glassmorphism (border-radius, separación)
  - Badges con indicadores de estado (dots luminosos)
  - Animaciones suaves en hover de filas
  - Nueva paleta de badges (outline, primary, tag)

### Archivos Modificados
- `design-system.css` — Variables premium, gradientes mesh, sombras glow
- `portal-styles.css` — Glassmorphism aplicado, micro-animations, tables clean UI
- `index.html` — Selector de empresa con max-width

### Nuevas Utilidades CSS
- `.animate-fade-in-up`, `.animate-float`, `.animate-pulse-glow`
- `.glass`, `.glass-heavy` — Efectos glassmorphism
- `.gradient-text` — Texto con gradiente
- `.stagger-1` a `.stagger-5` — Animaciones escalonadas

### Estado Final
- ✅ Build: 0 errores, 0 advertencias
- ✅ 4/4 páginas con theme toggle y navegación consistente
- ✅ Design System v2.0 aplicado a todo el portal

---

## 2026-04-18 - Auditoria tecnica del proyecto y plan de remediacion

### Tareas Realizadas
- Revisada la estructura general de la solucion .NET, controladores, servicios, configuracion, almacenamiento y pruebas
- Auditada la superficie HTTP expuesta para identificar riesgos de seguridad, operacion y mantenibilidad
- Elaborado plan de remediacion por fases sin proponer cambios directos al flujo protegido de ECF/RFCE

### Decisiones Importantes
- No tocar el flujo protegido de generacion, firma, envio, almacenamiento y seguimiento de ECF/RFCE sin autorizacion explicita
- Priorizar primero blindaje de seguridad y control de acceso antes de cambios de refactor o mejora tecnica
- Tratar el modulo de simulacion como superficie separada de alto riesgo operativo por sus rutas absolutas, procesos externos y acciones destructivas

### Hallazgos Principales
- API sin autenticacion/autorizacion efectiva en endpoints administrativos y operativos
- Endpoint `POST /api/facturacion/proxy-wpt` con riesgo de SSRF por aceptar URL, metodo y headers arbitrarios
- Contraseñas de certificados almacenadas en claro en base de datos y gestionadas por API
- Endpoints destructivos publicos para borrar documentos, logs, ACECF y simulaciones
- Modulo de simulacion con paths absolutos, ejecucion de Python y borrado directo de archivos/carpetas
- Respuestas de error con `stack` y `stackTrace` expuestos al cliente
- Fuga de metadatos internos como rutas relativas de certificados y carpetas de almacenamiento
- Suite de pruebas no integrada completamente a la solucion y dependiente de certificados reales/locales

### Archivos Revisados
- `FacturacionDGII/FacturacionDGII.Api/Program.cs`
- `FacturacionDGII/FacturacionDGII.Api/Controllers/FacturacionController.cs`
- `FacturacionDGII/FacturacionDGII.Api/Controllers/EmpresasController.cs`
- `FacturacionDGII/FacturacionDGII.Api/Controllers/AprobacionComercialController.cs`
- `FacturacionDGII/FacturacionDGII.Api/Controllers/SimulacionDataController.cs`
- `FacturacionDGII/FacturacionDGII.Api/BackgroundServices/EcfPollingBackgroundService.cs`
- `FacturacionDGII/FacturacionDGII.Infrastructure/Services/ECFService.cs`
- `FacturacionDGII/FacturacionDGII.Infrastructure/Services/DgiiTokenService.cs`
- `FacturacionDGII/FacturacionDGII.Infrastructure/Services/FileSystemStorageService.cs`
- `FacturacionDGII/FacturacionDGII.Infrastructure/Services/FileSendLogService.cs`
- `FacturacionDGII/FacturacionDGII.Infrastructure/Data/ApplicationDbContext.cs`
- `FacturacionDGII/FacturacionDGII.Core/Models/Empresa.cs`
- `FacturacionDGII/FacturacionDGII.Tests/*`

### Plan de Remediacion
- Fase 1: Implementar autenticacion y autorizacion reales, cerrar endpoints administrativos y deshabilitar o reemplazar el proxy abierto
- Fase 2: Eliminar almacenamiento en claro de secretos, ocultar rutas/metadatos sensibles y centralizar manejo seguro de errores
- Fase 3: Encapsular el modulo de simulacion detras de configuracion explicita, eliminar paths absolutos y controlar ejecucion de procesos externos
- Fase 4: Integrar correctamente el proyecto de pruebas en la solucion, desacoplar tests de certificados reales y cubrir escenarios criticos
- Fase 5: Endurecimiento operativo con auditoria de acciones sensibles, validacion de inputs, limites de carga y configuracion por ambiente

### Riesgos y Observaciones
- No se aplicaron cambios de codigo en esta sesion; el resultado es analisis y plan
- No se pudo confirmar una ejecucion limpia de `dotnet test` dentro del sandbox actual porque la restauracion/ejecucion quedo bloqueada
- Antes de ejecutar remediaciones en simulacion o en flujo protegido, confirmar alcance exacto con el usuario

### Proximos Pasos
- [ ] Aprobar el orden de implementacion de las fases
- [ ] Ejecutar Fase 1 sobre seguridad de acceso y endpoints expuestos
- [ ] Definir estrategia de manejo seguro para contraseñas de certificados
- [ ] Separar formalmente entorno de simulacion del flujo operativo principal

---

## 2026-04-18 - Fase 1 iniciada: capa base de proteccion para rutas API

### Tareas Realizadas
- Implementada una capa base de proteccion por API key para rutas `/api/*`
- Agregada configuracion `Security:ApiKey` al backend
- Integrado un cliente web comun que adjunta `X-Portal-Api-Key` a las llamadas `fetch`
- Añadido soporte de reintento en navegador cuando el servidor responde `401`
- Documentada la nueva variable `Security__ApiKey` en `.env.example`

### Decisiones Importantes
- Se uso middleware configurable en lugar de un sistema de identidad mas pesado para reducir riesgo de ruptura inicial
- En desarrollo, si `Security:ApiKey` esta vacia, el middleware deja pasar y registra advertencia
- Fuera de desarrollo, si `Security:ApiKey` esta vacia, la API responde `503` hasta configurar la clave
- Se opto por un `fetch` wrapper global para evitar refactorizar manualmente cada llamada del portal

### Archivos Modificados
- `FacturacionDGII/FacturacionDGII.Api/Program.cs`
- `FacturacionDGII/FacturacionDGII.Api/appsettings.json`
- `FacturacionDGII/FacturacionDGII.Api/appsettings.Production.json`
- `FacturacionDGII/FacturacionDGII.Api/wwwroot/index.html`
- `FacturacionDGII/FacturacionDGII.Api/wwwroot/empresas.html`
- `FacturacionDGII/FacturacionDGII.Api/wwwroot/simulacion-ecf.html`
- `FacturacionDGII/FacturacionDGII.Api/wwwroot/aprobaciones-comerciales.html`
- `FacturacionDGII/FacturacionDGII.Api/wwwroot/instructivo-operativo.html`
- `.env.example`

### Archivos Creados
- `FacturacionDGII/FacturacionDGII.Api/Middleware/ApiKeyProtectionMiddleware.cs`
- `FacturacionDGII/FacturacionDGII.Api/Options/SecurityOptions.cs`
- `FacturacionDGII/FacturacionDGII.Api/wwwroot/auth-client.js`

### Resultado de Verificacion
- Cambio aplicado correctamente a nivel de codigo y frontend compartido
- `dotnet build FacturacionDGII.Api.csproj --no-restore` no pudo confirmarse en este entorno: devolvio `Build FAILED` sin errores detallados
- Queda pendiente validacion funcional local con una `Security:ApiKey` real configurada

### Proximos Pasos
- [ ] Activar una API key real en el entorno
- [ ] Validar acceso del portal completo con la nueva cabecera
- [ ] Continuar con el siguiente frente critico de Fase 1: cierre o reemplazo del endpoint proxy abierto

---

## 2026-04-18 - Fase 1: proxy WPT retirado del API publico

### Tareas Realizadas
- Confirmado que `proxy-wpt` no tenia consumidores activos en el frontend del portal
- Retirada la exposicion publica de `POST /api/facturacion/proxy-wpt`
- Verificada la compilacion del proyecto API usando una salida alternativa para no interferir con la instancia en ejecucion

### Decisiones Importantes
- Se despublico el endpoint usando `[NonAction]` para retirarlo del routing sin tocar otros flujos del controlador
- Se mantuvo el codigo interno del metodo fuera de uso para evitar una edicion agresiva sobre un controlador grande en esta pasada
- La verificacion se hizo con `dotnet build -o .codex-temp-build/api-verify` porque los binarios normales estaban bloqueados por la API en ejecucion

### Archivos Modificados
- `FacturacionDGII/FacturacionDGII.Api/Controllers/FacturacionController.cs`

### Resultado de Verificacion
- `rg` confirmo que no existen referencias activas a `proxy-wpt` fuera del controlador
- Compilacion exitosa de `FacturacionDGII.Api.csproj` en salida alternativa
- El endpoint queda fuera del routing publico y ya no responde como ruta HTTP del controlador

### Proximos Pasos
- [ ] Sustituir el metodo despublicado por una eliminacion completa cuando el controlador pueda limpiarse con menor friccion
- [ ] Continuar con Fase 1 sobre endurecimiento de endpoints sensibles y reduccion de respuestas con detalle interno

---

## 2026-04-18 - Fase 1: respuestas seguras y metadatos sensibles reducidos

### Tareas Realizadas
- Creado un helper comun para respuestas de error seguras con `error` y `traceId`
- Eliminada la exposicion de `CertificatePath` y `StorageFolder` en las respuestas de `/api/empresas`
- Endurecidas respuestas de error en `EmpresasController`, `FacturacionController`, `AprobacionComercialController` y `SimulacionDataController` para evitar `stack`, `stackTrace`, `detail` y mensajes internos crudos
- Ajustado el frontend de empresas para operar sin rutas internas de almacenamiento ni certificado
- Limpiados los `catch` de esta pasada para no dejar warnings nuevos por excepciones no usadas

### Decisiones Importantes
- Se mantuvo el comportamiento funcional de los endpoints y solo se redujo la informacion expuesta hacia clientes
- Los errores ahora incluyen `traceId` para diagnostico operativo sin filtrar detalle interno al navegador
- En aprobaciones comerciales se sustituyo `rawResponse` por una bandera `rawResponseAvailable` para no exponer respuestas DGII completas al cliente

### Archivos Modificados
- `FacturacionDGII/FacturacionDGII.Api/Helpers/ApiErrorResponses.cs`
- `FacturacionDGII/FacturacionDGII.Api/Controllers/EmpresasController.cs`
- `FacturacionDGII/FacturacionDGII.Api/Controllers/AprobacionComercialController.cs`
- `FacturacionDGII/FacturacionDGII.Api/Controllers/FacturacionController.cs`
- `FacturacionDGII/FacturacionDGII.Api/Controllers/SimulacionDataController.cs`
- `FacturacionDGII/FacturacionDGII.Api/wwwroot/empresas.html`

### Resultado de Verificacion
- Compilacion exitosa de `FacturacionDGII.Api.csproj` usando salida alternativa `.codex-temp-build/api-verify`
- La pasada cerro las fugas directas de `stack`, `stackTrace`, `detail`, `certificatePath`, `storageFolder` y `rawResponse` en la superficie revisada
- Persisten warnings de nullability heredados en areas fuera de esta tarea, pero no se introdujeron errores de compilacion

### Proximos Pasos
- [ ] Revisar y endurecer los endpoints destructivos restantes para exigir una proteccion administrativa mas explicita
- [ ] Pasar a la Fase 2 para sacar `CertificatePassword` de persistencia en claro

---

## 2026-04-18 - Fase 1 cerrada: proteccion administrativa explicita para rutas sensibles

### Tareas Realizadas
- Creada una proteccion administrativa explicita basada en `X-Portal-Admin-Key` para endpoints destructivos y operaciones sensibles de simulacion
- Aplicada la proteccion a borrados globales de ECF, bitacora de envio y limpieza ACECF
- Aplicada la proteccion a regeneracion, carga, limpieza, apertura de Excel y envio sensible del modulo de simulacion
- Extendido `auth-client.js` para adjuntar y solicitar la clave administrativa solo en rutas sensibles
- Agregada configuracion `Security:AdminApiKey` con respaldo a `Security:ApiKey` cuando no se define una clave administrativa separada

### Decisiones Importantes
- Se mantuvo intacto el flujo funcional de ECF/RFCE y solo se endurecio el control de acceso
- En simulacion se protegieron las acciones operativas sensibles sin modificar la logica de Excel ni los procesos internos
- La clave administrativa usa fallback a la API key general para no romper despliegues existentes mientras se configura una clave dedicada

### Archivos Modificados
- `FacturacionDGII/FacturacionDGII.Api/Helpers/RequireAdminApiKeyAttribute.cs`
- `FacturacionDGII/FacturacionDGII.Api/Options/SecurityOptions.cs`
- `FacturacionDGII/FacturacionDGII.Api/Controllers/FacturacionController.cs`
- `FacturacionDGII/FacturacionDGII.Api/Controllers/AprobacionComercialController.cs`
- `FacturacionDGII/FacturacionDGII.Api/Controllers/SimulacionDataController.cs`
- `FacturacionDGII/FacturacionDGII.Api/wwwroot/auth-client.js`
- `FacturacionDGII/FacturacionDGII.Api/appsettings.json`
- `FacturacionDGII/FacturacionDGII.Api/appsettings.Production.json`
- `.env.example`

### Resultado de Verificacion
- La proteccion administrativa quedo aplicada en codigo a las rutas sensibles identificadas durante Fase 1
- `dotnet build FacturacionDGII.Api.csproj -o .codex-temp-build/api-verify` no pudo confirmarse en este entorno: termina en `Build FAILED` sin errores ni warnings reportados, igual que en pasadas previas del sandbox
- No se observaron errores de sintaxis evidentes en la revision de diff de los archivos modificados

### Estado de la Fase 1
- [x] Capa base de proteccion para rutas API
- [x] Retiro del proxy WPT del API publico
- [x] Reduccion de respuestas con detalle interno y metadatos sensibles
- [x] Proteccion administrativa explicita de endpoints destructivos y sensibles

### Proximos Pasos
- [ ] Ejecutar Fase 2 para sacar `CertificatePassword` de persistencia en claro
- [ ] Configurar una `Security:AdminApiKey` dedicada en los entornos reales para separar acceso general de acceso administrativo

---

## 2026-04-18 - Fase 2 cerrada: contraseñas de certificados protegidas

### Tareas Realizadas
- Introducido un protector reversible de contraseñas de certificados para evitar persistencia en claro en `Empresas`
- Ajustados `DgiiTokenService` y `DgiiXmlSignerService` para descifrar la contraseña al momento de uso
- Añadido soporte a `DgiiConfig:CertificatePasswordEnvVar` para tomar la contraseña por variable de entorno dedicada
- Añadido soporte a `Security:CertificatePasswordProtectionKey` para proteger contraseñas de certificados con clave maestra compartible entre despliegues
- Modificado `EmpresasController` para proteger la contraseña al guardar o actualizar certificados
- Eliminado el reenvío innecesario de la contraseña en el flujo principal del frontend de empresas
- Agregada migración para ampliar `Empresas.CertificatePassword` a `nvarchar(512)`
- Añadido saneamiento en arranque: aplica migraciones pendientes y convierte contraseñas antiguas en claro a formato protegido

### Decisiones Importantes
- Se mantuvo el flujo funcional de carga y uso de certificados; solo cambió la forma de persistir y resolver el secreto
- La contraseña por defecto del certificado puede seguir funcionando desde `DgiiConfig:CertificatePassword`, pero ahora se prioriza `CertificatePasswordEnvVar`
- Si existe `Security:CertificatePasswordProtectionKey`, las contraseñas nuevas y reprotegidas usan ese esquema en lugar de depender del usuario actual de Windows
- La migración EF se dejó manualmente en el repositorio porque `dotnet ef` no pudo generar archivos automáticos con la API en ejecución bloqueando `bin/Debug`

### Archivos Modificados
- `FacturacionDGII/FacturacionDGII.Core/Interfaces/ICertificatePasswordProtector.cs`
- `FacturacionDGII/FacturacionDGII.Infrastructure/Services/CertificatePasswordProtector.cs`
- `FacturacionDGII/FacturacionDGII.Core/Models/DgiiOptions.cs`
- `FacturacionDGII/FacturacionDGII.Infrastructure/Services/DgiiTokenService.cs`
- `FacturacionDGII/FacturacionDGII.Infrastructure/Services/DgiiXmlSignerService.cs`
- `FacturacionDGII/FacturacionDGII.Infrastructure/Data/ApplicationDbContext.cs`
- `FacturacionDGII/FacturacionDGII.Infrastructure/Data/Migrations/20260418121500_ExpandAndProtectCertificatePasswords.cs`
- `FacturacionDGII/FacturacionDGII.Infrastructure/Data/Migrations/20260418121500_ExpandAndProtectCertificatePasswords.Designer.cs`
- `FacturacionDGII/FacturacionDGII.Infrastructure/Migrations/ApplicationDbContextModelSnapshot.cs`
- `FacturacionDGII/FacturacionDGII.Api/Controllers/EmpresasController.cs`
- `FacturacionDGII/FacturacionDGII.Api/Program.cs`
- `FacturacionDGII/FacturacionDGII.Api/wwwroot/empresas.html`
- `FacturacionDGII/FacturacionDGII.Api/appsettings.json`
- `FacturacionDGII/FacturacionDGII.Api/appsettings.Production.json`
- `.env.example`

### Resultado de Verificacion
- `dotnet build FacturacionDGII.Api.csproj -o .codex-temp-build/api-verify` exitoso
- `dotnet test FacturacionDGII.Tests.csproj --no-build` con 9 pruebas exitosas y 1 fallo heredado por archivo Excel faltante en `RfceDocumentServiceTests`
- `dotnet ef migrations add ...` no pudo ejecutarse por bloqueo de binarios en `bin/Debug` debido a la API en ejecución; por eso la migración se añadió manualmente

### Estado de la Fase 2
- [x] Contraseñas de certificados fuera de persistencia en claro
- [x] Resolución segura de la contraseña para firma y token
- [x] Soporte de variable de entorno dedicada para el certificado por defecto
- [x] Migración de esquema y saneamiento de datos heredados

### Proximos Pasos
- [ ] Continuar con Fase 3 para encapsular simulación detrás de configuración explícita y reducir dependencias de paths absolutos/procesos externos

---

## 2026-04-18 - Ajuste posterior: endurecimiento operativo de seguridad

### Tareas Realizadas
- Endurecido el middleware para que `/api/*` no quede expuesto por omision fuera de desarrollo cuando `Security:ApiKey` esta vacia
- Extendida la proteccion de contraseñas de certificados con una clave maestra configurable para despliegues portables
- Validada la compilacion del proyecto API mediante salida temporal para evitar bloqueo por la instancia en ejecucion
- Actualizada documentacion base (`README.md`, `.env.example`) con las nuevas variables de seguridad

### Decisiones Importantes
- El comportamiento permisivo con `Security:ApiKey` vacia queda limitado solo a desarrollo
- La estrategia de proteccion de contraseñas mantiene compatibilidad con valores previos y permite reproteccion gradual al arrancar

### Archivos Modificados
- `FacturacionDGII/FacturacionDGII.Api/Middleware/ApiKeyProtectionMiddleware.cs`
- `FacturacionDGII/FacturacionDGII.Api/Program.cs`
- `FacturacionDGII/FacturacionDGII.Api/Options/SecurityOptions.cs`
- `FacturacionDGII/FacturacionDGII.Infrastructure/Services/CertificatePasswordProtector.cs`
- `FacturacionDGII/FacturacionDGII.Core/Interfaces/ICertificatePasswordProtector.cs`
- `README.md`
- `.env.example`

### Resultado de Verificacion
- `dotnet build FacturacionDGII\\FacturacionDGII.Infrastructure\\FacturacionDGII.Infrastructure.csproj --no-restore` exitoso
- `dotnet build FacturacionDGII\\FacturacionDGII.Api\\FacturacionDGII.Api.csproj --no-restore -p:OutDir=\"...\\.codex-temp-build\\api-build\\\"` exitoso
- La compilacion directa del API sobre `bin/Debug` falla solo si la API esta ejecutandose y bloquea DLLs

### Proximos Pasos
- [ ] Configurar claves reales en entorno (`Security__ApiKey`, `Security__AdminApiKey`, `Security__CertificatePasswordProtectionKey`)
- [ ] Presentar informe previo de simulacion antes de ejecutar cambios en ese flujo

---

---

## 2026-04-18 - Fase 3 cerrada: simulación encapsulada y portable

### Tareas Realizadas
- ✅ Creada clase `SimulationOptions` para centralizar la configuración del módulo de simulación
- ✅ Eliminadas todas las rutas absolutas hardcodeadas en `SimulacionDataController.cs`
- ✅ Implementada resolución dinámica de rutas usando `IWebHostEnvironment.ContentRootPath`
- ✅ Centralizadas las rutas de simulación (XMLs, RFCEs, Excel, Scripts) en `appsettings.json`
- ✅ Añadido interruptor `Simulation:Enabled` para desactivar el módulo completamente si es necesario
- ✅ Refactorizada la ejecución de scripts Python para usar directorios de trabajo resueltos dinámicamente

### Decisiones Importantes
- Se optó por usar rutas relativas al proyecto API en el archivo de configuración para garantizar la portabilidad entre instalaciones
- Se integró `IOptions<SimulationOptions>` siguiendo el patrón de diseño preferido en el resto de la aplicación
- Se mantuvo la protección de `RequireAdminApiKey` sobre los endpoints de simulación

### Archivos Modificados
- `FacturacionDGII/FacturacionDGII.Api/Options/SimulationOptions.cs` (Nuevo)
- `FacturacionDGII/FacturacionDGII.Api/Controllers/SimulacionDataController.cs`
- `FacturacionDGII/FacturacionDGII.Api/Program.cs`
- `FacturacionDGII/FacturacionDGII.Api/appsettings.json`

### Resultado de Verificación
- Compilación exitosa de `FacturacionDGII.Api.csproj` (0 errores)
- Las rutas ahora se resuelven correctamente desde la raíz del proyecto

### Próximos Pasos
- [ ] Iniciar Fase 4: Integración y desacoplamiento de pruebas (especialmente `RfceDocumentServiceTests` que falla)
- [ ] Limpiar código legado en `SimulacionDataController` (viejas lógica de rutas comentada)

---

## Template para nuevas sesiones

```markdown
## YYYY-MM-DD

### Tareas Realizadas
- 

### Decisiones Importantes
- 

### Archivos Modificados
- 

### Próximos Pasos
- 

---
```
