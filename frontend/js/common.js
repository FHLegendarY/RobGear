// common.js — nav state, helpers.

async function refreshNav() {
    const user = await getCurrentUser();
    const loginLink = document.getElementById('nav-login');
    const registerLink = document.getElementById('nav-register');
    const logoutLink = document.getElementById('nav-logout');
    const adminLink = document.getElementById('nav-admin');
    const userLabel = document.getElementById('nav-user');
    const profileLink = document.getElementById('nav-profile');

    if (profileLink) profileLink.hidden = !user;

    if (user) {
        if (loginLink) loginLink.style.display = 'none';
        if (registerLink) registerLink.style.display = 'none';
        if (logoutLink) logoutLink.style.display = 'inline';
        if (userLabel) {
            userLabel.textContent = user.displayName || user.email;
            userLabel.hidden = false;
        }
        if (adminLink) adminLink.style.display = user.role === 'Admin' ? 'inline' : 'none';
    } else {
        if (loginLink) loginLink.style.display = 'inline';
        if (registerLink) registerLink.style.display = 'inline';
        if (logoutLink) logoutLink.style.display = 'none';
        if (adminLink) adminLink.style.display = 'none';
        if (userLabel) {
            userLabel.textContent = '';
            userLabel.hidden = true;
        }
    }
}

document.addEventListener('DOMContentLoaded', () => {
    refreshNav();
});
window.addEventListener('pageshow', (event) => {
    if (event.persisted) refreshNav();
});
