(function () {
    function getDashboardPanel() {
        const panel = new URLSearchParams(window.location.search).get('panel');
        return ['panel-ecf', 'panel-rfce', 'panel-sendlog', 'panel-test-apis'].includes(panel)
            ? panel
            : 'panel-ecf';
    }

    function getMenuItems(page, panel) {
        return [
            { id: 'navBtnEcf', label: 'Facturas e-CF', hint: 'Panel principal', icon: '&#128196;', href: '/index.html?panel=panel-ecf', page: 'dashboard', panel: 'panel-ecf' },
            { id: 'navBtnRfce', label: 'Resumen RFCE', hint: 'Consumo y B2C', icon: '&#128202;', href: '/index.html?panel=panel-rfce', page: 'dashboard', panel: 'panel-rfce' },
            { id: 'navBtnSendLog', label: 'Historial', hint: 'Log de operaciones', icon: '&#128342;', href: '/index.html?panel=panel-sendlog', page: 'dashboard', panel: 'panel-sendlog' },
            { divider: true },
            { id: 'navBtnTestApis', label: 'Test APIs WPT', hint: 'Prueba de endpoints', icon: '&#129514;', href: '/index.html?panel=panel-test-apis', page: 'dashboard', panel: 'panel-test-apis' },
            { label: 'Aprobaciones', hint: 'Flujo comercial', icon: '&#129309;', href: '/aprobaciones-comerciales.html', page: 'aprobaciones' },
            { label: 'Empresas', hint: 'Multi-tenant', icon: '&#127970;', href: '/empresas.html', page: 'empresas' },
            { label: 'Simulaci&oacute;n', hint: 'Metas DGII', icon: '&#128200;', href: '/simulacion-ecf.html', page: 'simulacion' },
            { label: 'Instructivo', hint: 'Gu&iacute;a operativa', icon: '&#128218;', href: '/instructivo-operativo.html', page: 'instructivo' }
        ].map(item => ({
            ...item,
            active: item.divider ? false : item.page === 'dashboard'
                ? page === 'dashboard' && item.panel === panel
                : item.page === page
        }));
    }

    function renderMenu() {
        const body = document.body;
        const page = body.dataset.portalPage || 'dashboard';
        const panel = getDashboardPanel();
        const sidebar = document.querySelector('.sidebar');
        if (!sidebar) return;

        const items = getMenuItems(page, panel);
        sidebar.innerHTML = `
            <div class="sidebar-header">
                <div class="sidebar-badge">Antigravity</div>
                <div class="sidebar-title">Portal DGII</div>
                <div class="sidebar-subtitle">Navegaci&oacute;n centralizada del sistema de certificaci&oacute;n.</div>
            </div>
            <nav class="nav-links">
                ${items.map(item => {
                    if (item.divider) return '<hr class="nav-divider">';
                    return `
                        <a
                            ${item.id ? `id="${item.id}"` : ''}
                            href="${item.href}"
                            class="nav-link ${item.active ? 'active' : ''}"
                            ${item.panel ? `data-panel="${item.panel}"` : ''}
                            ${item.page ? `data-page="${item.page}"` : ''}>
                            <div class="nav-link-icon">${item.icon}</div>
                            <div class="nav-link-content">
                                <strong>${item.label}</strong>
                                <span>${item.hint}</span>
                            </div>
                        </a>
                    `;
                }).join('')}
            </nav>
        `;

        if (page === 'dashboard') {
            sidebar.querySelectorAll('[data-panel]').forEach(link => {
                link.addEventListener('click', function (event) {
                    if (typeof window.switchMainPanel !== 'function') return;
                    event.preventDefault();
                    const nextPanel = this.dataset.panel;
                    window.switchMainPanel(nextPanel, { syncUrl: true });
                });
            });
        }
    }

    function setActivePanel(panel) {
        document.querySelectorAll('.sidebar [data-panel], .sidebar [data-page]').forEach(link => {
            const isPanel = link.dataset.panel && link.dataset.panel === panel;
            link.classList.toggle('active', isPanel);
        });
    }

    window.portalSidebar = {
        render: renderMenu,
        setActivePanel
    };

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', renderMenu);
    } else {
        renderMenu();
    }
})();
