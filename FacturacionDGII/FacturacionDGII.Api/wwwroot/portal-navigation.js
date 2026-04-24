(function () {
    const MENU_CONFIG = [
        { id: 'dashboard', label: 'Dashboard', hint: 'Vista general del portal', icon: '&#127968;', href: '/dashboard.html', page: 'dashboard' },
        { id: 'empresas', label: 'Empresas', hint: 'Gestión multi-tenant', icon: '&#127970;', href: '/empresas.html', page: 'empresas' },
        { divider: true },
        { id: 'facturas', label: 'Comprobantes e-CF', hint: 'Comprobantes electrónicos', icon: '&#128196;', href: '/comprobantes-ecf.html', page: 'ecf', keepEmpresaContext: true },
        { id: 'aprobaciones', label: 'Aprobaciones', hint: 'Flujo ACECF', icon: '&#129309;', href: '/aprobaciones-comerciales.html', page: 'aprobaciones' },
        { divider: true },
        { id: 'simulacion', label: 'Simulación', hint: 'Metas DGII', icon: '&#128200;', href: '/simulacion-ecf.html', page: 'simulacion' },
        { id: 'instructivo', label: 'Instructivo', hint: 'Guía operativa', icon: '&#128214;', href: '/instructivo-operativo.html', page: 'instructivo' }
    ];

    function getCurrentPage() {
        return document.body.dataset.portalPage || 'dashboard';
    }

    function buildItemHref(item, empresaId) {
        if (item.keepEmpresaContext && empresaId) {
            return `${item.href}?empresaId=${empresaId}`;
        }

        return item.href;
    }

    function renderSidebar() {
        const sidebar = document.querySelector('.sidebar');
        if (!sidebar) return;

        const currentPage = getCurrentPage();
        const empresaSelector = document.getElementById('globalEmpresaSelector');
        const empresaId = empresaSelector?.value || localStorage.getItem('activeEmpresaId') || '';

        const menuHTML = MENU_CONFIG.map((item) => {
            if (item.divider) return '<hr class="nav-divider">';

            const isActive = item.page === currentPage;
            const href = buildItemHref(item, empresaId);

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
                    <div class="sidebar-logo">C</div>
                    <div class="sidebar-brand-text">
                        <div class="sidebar-title">Certificador WPT</div>
                        <div class="sidebar-subtitle">Portal DGII</div>
                    </div>
                </div>
            </div>
            <nav class="nav-links" aria-label="Navegacion principal">
                ${menuHTML}
            </nav>
            <div class="sidebar-footer">
                <div class="sidebar-version">v2.0</div>
            </div>
        `;
    }

    function getPageConfig() {
        const page = getCurrentPage();
        const configs = {
            dashboard: {
                eyebrow: 'Centro de Control',
                title: 'Dashboard Operativo',
                description: 'Acceso rápido a empresas, comprobantes e-CF, aprobaciones y simulación.'
            },
            empresas: {
                eyebrow: 'Configuración',
                title: 'Gestión de Empresas',
                description: 'Administre emisores, certificados y la vista filtrada de la empresa activa.'
            },
            ecf: {
                eyebrow: 'Facturación Electrónica',
                title: 'Comprobantes e-CF',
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

    function renderPageHeader() {
        const mainContent = document.querySelector('.main-content');
        if (!mainContent) return;

        const unifiedHeader = document.querySelector('.unified-header');
        if (unifiedHeader) return;

        const currentPage = getCurrentPage();
        const pageConfig = getPageConfig();

        // On dashboard, we hide titles to avoid duplication with the Hero section
        const titlesHTML = currentPage === 'dashboard' ? '' : `
            <div class="header-titles">
                <div class="eyebrow">${pageConfig.eyebrow}</div>
                <h1>${pageConfig.title}</h1>
                <p>${pageConfig.description}</p>
            </div>
        `;

        const headerHTML = `
            <header class="unified-header">
                <div class="header-main">
                    ${titlesHTML}
                    <div class="header-actions" ${currentPage === 'dashboard' ? 'style="margin-left: auto;"' : ''}>
                        <div class="header-tools" style="display: flex; align-items: center; gap: 0.75rem; margin-right: 1.5rem;">
                            <button type="button" class="btn btn-icon btn-glass" onclick="onGlobalEmpresaChange()" title="Refrescar datos de la página">
                                <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M3 12a9 9 0 0 1 9-9 9.75 9.75 0 0 1 6.74 2.74L21 8"/><path d="M21 3v5h-5"/><path d="M21 12a9 9 0 0 1-9 9 9.75 9.75 0 0 1-6.74-2.74L3 16"/><path d="M3 21v-5h5"/></svg>
                            </button>
                        </div>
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

        mainContent.insertAdjacentHTML('afterbegin', headerHTML);
    }

    window.onGlobalEmpresaChange = async function () {
        const selector = document.getElementById('globalEmpresaSelector');
        const empresaId = selector?.value || '';

        localStorage.setItem('activeEmpresaId', empresaId);
        renderSidebar();

        window.dispatchEvent(new CustomEvent('empresaChanged', { detail: { empresaId } }));

        if (typeof loadDocuments === 'function') loadDocuments();
        if (typeof loadRfceDocuments === 'function') loadRfceDocuments();
        if (typeof loadSendLog === 'function') loadSendLog();
        if (typeof loadAcecfDocuments === 'function') loadAcecfDocuments();
        if (typeof loadSimulationData === 'function') loadSimulationData();
    };

    async function loadGlobalEmpresas() {
        const selector = document.getElementById('globalEmpresaSelector');
        if (!selector) return;

        try {
            const res = await fetch('/api/empresas');
            if (!res.ok) throw new Error('Failed to load empresas');

            const empresas = await res.json();
            let options = '<option value="">Seleccione una empresa...</option>';

            empresas.forEach((emp) => {
                const rnc = emp.rnc || 'N/A';
                const razon = emp.razonSocial || 'Sin nombre';
                options += `<option value="${emp.id}">${razon} (${rnc})</option>`;
            });

            selector.innerHTML = options;

            const savedId = localStorage.getItem('activeEmpresaId');
            if (savedId && Array.from(selector.options).some((o) => o.value === savedId)) {
                selector.value = savedId;
                renderSidebar();
                window.dispatchEvent(new CustomEvent('empresaChanged', { detail: { empresaId: savedId } }));
            }
        } catch (err) {
            console.error('Error loading empresas:', err);
            selector.innerHTML = '<option value="">Error al cargar empresas</option>';
        }
    }

    function init() {
        renderSidebar();
        renderPageHeader();
        loadGlobalEmpresas();
        setInterval(loadGlobalEmpresas, 300000);
    }

    function getSelectedEmpresaId() {
        const selector = document.getElementById('globalEmpresaSelector');
        return selector?.value || localStorage.getItem('activeEmpresaId') || '';
    }

    function withEmpresaScope(url) {
        const empresaId = getSelectedEmpresaId();
        if (!empresaId) return url;
        const separator = url.includes('?') ? '&' : '?';
        return `${url}${separator}empresaId=${encodeURIComponent(empresaId)}`;
    }

    window.portalNavigation = {
        refresh: renderSidebar,
        getCurrentPage,
        getPageConfig,
        getSelectedEmpresaId,
        withEmpresaScope
    };

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})();
