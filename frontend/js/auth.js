// auth.js — login, register, logout, current user helpers.

async function login(email, password) {
    const response = await fetch('/api/auth/login', {
        method: 'POST',
        credentials: 'include',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email, password })
    });
    if (!response.ok) {
        let msg = 'Login failed';
        try {
            const data = await response.json();
            if (data && data.error) msg = data.error;
        } catch { /* ignore */ }
        throw new Error(msg);
    }
    return response.json();
}

async function register(email, password, displayName, acceptPrivacyPolicy) {
    const response = await fetch('/api/auth/register', {
        method: 'POST',
        credentials: 'include',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email, password, displayName, acceptPrivacyPolicy })
    });
    if (!response.ok) {
        let msg = 'Registration failed';
        try {
            const data = await response.json();
            if (data && data.error) msg = data.error;
            if (data && data.details) {
                const parts = [];
                for (const [k, v] of Object.entries(data.details)) {
                    parts.push(`${k}: ${v.join(', ')}`);
                }
                if (parts.length) msg += ' — ' + parts.join('; ');
            }
        } catch { /* ignore */ }
        throw new Error(msg);
    }
    return response.json();
}

async function logout() {
    await fetch('/api/auth/logout', { method: 'POST', credentials: 'include' });
    window.location.href = '/login.html';
}

/**
 * Returns the current user or null.
 * Uses api.get with `silent: true` so that on 401 it tries to refresh
 * the access token via the refresh cookie — but never triggers a hard
 * redirect to the login page. This keeps the navigation bar accurate
 * across sessions without kicking the user out.
 */
async function getCurrentUser() {
    try {
        return await api.get('/api/auth/me', { silent: true });
    } catch {
        return null;
    }
}

async function requireAuth() {
    const user = await getCurrentUser();
    if (!user) {
        window.location.href = '/login.html';
        return null;
    }
    return user;
}

async function requireAdmin() {
    const user = await requireAuth();
    if (!user) return null;
    if (user.role !== 'Admin') {
        window.location.href = '/catalog.html';
        return null;
    }
    return user;
}

document.addEventListener('DOMContentLoaded', () => {
    const btn = document.getElementById('nav-logout');
    if (btn) {
        btn.addEventListener('click', (e) => {
            e.preventDefault();
            logout();
        });
    }
});