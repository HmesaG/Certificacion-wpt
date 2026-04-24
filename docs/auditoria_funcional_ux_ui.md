# Auditoría Funcional y UX/UI — Certificacion-wpt Portal

> **Fecha:** 2026-04-22  
> **Versión Auditada:** Portal DGII v2.0  
> **Alcance:** 6 módulos frontend, 2 CSS frameworks, 3 JS utilities, 18 archivos wwwroot  

---

## Resumen Ejecutivo

El portal presenta una arquitectura UI madura basada en el **Antigravity Design System v2.0** con soporte Dark/Light mode, glassmorphism premium, y un sistema de navegación consistente. Sin embargo, se identificaron **32 hallazgos** categorizados entre inconsistencias de diseño, gaps de accesibilidad, debt técnico CSS, y oportunidades de mejora funcional.

| Severidad | Cantidad | Descripción |
|-----------|----------|-------------|
| 🔴 Crítico | 4 | Bloquean funcionalidad o causan errores visibles |
| 🟠 Alto | 8 | Impactan la experiencia pero no bloquean |
| 🟡 Medio | 12 | Inconsistencias visuales o debt técnico |
| 🟢 Bajo | 8 | Mejoras opcionales de polish |

---

## 1. Arquitectura CSS — Design System Compliance

