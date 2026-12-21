// api.js — fetch wrapper for cookie-based auth with auto-refresh on 401.

(function (global) {
    let refreshingPromise = null;

    async function tryRefresh() {
        if (!refreshingPromise) {
            refreshingPromise = fetch('/api/auth/refresh', {
                method: 'POST',
                credentials: 'include'
            }).then(r => r.ok).catch(() => false)
              .finally(() => { refreshingPromise = null; });
        }
        return refreshingPromise;
    }

    async function apiFetch(url, options = {}) {
        const { noRedirect = false, _retry = false, ...rest } = options;

        const opts = {
            credentials: 'include',
            ...rest,
            headers: { ...(rest.headers || {}) }
        };

        const isFormData = opts.body instanceof FormData;
        if (opts.body && !isFormData) {
            opts.headers['Content-Type'] = 'application/json';
            if (typeof opts.body !== 'string') {
                opts.body = JSON.stringify(opts.body);
            }
        }

        const response = await fetch(url, opts);

        if (response.status === 401 && !_retry) {
            const ok = await tryRefresh();
            if (ok) {
                return apiFetch(url, { ...rest, _retry: true, noRedirect });
            }
            if (!noRedirect && !url.endsWith('/auth/login') && !url.endsWith('/auth/refresh')) {
                window.location.href = '/login.html';
            }
            throw new Error('Unauthorized');
        }

        return response;
    }

    async function jsonOrThrow(response) {
        if (!response.ok) {
            let message = `HTTP ${response.status}`;
            try {
                const data = await response.json();
                if (data && data.error) message = data.error;
                if (data && data.details) {
                    const parts = [];
                    for (const [k, v] of Object.entries(data.details)) {
                        parts.push(`${k}: ${v.join(', ')}`);
                    }
                    if (parts.length) message += ' — ' + parts.join('; ');
                }
            } catch { /* ignore */ }
            throw new Error(message);
        }
        if (response.status === 204) return null;
        return response.json();
    }

    global.api = {
        async get(url, opts = {}) {
            return jsonOrThrow(await apiFetch(url, { method: 'GET', noRedirect: !!opts.silent }));
        },
        async post(url, body, opts = {}) {
            return jsonOrThrow(await apiFetch(url, { method: 'POST', body, noRedirect: !!opts.silent }));
        },
        async put(url, body) {
            return jsonOrThrow(await apiFetch(url, { method: 'PUT', body }));
        },
        async del(url) {
            return jsonOrThrow(await apiFetch(url, { method: 'DELETE' }));
        },
        async upload(url, formData) {
            return jsonOrThrow(await apiFetch(url, { method: 'POST', body: formData }));
        }
    };
})(window);