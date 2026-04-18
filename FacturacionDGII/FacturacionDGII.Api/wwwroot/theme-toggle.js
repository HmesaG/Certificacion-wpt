/**
 * Theme Toggle Manager
 * Sistema de cambio de tema Dark/Light para Portal DGII
 * Persistencia en localStorage con soporte para preferencias del sistema
 */

(function() {
    'use strict';

    // Configuración
    const CONFIG = {
        storageKey: 'antigravity-theme-preference',
        attributeName: 'data-theme',
        transitionClass: 'theme-transition',
        defaultTheme: 'dark'
    };

    // Iconos SVG para los botones
    const ICONS = {
        sun: `<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="4"/><path d="M12 2v2"/><path d="M12 20v2"/><path d="m4.93 4.93 1.41 1.41"/><path d="m17.66 17.66 1.41 1.41"/><path d="M2 12h2"/><path d="M20 12h2"/><path d="m6.34 17.66-1.41 1.41"/><path d="m19.07 4.93-1.41 1.41"/></svg>`,
        moon: `<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 3a6 6 0 0 0 9 9 9 9 0 1 1-9-9Z"/></svg>`,
        monitor: `<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect width="20" height="14" x="2" y="3" rx="2"/><line x1="8" x2="16" y1="21" y2="21"/><line x1="12" x2="12" y1="17" y2="21"/></svg>`
    };

    /**
     * Detecta la preferencia de tema del sistema
     */
    function getSystemPreference() {
        if (window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches) {
            return 'dark';
        }
        return 'light';
    }

    /**
     * Obtiene el tema guardado o usa el default
     */
    function getStoredTheme() {
        try {
            const stored = localStorage.getItem(CONFIG.storageKey);
            if (stored) {
                return stored;
            }
        } catch (e) {
            console.warn('ThemeManager: localStorage no disponible');
        }
        return null;
    }

    /**
     * Guarda el tema seleccionado
     */
    function storeTheme(theme) {
        try {
            localStorage.setItem(CONFIG.storageKey, theme);
        } catch (e) {
            console.warn('ThemeManager: No se pudo guardar el tema');
        }
    }

    /**
     * Aplica el tema al documento
     */
    function applyTheme(theme) {
        const html = document.documentElement;
        const body = document.body;

        // Agregar clase de transición
        if (body) {
            body.classList.add(CONFIG.transitionClass);
        }

        // Aplicar tema
        if (theme === 'system') {
            const systemTheme = getSystemPreference();
            html.setAttribute(CONFIG.attributeName, systemTheme);
        } else {
            html.setAttribute(CONFIG.attributeName, theme);
        }

        // Actualizar meta theme-color para móviles
        updateMetaThemeColor(theme);

        // Actualizar botones si existen
        updateToggleButtons(theme);

        // Disparar evento personalizado
        window.dispatchEvent(new CustomEvent('themeChanged', {
            detail: { theme: theme, effectiveTheme: theme === 'system' ? getSystemPreference() : theme }
        }));

        // Remover clase de transición después del cambio
        setTimeout(() => {
            if (body) {
                body.classList.remove(CONFIG.transitionClass);
            }
        }, 350);
    }

    /**
     * Actualiza el meta theme-color para la barra de estado móvil
     */
    function updateMetaThemeColor(theme) {
        const effectiveTheme = theme === 'system' ? getSystemPreference() : theme;
        const color = effectiveTheme === 'dark' ? '#020617' : '#f8fafc';

        let meta = document.querySelector('meta[name="theme-color"]');
        if (!meta) {
            meta = document.createElement('meta');
            meta.name = 'theme-color';
            document.head.appendChild(meta);
        }
        meta.content = color;
    }

    /**
     * Crea el botón de toggle de tema
     */
    function createThemeToggle(variant = 'default') {
        const container = document.createElement('div');
        container.className = 'theme-toggle-container';
        container.setAttribute('role', 'group');
        container.setAttribute('aria-label', 'Selector de tema');

        const themes = [
            { id: 'light', label: 'Claro', icon: ICONS.sun },
            { id: 'dark', label: 'Oscuro', icon: ICONS.moon },
            { id: 'system', label: 'Sistema', icon: ICONS.monitor }
        ];

        const currentTheme = getStoredTheme() || CONFIG.defaultTheme;

        themes.forEach(({ id, label, icon }) => {
            const button = document.createElement('button');
            button.type = 'button';
            button.className = `theme-toggle-btn ${id === currentTheme ? 'active' : ''}`;
            button.setAttribute('data-theme-option', id);
            button.setAttribute('aria-label', `Cambiar a tema ${label}`);
            button.setAttribute('title', label);
            button.innerHTML = icon;

            button.addEventListener('click', () => {
                setTheme(id);
                updateToggleButtons(id);
            });

            container.appendChild(button);
        });

        // Variantes de estilo
        if (variant === 'minimal') {
            container.classList.add('theme-toggle-minimal');
        } else if (variant === 'sidebar') {
            container.classList.add('theme-toggle-sidebar');
        }

        return container;
    }

    /**
     * Actualiza el estado visual de los botones
     */
    function updateToggleButtons(activeTheme) {
        document.querySelectorAll('.theme-toggle-btn').forEach(btn => {
            const themeOption = btn.getAttribute('data-theme-option');
            if (themeOption === activeTheme) {
                btn.classList.add('active');
                btn.setAttribute('aria-pressed', 'true');
            } else {
                btn.classList.remove('active');
                btn.setAttribute('aria-pressed', 'false');
            }
        });
    }

    /**
     * Establece el tema activo
     */
    function setTheme(theme) {
        storeTheme(theme);
        applyTheme(theme);
    }

    /**
     * Toggle entre dark/light
     */
    function toggleTheme() {
        const current = getStoredTheme() || CONFIG.defaultTheme;
        const newTheme = current === 'dark' ? 'light' : 'dark';
        setTheme(newTheme);
    }

    /**
     * Inicializa el sistema de temas
     */
    function init(options = {}) {
        const stored = getStoredTheme();
        const initialTheme = stored || options.defaultTheme || CONFIG.defaultTheme;

        // Aplicar tema inmediatamente para evitar flash
        applyTheme(initialTheme);

        // Escuchar cambios en preferencias del sistema
        if (window.matchMedia) {
            const mediaQuery = window.matchMedia('(prefers-color-scheme: dark)');
            mediaQuery.addEventListener('change', (e) => {
                const currentStored = getStoredTheme();
                if (currentStored === 'system' || !currentStored) {
                    applyTheme('system');
                }
            });
        }

        // Crear toggle automáticamente si se especifica
        if (options.autoInject) {
            injectToggle(options.injectTarget, options.variant);
        }

        // Exponer API global
        window.ThemeManager = {
            setTheme,
            toggleTheme,
            getCurrentTheme: () => getStoredTheme() || CONFIG.defaultTheme,
            getEffectiveTheme: () => {
                const theme = getStoredTheme() || CONFIG.defaultTheme;
                return theme === 'system' ? getSystemPreference() : theme;
            },
            createThemeToggle
        };

        console.log('✓ ThemeManager inicializado. Tema:', initialTheme);
    }

    /**
     * Inyecta el toggle en el DOM
     */
    function injectToggle(targetSelector, variant = 'default') {
        const target = targetSelector
            ? document.querySelector(targetSelector)
            : document.getElementById('theme-toggle-mount') || document.querySelector('.sidebar') || document.querySelector('header') || document.body;

        if (target) {
            const toggle = createThemeToggle(variant);

            // Si es el contenedor designado
            if (target.id === 'theme-toggle-mount') {
                target.appendChild(toggle);
            }
            // Posicionamiento según el contenedor
            else if (target.classList.contains('sidebar')) {
                // Insertar al final del sidebar
                target.appendChild(toggle);
            } else if (target.tagName === 'HEADER') {
                // Insertar al final del header
                target.appendChild(toggle);
            } else {
                // Posición fija en la esquina
                toggle.style.cssText = 'position:fixed;top:1rem;right:1rem;z-index:1000;';
                document.body.appendChild(toggle);
            }
        }
    }

    // Inicializar de forma robusta sin inyección DOM
    function robustInit() {
        init({ autoInject: false });
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', robustInit);
    } else {
        robustInit();
    }
})();