### 1.1 🟡 Duplicación de `--glass-blur` tokens
- **Archivo:** [design-system.css](file:///e:/Empresas/GMV/Proyectos%20Antigravity/Certificacion-wpt/FacturacionDGII/FacturacionDGII.Api/wwwroot/design-system.css)
- **Líneas:** L153-162 y L234-237
- Las variables `--glass-blur`, `--glass-blur-heavy`, `--backdrop-blur` están definidas **dos veces** en `:root`. La segunda declaración (L234) sobreescribe la primera (L153) con valores menores (16px vs 20px, 24px vs 40px).
- **Impacto:** El glassmorphism real es menos intenso de lo diseñado originalmente.
- **Remediación:** Eliminar el bloque duplicado L234-237.

### 1.2 🟡 Inconsistencia en importación de CSS entre páginas

| Página | `design-system.css` | `portal-styles.css` | Método |
|--------|:-------------------:|:--------------------:|--------|
| dashboard.html | ❌ No directo | ✅ Sí | Vía `@import` en portal-styles |
| empresas.html | ❌ No directo | ✅ Sí | Vía `@import` en portal-styles |
| comprobantes-ecf.html | ❌ No directo | ✅ Sí | Vía `@import` en portal-styles |
| aprobaciones.html | ✅ Explícito | ✅ Sí | Doble carga |
| simulacion-ecf.html | ✅ Explícito | ✅ Sí | Doble carga |
| instructivo.html | ✅ Explícito | ✅ Sí | Doble carga |

- `portal-styles.css` L1 ya contiene `@import url('design-system.css')`, por lo que las páginas que también importan `design-system.css` directamente lo cargan **dos veces**.
- **Impacto:** Rendimiento menor por parseo CSS duplicado; no causa errores visuales pero es debt técnico.
- **Remediación:** Estandarizar: o todas importan solo `portal-styles.css`, o se elimina el `@import` de portal-styles y todas importan ambos explícitamente.

### 1.3 🟢 Inline styles extensivos en simulacion-ecf.html
- **Archivo:** [simulacion-ecf.html](file:///e:/Empresas/GMV/Proyectos%20Antigravity/Certificacion-wpt/FacturacionDGII/FacturacionDGII.Api/wwwroot/simulacion-ecf.html)
- El archivo tiene **2,282 líneas** y ~111KB. Gran parte del peso viene de estilos inline en el bloque de impresión (L1700-1980) que definen un sistema de layout completo para representaciones impresas.
- **Impacto:** Mantenibilidad reducida; los estilos de impresión no se benefician del design system.
- **Remediación:** Extraer los estilos de impresión a un archivo `print-representation.css` dedicado.

---

## 2. Navegación y Estado Global

### 2.1 🔴 Header duplicado en comprobantes-ecf.html
- **Archivo:** [comprobantes-ecf.html](file:///e:/Empresas/GMV/Proyectos%20Antigravity/Certificacion-wpt/FacturacionDGII/FacturacionDGII.Api/wwwroot/comprobantes-ecf.html) L58-66
- La página define su propio `<header class="unified-header">` inline **Y** `portal-navigation.js` L110-149 inyecta otro dinámicamente vía `renderPageHeader()`.
- La función verifica `if (unifiedHeader) return;` (L115), así que no se duplica visualmente, pero la lógica falla silenciosamente: el header estático no contiene el **theme toggle** ni el **company selector** que sí inyecta la versión dinámica.
- **Impacto:** En comprobantes-ecf.html el usuario **no tiene** selector de empresa ni tema en el header. Solo funciona la propagación vía URL parameter o localStorage previo.
- **Remediación:** Eliminar el header estático de comprobantes-ecf.html L58-66 para que `renderPageHeader()` lo inyecte con todos los controles.

### 2.2 🔴 Header duplicado en aprobaciones-comerciales.html  
- **Archivo:** [aprobaciones-comerciales.html](file:///e:/Empresas/GMV/Proyectos%20Antigravity/Certificacion-wpt/FacturacionDGII/FacturacionDGII.Api/wwwroot/aprobaciones-comerciales.html) L28-36
- Mismo problema que 2.1. Header estático bloquea la inyección dinámica.
- **Impacto:** Sin selector de empresa ni theme toggle en el header.

### 2.3 🟠 Company selector no propaga a simulacion-ecf
- **Archivo:** [portal-navigation.js](file:///e:/Empresas/GMV/Proyectos%20Antigravity/Certificacion-wpt/FacturacionDGII/FacturacionDGII.Api/wwwroot/portal-navigation.js) L161-165
- `onGlobalEmpresaChange()` llama a `loadSimulationData` si existe, pero en simulacion-ecf.html no existe ninguna función con ese nombre. Las funciones reales son `loadLiveDocuments()`, `loadRfceSimulados()`, `loadOverview()`.
- **Impacto:** Cambiar empresa en simulación no refresca los datos.
- **Remediación:** Agregar `window.loadSimulationData = async () => { await loadLiveDocuments(); await loadRfceSimulados(); loadOverview(); }` en simulacion-ecf.html.

### 2.4 🟠 `keepEmpresaContext` solo aplicado a comprobantes
- **Archivo:** [portal-navigation.js](file:///e:/Empresas/GMV/Proyectos%20Antigravity/Certificacion-wpt/FacturacionDGII/FacturacionDGII.Api/wwwroot/portal-navigation.js) L6
- Solo `facturas` tiene `keepEmpresaContext: true`. Las páginas de aprobaciones y simulación también son empresa-dependientes pero no propagan `?empresaId=` al navegar vía sidebar.
- **Impacto:** Si el usuario navega a aprobaciones desde sidebar, pierde el contexto de empresa en la URL (fallback a localStorage funciona, pero es frágil).

---

## 3. Sistemas de Notificación — Inconsistencias

### 3.1 🟠 Tres implementaciones diferentes de `showNotice()`

| Módulo | Implementación | Comportamiento |
|--------|---------------|----------------|
| empresas.html L857-864 | Elemento único `#noticeBar` | Reemplaza mensaje anterior; timer 5s |
| simulacion-ecf.html L2224-2235 | Stack `#noticeStack` con append | Acumula notificaciones; timer diferenciado (4.2s/6.5s) |
| comprobantes-ecf.html | `#noticeBar` (similar a empresas) | Reemplaza mensaje anterior |
| aprobaciones.html | `#noticeBar` (similar a empresas) | Reemplaza mensaje anterior |

- **Impacto:** UX inconsistente — en simulación las notificaciones se apilan (correcto para operaciones multi-paso), en el resto se sobreescriben (se pierde contexto si hay errores seguidos).
- **Remediación:** Estandarizar en un componente `NotificationManager` global reutilizable.

### 3.2 🟡 Notificación con encoding roto en empresas.html
- **Archivo:** [empresas.html](file:///e:/Empresas/GMV/Proyectos%20Antigravity/Certificacion-wpt/FacturacionDGII/FacturacionDGII.Api/wwwroot/empresas.html) L873
- `showNotice('Empresa activa filtrada en esta sesiÃ³n.', 'success')` — contiene `Ã³` (encoding mojibake de `ó`).
- **Impacto:** Texto corrupto visible al usuario.
- **Remediación:** Cambiar a `'Empresa activa filtrada en esta sesión.'`

---

## 4. Accesibilidad (WCAG 2.1)

### 4.1 🟠 Focus management ausente en modales
- Los modales XML (`#xmlModal` en simulacion-ecf.html L821-850) y empresa (`#empresaModal` en empresas.html) no implementan **focus trapping**. El usuario puede tabular fuera del modal mientras está abierto.
- Sin `role="dialog"` ni `aria-modal="true"` en ningún modal.
- **Remediación:** Agregar atributos ARIA y focus trap con JS.

### 4.2 🟠 Botones sin labels accesibles
- Múltiples botones usan solo iconos HTML entities sin `aria-label`:
  - empresas.html: botones de editar/eliminar empresa usan `&#9998;` y `&#128465;`
  - simulacion-ecf.html: botones de acción row usan texto pero sin `aria-label` descriptivo
- **Remediación:** Agregar `aria-label` descriptivos a todos los botones de solo-icono.

### 4.3 🟡 Contraste insuficiente en textos terciarios (modo dark)
- `--color-text-tertiary: var(--color-slate-500)` = `#64748b` sobre `--color-bg-canvas: #060b19`
- Ratio calculado: ~3.8:1 (falla WCAG AA para texto normal que requiere 4.5:1)
- **Impacto:** Textos `.text-muted` y subtítulos son difíciles de leer.
- **Remediación:** Usar `--color-slate-400` (#94a3b8) como mínimo para textos terciarios, ratio ~5.8:1.

### 4.4 🟡 Tablas sin `<caption>` ni `aria-label`
- Ninguna tabla en el portal tiene `<caption>` o `aria-label` para lectores de pantalla.

---

## 5. Responsive Design

### 5.1 🟠 Dashboard hero se desborda en mobile estrecho
- [dashboard.html](file:///e:/Empresas/GMV/Proyectos%20Antigravity/Certificacion-wpt/FacturacionDGII/FacturacionDGII.Api/wwwroot/dashboard.html) L22-43
- `.dashboard-hero::after` crea un orbe decorativo con `width: 320px; height: 320px` en posición absoluta. En viewports <400px, esto causa overflow horizontal.
- **Remediación:** Agregar `overflow: hidden` al `.dashboard-hero` (ya presente, correcto ✅) — verificado, ya tiene `overflow: hidden`. Sin embargo, el pseudo-elemento usa `inset: auto -10%` lo cual empuja fuera del contenedor. Cambiar a `right: -5%`.

### 5.2 🟡 Sidebar collapse pierde nav-divider
- `portal-styles.css` L1471-1514: En viewport ≤1024px el sidebar colapsa pero los `<hr class="nav-divider">` siguen ocupando espacio visual sin propósito.
- **Remediación:** Agregar `.sidebar .nav-divider { display: none; }` dentro del media query.

### 5.3 🟡 Tab bar scroll sin indicador visual
- `portal-styles.css` L1540-1548: En mobile, `.tab-bar` se hace scrollable horizontalmente pero sin indicador de scroll (sin gradiente de fade ni scroll indicators).
- **Impacto:** En simulación (4+ tabs) el usuario no sabe que hay más tabs fuera de vista.

---

## 6. State Management & Data Flow

### 6.1 🔴 `loadSimulationData` function missing
- Como detallado en 2.3, la función referenciada por `portal-navigation.js` no existe en `simulacion-ecf.html`.

### 6.2 🔴 Error silencioso en `generarRfceDesdeExcel()`
- [simulacion-ecf.html](file:///e:/Empresas/GMV/Proyectos%20Antigravity/Certificacion-wpt/FacturacionDGII/FacturacionDGII.Api/wwwroot/simulacion-ecf.html) L1106-1127
- La función usa `updateBusy()` sin haber llamado `beginBusy()` primero. Si `beginBusy` no fue llamado, el overlay busy no se muestra, pero `updateBusy` intenta modificar elementos que podrían no estar visibles.
- Llama a `loadRfceSimulated()` (L1120) pero la función real se llama `loadRfceSimulados()` — **typo que causa crash silencioso**.
- **Impacto:** La generación RFCE desde Excel completa pero no refresca la tabla.
- **Remediación:** Cambiar `loadRfceSimulated()` → `loadRfceSimulados()` y agregar `beginBusy()`.

### 6.3 🟡 `adminApiKey` no definida en simulación
- `simulacion-ecf.html` L1113 usa `adminApiKey` en el header pero esta variable no está definida en el scope del archivo. `auth-client.js` exporta keys pero no como `adminApiKey`.
- **Impacto:** El header `X-Admin-Api-Key` enviará `undefined`, posiblemente rechazado por el backend.

### 6.4 🟡 History filter heurístico frágil
- L2175-2178: Filtra NCFs de simulación con `numPart >= 100` — esto es una heurística que puede fallar si secuencias reales superan 100.
- **Impacto:** Potencial mezcla de documentos reales con simulados en el historial.

---

## 7. Componentes UI — Hallazgos Específicos

### 7.1 🟠 Busy overlay no bloquea scroll del body
- [simulacion-ecf.html](file:///e:/Empresas/GMV/Proyectos%20Antigravity/Certificacion-wpt/FacturacionDGII/FacturacionDGII.Api/wwwroot/simulacion-ecf.html) L777-815
- `beginBusy()` muestra el overlay pero no agrega `overflow: hidden` al body. El usuario puede hacer scroll debajo del overlay durante operaciones largas (3 pasos de regeneración).
- **Remediación:** Agregar `document.body.style.overflow = 'hidden'` en `beginBusy()` y restaurar en `endBusy()`.

### 7.2 🟡 XML modal sin escape de tecla
- El modal XML no cierra con `Escape`. Solo cierra con el botón X o click fuera.
- **Remediación:** Agregar listener `keydown` para `Escape`.

### 7.3 🟡 `confirm()` nativo rompe la estética premium
- Múltiples operaciones destructivas usan `confirm()` nativo del navegador (L1046, 1070, 1107, 2246).
- **Impacto:** Diálogo nativo gris rompe visualmente el glassmorphism premium.
- **Remediación:** Implementar un componente `ConfirmDialog` con el design system.

### 7.4 🟢 Status badge sin mapping exhaustivo
- Las clases `status-${status}` en tablas ECF y RFCE dependen de que el status backend coincida con clases CSS existentes. Si DGII retorna un status no mapeado, se renderiza sin estilo.
- **Remediación:** Agregar fallback CSS `.status-badge[class*="status-"]` con estilo neutral.

---

## 8. Performance & Carga

### 8.1 🟡 Google Fonts cargado sin preconnect
- Todas las páginas cargan `fonts.googleapis.com` sin `<link rel="preconnect">`.
- **Remediación:** Agregar antes del link CSS:
```html
<link rel="preconnect" href="https://fonts.googleapis.com">
<link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
```

### 8.2 🟢 highlight.js cargado globalmente en simulación
- `simulacion-ecf.html` L14-15 carga highlight.js (core + XML lang) para syntax highlighting del modal XML, pero estos scripts (~40KB) se cargan siempre aunque el usuario nunca abra un XML.
- **Remediación:** Cargar dinámicamente al primer uso del modal.

### 8.3 🟢 Logo-app.png pesa 890KB
- El favicon/logo pesa **890KB** — excesivo para un icono que se muestra a 40x40px.
- **Remediación:** Optimizar/comprimir a <50KB o usar formato WebP/AVIF.

---

## 9. Light Mode Compliance

### 9.1 🟡 `code-block` hardcoded a dark colors
- [comprobantes-ecf.html](file:///e:/Empresas/GMV/Proyectos%20Antigravity/Certificacion-wpt/FacturacionDGII/FacturacionDGII.Api/wwwroot/comprobantes-ecf.html) L38-48
- `.code-block { background: #0f172a; color: #e2e8f0; }` está hardcoded. En light mode, el bloque de código mantiene fondo dark, lo cual puede ser intencional (code blocks suelen ser dark) pero el borde `rgba(255,255,255,0.1)` será invisible.

### 9.2 🟡 Dashboard hero gradient hardcoded
- [dashboard.html](file:///e:/Empresas/GMV/Proyectos%20Antigravity/Certificacion-wpt/FacturacionDGII/FacturacionDGII.Api/wwwroot/dashboard.html) L27-31
- `.dashboard-hero` usa colores RGB hardcoded (`rgba(15, 23, 42, 0.92)`) que no responden al cambio de tema light/dark.
- **Impacto:** El hero se ve dark incluso en light mode.

### 9.3 🟡 Simulación inline colors ignoran tema
- Múltiples inline styles en simulacion-ecf.html usan colores hardcoded (e.g., `color: #a5b4fc` L906, `color:#94a3b8` L921, `color:#f87171` L924).
- **Impacto:** Estos elementos no responden al cambio dark→light.

---

## 10. Integridad de Navegación

### 10.1 🟢 `index.html` redirect correcto
- `index.html` (432 bytes) redirige a `/dashboard.html` — patrón correcto.

### 10.2 🟢 Sidebar versión label
- `portal-navigation.js` L67 muestra `v2.0` — consistente con el design system header.

### 10.3 🟢 Service Worker y PWA
- `sw.js` y `manifest.webmanifest` presentes — soporte offline básico disponible.

---

## Matriz de Priorización

| # | Hallazgo | Severidad | Esfuerzo | Impacto |
|---|----------|-----------|----------|---------|
| 2.1 | Header duplicado comprobantes | 🔴 Crítico | Bajo | Alto — sin company selector |
| 2.2 | Header duplicado aprobaciones | 🔴 Crítico | Bajo | Alto — sin company selector |
| 6.2 | Typo `loadRfceSimulated` → `loadRfceSimulados` | 🔴 Crítico | Bajo | Alto — crash silencioso |
| 2.3 | `loadSimulationData` missing | 🔴 Crítico | Bajo | Alto — empresa no refresca |
| 3.2 | Encoding mojibake empresas | 🟠 Alto | Bajo | Medio — texto corrupto |
| 7.1 | Busy overlay no bloquea scroll | 🟠 Alto | Bajo | Medio — UX confuso |
| 4.1 | Modales sin focus trap | 🟠 Alto | Medio | Medio — accesibilidad |
| 6.3 | `adminApiKey` undefined | 🟠 Alto | Bajo | Medio — request fallido |
| 3.1 | Notificaciones inconsistentes | 🟠 Alto | Alto | Medio — UX fragmentado |
| 1.1 | CSS tokens duplicados | 🟡 Medio | Bajo | Bajo — blur reducido |
| 1.2 | CSS doble carga | 🟡 Medio | Bajo | Bajo — performance |
| 4.3 | Contraste terciario | 🟡 Medio | Bajo | Medio — legibilidad |
| 9.2 | Hero no responde a tema | 🟡 Medio | Medio | Medio — light mode |

---

## Recomendaciones Inmediatas (Quick Wins)

> [!IMPORTANT]
> Los siguientes 5 cambios se pueden aplicar en menos de 30 minutos y resuelven los 4 hallazgos críticos:

1. **Eliminar headers estáticos** de `comprobantes-ecf.html` (L58-66) y `aprobaciones-comerciales.html` (L28-36) para que `renderPageHeader()` inyecte la versión completa con company selector y theme toggle.

2. **Fix typo** en `simulacion-ecf.html` L1120: `loadRfceSimulated()` → `loadRfceSimulados()`

3. **Agregar bridge function** en `simulacion-ecf.html`:
```javascript
window.loadSimulationData = async () => {
    await loadLiveDocuments();
    await loadRfceSimulados();
    loadOverview();
};
```

4. **Fix encoding** en `empresas.html` L873: `sesiÃ³n` → `sesión`

5. **Fix `beginBusy` missing** en `generarRfceDesdeExcel()` L1106: agregar `beginBusy('Generando RFCE desde Excel...', 'Generando RFCE')` antes del try.

---

## Notas de Conformidad

> [!NOTE]
> Esta auditoría es exclusivamente sobre **frontend UI/UX**. No se modificó ningún flujo protegido según `AGENTS.md`. Los hallazgos no afectan la lógica de generación, almacenamiento, firma, envío ni seguimiento de ECF y RFCE.
