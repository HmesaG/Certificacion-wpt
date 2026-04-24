(function () {
    const API_KEY_STORAGE = 'portalApiKey';
    const ADMIN_API_KEY_STORAGE = 'portalAdminApiKey';
    const HEADER_NAME = 'X-Portal-Api-Key';
    const ADMIN_HEADER_NAME = 'X-Portal-Admin-Key';
    const originalFetch = window.fetch.bind(window);
    const adminProtectedRoutes = [
        /^\/api\/facturacion\/all$/i,
        /^\/api\/facturacion\/send-log$/i,
        /^\/api\/aprobacioncomercial\/all$/i,
        /^\/api\/simulacion-data\/send-rfce-simulated\/[^/]+$/i,
        /^\/api\/simulacion-data\/regenerate$/i,
        /^\/api\/simulacion-data\/sign-and-generate-rfce$/i,
        /^\/api\/simulacion-data\/load-to-database$/i,
        /^\/api\/simulacion-data\/increase-excel-encf$/i,
        /^\/api\/simulacion-data\/clear-simulations$/i,
        /^\/api\/simulacion-data\/open-excel$/i,
        /^\/api\/simulacion-data\/generate-rfce-from-excel$/i
    ];

    function getStoredApiKey() {
        return localStorage.getItem(API_KEY_STORAGE) || '';
    }

    function getStoredAdminApiKey() {
        return localStorage.getItem(ADMIN_API_KEY_STORAGE) || '';
    }

    function setStoredApiKey(value) {
        if (!value) {
            localStorage.removeItem(API_KEY_STORAGE);
            return;
        }

        localStorage.setItem(API_KEY_STORAGE, value);
    }

    function setStoredAdminApiKey(value) {
        if (!value) {
            localStorage.removeItem(ADMIN_API_KEY_STORAGE);
            return;
        }

        localStorage.setItem(ADMIN_API_KEY_STORAGE, value);
    }

    function isApiRequest(input) {
        const url = typeof input === 'string' ? input : input instanceof Request ? input.url : '';
        if (!url) {
            return false;
        }

        try {
            const absoluteUrl = new URL(url, window.location.origin);
            return absoluteUrl.origin === window.location.origin && absoluteUrl.pathname.startsWith('/api/');
        } catch {
            return false;
        }
    }

    function isAdminProtectedRequest(input, init) {
        const method = (init && init.method) || (input instanceof Request ? input.method : 'GET');
        if (!method || method.toUpperCase() === 'GET') {
            return false;
        }

        const url = typeof input === 'string' ? input : input instanceof Request ? input.url : '';
        if (!url) {
            return false;
        }

        try {
            const absoluteUrl = new URL(url, window.location.origin);
            return adminProtectedRoutes.some(pattern => pattern.test(absoluteUrl.pathname));
        } catch {
            return false;
        }
    }

    function withSecurityHeaders(input, init, apiKey, adminApiKey, requiresAdminKey) {
        if (input instanceof Request) {
            const headers = new Headers(input.headers);
            if (apiKey) {
                headers.set(HEADER_NAME, apiKey);
            }
            if (requiresAdminKey && adminApiKey) {
                headers.set(ADMIN_HEADER_NAME, adminApiKey);
            }

            return [new Request(input, { headers }), init];
        }

        const nextInit = { ...(init || {}) };
        const headers = new Headers(nextInit.headers || {});
        if (apiKey) {
            headers.set(HEADER_NAME, apiKey);
        }
        if (requiresAdminKey && adminApiKey) {
            headers.set(ADMIN_HEADER_NAME, adminApiKey);
        }

        nextInit.headers = headers;
        return [input, nextInit];
    }

    async function promptForApiKey() {
        const current = getStoredApiKey();
        const entered = window.prompt(
            'Introduce la API key del portal para continuar con las operaciones protegidas:',
            current || ''
        );

        if (entered === null) {
            return null;
        }

        const trimmed = entered.trim();
        setStoredApiKey(trimmed);
        return trimmed;
    }

    async function promptForAdminApiKey() {
        const current = getStoredAdminApiKey() || getStoredApiKey();
        const entered = window.prompt(
            'Introduce la clave administrativa del portal para continuar con esta operacion sensible:',
            current || ''
        );

        if (entered === null) {
            return null;
        }

        const trimmed = entered.trim();
        setStoredAdminApiKey(trimmed);
        return trimmed;
    }

    window.PortalSecurity = {
        getApiKey: getStoredApiKey,
        setApiKey: setStoredApiKey,
        clearApiKey: function () { setStoredApiKey(''); },
        getAdminApiKey: getStoredAdminApiKey,
        setAdminApiKey: setStoredAdminApiKey,
        clearAdminApiKey: function () { setStoredAdminApiKey(''); }
    };

    window.fetch = async function (input, init) {
        if (!isApiRequest(input)) {
            return originalFetch(input, init);
        }

        const requiresAdminKey = isAdminProtectedRequest(input, init);
        const firstKey = getStoredApiKey();
        const firstAdminKey = requiresAdminKey ? (getStoredAdminApiKey() || firstKey) : '';
        let [requestInput, requestInit] = withSecurityHeaders(input, init, firstKey, firstAdminKey, requiresAdminKey);
        let response = await originalFetch(requestInput, requestInit);

        if (response.status === 403 && requiresAdminKey) {
            const freshAdminKey = await promptForAdminApiKey();
            if (!freshAdminKey) {
                return response;
            }

            [requestInput, requestInit] = withSecurityHeaders(input, init, firstKey, freshAdminKey, requiresAdminKey);
            response = await originalFetch(requestInput, requestInit);
            return response;
        }

        if (response.status !== 401) {
            return response;
        }

        const freshKey = await promptForApiKey();
        if (!freshKey) {
            return response;
        }

        const retryAdminKey = requiresAdminKey ? (getStoredAdminApiKey() || freshKey) : '';
        [requestInput, requestInit] = withSecurityHeaders(input, init, freshKey, retryAdminKey, requiresAdminKey);
        response = await originalFetch(requestInput, requestInit);
        return response;
    };
})();
