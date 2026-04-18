(function () {
    // Configuración del menú principal
    const MENU_CONFIG = [
        { id: 'empresas', label: 'Empresas', hint: 'Gestión multi-tenant', icon: '&#127970;', href: '/empresas.html', page: 'empresas' },
        { divider: true },
        { id: 'facturas', label: 'Facturas e-CF', hint: 'Comprobantes electrónicos', icon: '&#128196;', href: '/index.html', page: 'dashboard' },
        { id: 'aprobaciones', label: 'Aprobaciones', hint: 'Flujo ACECF', icon: '&#129309;', href: '/aprobaciones-comerciales.html', page: 'aprobaciones' },
        { divider: true },
        { id: 'simulacion', label: 'Simulación', hint: 'Metas DGII', icon: '&#128200;', href: '/simulacion-ecf.html', page: 'simulacion' },
        { id: 'instructivo', label: 'Instructivo', hint: 'Guía operativa', icon: '&#128214;', href: '/instructivo-operativo.html', page: 'instructivo' }
    ];

    function getCurrentPage() {
        return document.body.dataset.portalPage || 'dashboard';
    }

    function renderSidebar() {
        const sidebar = document.querySelector('.sidebar');
        if (!sidebar) return;

        const currentPage = getCurrentPage();
        const empresaSelector = document.getElementById('globalEmpresaSelector');
        const empresaId = empresaSelector?.value || '';

        // Generar HTML del menú
        const menuHTML = MENU_CONFIG.map(item => {
            if (item.divider) return '<hr class="nav-divider">';

            const isActive = item.page === currentPage;
            const href = item.page === 'dashboard' && empresaId
                ? `${item.href}?empresaId=${empresaId}`
                : item.href;

            return `
                <a href="${href}"
                   class="nav-link ${isActive ? 'active' : ''}"
                   data-page="${item.page}"
                   title="${item.label} - ${item.hint}">
                    <div class="nav-link-icon">${item.icon}</div>
                    <div class="nav-link-content">
                        <strong>${item.label}</strong>
                        <span>${item.hint}</span>
                    </div>
                </a>
            `;
        }).join('');

        sidebar.innerHTML = `
            <div class="sidebar-header">
                <div class="sidebar-brand">
                    <div class="sidebar-logo">A</div>
                    <div class="sidebar-brand-text">
                        <div class="sidebar-title">Antigravity</div>
                        <div class="sidebar-subtitle">Portal DGII</div>
                    </div>
                </div>
            </div>
            <nav class="nav-links" aria-label="Navegación principal">
                ${menuHTML}
            </nav>
            <div class="sidebar-footer">
                <div class="sidebar-version">v2.0</div>
            </div>
        `;
    }

    function renderPageHeader() {
        const mainContent = document.querySelector('.main-content');
        if (!mainContent) return;

        // Verificar si ya existe un header unificado
        let unifiedHeader = document.querySelector('.unified-header');
        if (unifiedHeader) return;

        // Obtener configuración de la página actual
        const pageConfig = getPageConfig();

        // Crear el header unificado
        const headerHTML = `
            <header class="unified-header">
                <div class="header-main">
                    <div class="header-titles">
                        <div class="eyebrow">${pageConfig.eyebrow}</div>
                        <h1>${pageConfig.title}</h1>
                        <p>${pageConfig.description}</p>
                    </div>
                    <div class="header-actions">
                        <!-- Theme Toggle Centralizado -->
                        <div class="theme-toggle-container" role="group" aria-label="Selector de tema" style="margin-right: 1rem;">
                            <button type="button" class="theme-toggle-btn" data-theme-option="light" aria-label="Cambiar a tema claro" title="Claro" onclick="window.ThemeManager && window.ThemeManager.setTheme('light')">
                                <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="4"/><path d="M12 2v2"/><path d="M12 20v2"/><path d="m4.93 4.93 1.41 1.41"/><path d="m17.66 17.66 1.41 1.41"/><path d="M2 12h2"/><path d="M20 12h2"/><path d="m6.34 17.66-1.41 1.41"/><path d="m19.07 4.93-1.41 1.41"/></svg>
                            </button>
                            <button type="button" class="theme-toggle-btn active" data-theme-option="dark" aria-label="Cambiar a tema oscuro" title="Oscuro" onclick="window.ThemeManager && window.ThemeManager.setTheme('dark')">
                                <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 3a6 6 0 0 0 9 9 9 9 0 1 1-9-9Z"/></svg>
                            </button>
                            <button type="button" class="theme-toggle-btn" data-theme-option="system" aria-label="Usar tema del sistema" title="Sistema" onclick="window.ThemeManager && window.ThemeManager.setTheme('system')">
                                <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect width="20" height="14" x="2" y="3" rx="2"/><line x1="8" x2="16" y1="21" y2="21"/><line x1="12" x2="12" y1="17" y2="21"/></svg>
                            </button>
                        </div>
                        <div class="company-selector-container">
                            <label for="globalEmpresaSelector">Empresa Activa</label>
                            <select id="globalEmpresaSelector" class="form-control" onchange="onGlobalEmpresaChange()">
                                <option value="">Cargando empresas...</option>
                            </select>
                        </div>
                    </div>
                </div>
            </header>
        `;

        // Insertar al inicio del main-content
        mainContent.insertAdjacentHTML('afterbegin', headerHTML);
    }

    function getPageConfig() {
        const page = getCurrentPage();
        const configs = {
            empresas: {
                eyebrow: 'Configuración',
                title: 'Gestión de Empresas',
                description: 'Administre los emisores multi-tenant y sus certificados digitales.'
            },
            dashboard: {
                eyebrow: 'Facturación Electrónica',
                title: 'Facturas e-CF',
                description: 'Cargue, valide y envíe comprobantes fiscales electrónicos a la DGII.'
            },
            aprobaciones: {
                eyebrow: 'Flujo Comercial',
                title: 'Aprobaciones ACECF',
                description: 'Gestión centralizada para la generación y envío de aprobaciones comerciales.'
            },
            simulacion: {
                eyebrow: 'Certificación',
                title: 'Simulación de Metas',
                description: 'Verifique el cumplimiento de requisitos DGII antes de la certificación formal.'
            },
            instructivo: {
                eyebrow: 'Soporte y Guía',
                title: 'Instructivo Operativo',
                description: 'Orden crítico para el envío de ECF y RFCE durante la certificación.'
            }
        };
        return configs[page] || configs.dashboard;
    }

    // Función global para cambio de empresa
    window.onGlobalEmpresaChange = async function() {
        const selector = document.getElementById('globalEmpresaSelector');
        const empresaId = selector?.value || '';

        // Guardar en localStorage
        localStorage.setItem('activeEmpresaId', empresaId);

        // Dispatch event para que las páginas escuchen
        window.dispatchEvent(new CustomEvent('empresaChanged', { detail: { empresaId } }));

        // Recargar datos si existen funciones específicas de la página
        if (typeof loadDocuments === 'function') loadDocuments();
        if (typeof loadRfceDocuments === 'function') loadRfceDocuments();
        if (typeof loadSendLog === 'function') loadSendLog();
        if (typeof loadAcecfDocuments === 'function') loadAcecfDocuments();
        if (typeof loadSimulationData === 'function') loadSimulationData();
    };

    // Cargar empresas en el selector global
    async function loadGlobalEmpresas() {
        const selector = document.getElementById('globalEmpresaSelector');
        if (!selector) return;

        try {
            const res = await fetch('/api/empresas');
            if (!res.ok) throw new Error('Failed to load empresas');

            const empresas = await res.json();

            let options = '<option value="">Seleccione una empresa...</option>';
            empresas.forEach(emp => {
                const rnc = emp.rnc || 'N/A';
                const razon = emp.razonSocial || 'Sin nombre';
                options += `<option value="${emp.id}">${razon} (${rnc})</option>`;
            });
            selector.innerHTML = options;

            // Restaurar selección previa
            const savedId = localStorage.getItem('activeEmpresaId');
            if (savedId && Array.from(selector.options).some(o => o.value === savedId)) {
                selector.value = savedId;
                // Disparar evento inicial
                window.dispatchEvent(new CustomEvent('empresaChanged', { detail: { empresaId: savedId } }));
            }
        } catch (err) {
            console.error('Error loading empresas:', err);
            selector.innerHTML = '<option value="">Error al cargar empresas</option>';
        }
    }

    // Inicialización
    function init() {
        renderSidebar();
        renderPageHeader();
        loadGlobalEmpresas();

        // Auto-refresh de empresas cada 5 minutos
        setInterval(loadGlobalEmpresas, 300000);
    }

    // Exportar funciones globales
    window.portalNavigation = {
        refresh: renderSidebar,
        getCurrentPage,
        getPageConfig
    };

    // Inicializar cuando el DOM esté listo
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})();
