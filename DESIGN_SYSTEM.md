# Sistema de Diseño Antigravity - Portal DGII

## Versión: 1.0

## Resumen

Sistema de diseño unificado para el Portal de Certificación DGII con soporte completo para **Dark Mode** y **Light Mode**, incluyendo detección automática de preferencias del sistema.

---

## Estructura de Archivos

```
FacturacionDGII.Api/wwwroot/
├── design-system.css      # Variables CSS y tokens de diseño
├── portal-styles.css      # Estilos de componentes (importa design-system.css)
├── theme-toggle.js        # Lógica de cambio de tema
├── index.html
├── empresas.html
└── simulacion-ecf.html
```

---

## Características del Sistema

### 🎨 Modos de Tema

1. **Dark Mode** (default) - Tema oscuro profesional
2. **Light Mode** - Tema claro para ambientes luminosos
3. **System** - Detecta automáticamente la preferencia del sistema operativo

### 📱 Responsive Design

- **Desktop**: Sidebar completo (280px)
- **Tablet**: Sidebar colapsado (80px) con iconos
- **Mobile**: Optimizado para pantallas pequeñas

### ♿ Accesibilidad

- Contraste WCAG AA compliant
- Estados de focus visibles
- Soporte para `prefers-reduced-motion`
- Navegación por teclado completa

---

## Variables CSS Principales

### Superficies

| Variable | Dark Mode | Light Mode |
|----------|-----------|------------|
| `--color-bg-canvas` | `#020617` | `#f1f5f9` |
| `--color-bg-surface` | `#0f172a` | `#f8fafc` |
| `--color-bg-elevated` | `#1e293b` | `#ffffff` |
| `--color-bg-card` | `rgba(30,41,59,0.7)` | `#ffffff` |

### Texto

| Variable | Dark Mode | Light Mode |
|----------|-----------|------------|
| `--color-text-primary` | `#f8fafc` | `#0f172a` |
| `--color-text-secondary` | `#94a3b8` | `#475569` |
| `--color-text-tertiary` | `#64748b` | `#64748b` |

### Estados

| Estado | Variable CSS |
|--------|--------------|
| Success | `--color-success-default`, `--color-success-bg` |
| Warning | `--color-warning-default`, `--color-warning-bg` |
| Danger | `--color-danger-default`, `--color-danger-bg` |
| Info | `--color-info-default`, `--color-info-bg` |

---

## Componentes

### Botones

```html
<button class="btn btn-primary">Primario</button>
<button class="btn btn-outline">Outline</button>
<button class="btn btn-small btn-outline">Pequeño</button>
```

### Cards

```html
<div class="card">Contenido</div>
<div class="card emphasis-card">Con énfasis</div>
```

### Badges de Estado

```html
<span class="status-badge status-success">Aceptado</span>
<span class="status-badge status-error">Error</span>
<span class="status-badge status-warning">Pendiente</span>
```

### Formularios

```html
<div class="form-group">
  <label>Campo</label>
  <input type="text" class="form-control" placeholder="Valor...">
</div>
```

---

## Uso del Theme Toggle

### En HTML

```html
<!-- Incluir el script -->
<script src="/theme-toggle.js" defer></script>

<!-- Botones de tema -->
<div class="theme-toggle-container" role="group" aria-label="Selector de tema">
  <button type="button" class="theme-toggle-btn" data-theme-option="light">
    <!-- Icono sol -->
  </button>
  <button type="button" class="theme-toggle-btn active" data-theme-option="dark">
    <!-- Icono luna -->
  </button>
  <button type="button" class="theme-toggle-btn" data-theme-option="system">
    <!-- Icono monitor -->
  </button>
</div>
```

### API JavaScript

```javascript
// Obtener tema actual
window.ThemeManager.getCurrentTheme();    // 'dark', 'light', o 'system'
window.ThemeManager.getEffectiveTheme();  // 'dark' o 'light'

// Cambiar tema
window.ThemeManager.setTheme('light');

// Toggle rápido
window.ThemeManager.toggleTheme();

// Evento de cambio
window.addEventListener('themeChanged', (e) => {
  console.log('Tema:', e.detail.theme);
  console.log('Efectivo:', e.detail.effectiveTheme);
});
```

---

## Patrones de Diseño

### Layout Estándar

```html
<div class="app-layout">
  <aside class="sidebar">
    <!-- Navegación -->
  </aside>
  <main class="main-content">
    <header><!-- Título y acciones --></header>
    <!-- Contenido -->
  </main>
</div>
```

### Grid de Estadísticas

```html
<div class="stats-grid">
  <div class="card">
    <span class="stat-label">Total</span>
    <span class="stat-value">1,234</span>
  </div>
</div>
```

### Tabs

```html
<div class="tab-bar">
  <button class="tab-btn active">Tab 1</button>
  <button class="tab-btn">Tab 2</button>
</div>

<div id="tab1" class="tab-panel active">...</div>
<div id="tab2" class="tab-panel">...</div>
```

---

## Transiciones y Animaciones

### Duraciones

- `--duration-fast`: 150ms
- `--duration-normal`: 250ms
- `--duration-slow`: 350ms

### Easing Functions

- `--ease-out`: `cubic-bezier(0, 0, 0.2, 1)`
- `--ease-bounce`: `cubic-bezier(0.34, 1.56, 0.64, 1)`
- `--ease-spring`: `cubic-bezier(0.175, 0.885, 0.32, 1.275)`

---

## Breakpoints Responsive

| Breakpoint | Ancho | Cambios |
|------------|-------|---------|
| sm | 640px | - |
| md | 768px | 2 columnas |
| lg | 1024px | Sidebar colapsa |
| xl | 1280px | - |
| 2xl | 1536px | - |

---

## Mejores Prácticas

1. **Siempre usar variables CSS** en lugar de valores hardcodeados
2. **Probar ambos temas** al agregar nuevos componentes
3. **Respetar prefers-reduced-motion** para usuarios sensibles
4. **Mantener contraste** mínimo WCAG AA (4.5:1)
5. **Usar las utilidades** existentes antes de crear nuevas clases

---

## Changelog

### v1.0 (2026-04-18)
- ✨ Lanzamiento inicial del Design System
- ✨ Soporte Dark/Light Mode
- ✨ Componentes base: buttons, cards, tables, forms
- ✨ Theme toggle con persistencia
- ✨ Responsive sidebar
- ✨ Documentación completa
