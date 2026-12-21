// catalog.js — load and render the published software catalog.

function formatBytes(bytes) {
    if (bytes < 1024) return `${bytes} B`;
    if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
    if (bytes < 1024 * 1024 * 1024) return `${(bytes / 1024 / 1024).toFixed(1)} MB`;
    return `${(bytes / 1024 / 1024 / 1024).toFixed(2)} GB`;
}

function escapeHtml(str) {
    return String(str)
        .replaceAll('&', '&amp;')
        .replaceAll('<', '&lt;')
        .replaceAll('>', '&gt;')
        .replaceAll('"', '&quot;')
        .replaceAll("'", '&#39;');
}

async function loadCatalog() {
    const list = document.getElementById('list');
    const errorEl = document.getElementById('error');
    siteLanguage.message(errorEl, "", "");

    try {
        const user = await requireAuth();
        if (!user) return;

        const items = await api.get('/api/software');

        if (!items || items.length === 0) {
            const empty = document.createElement('p');
            list.replaceChildren(empty);
            siteLanguage.message(empty, "No software available yet.", "Пока нет доступных программ.");
            return;
        }

        list.innerHTML = '';
        for (const item of items) {
            const card = document.createElement('div');
            card.className = 'card';
            card.innerHTML = `
                <div>
                    <h3>${escapeHtml(item.name)}</h3>
                    <div class="meta">v${escapeHtml(item.version)} · ${formatBytes(item.sizeBytes)}</div>
                    <p>${escapeHtml(item.description)}</p>
                </div>
                <a class="download" href="/api/software/${encodeURIComponent(item.id)}/download" data-ru="Скачать">Download</a>
            `;
            list.appendChild(card);
        }
        siteLanguage.refresh();
    } catch (ex) {
        siteLanguage.error(errorEl, ex, "Failed to load the catalog.", "Не удалось загрузить каталог.");
        list.innerHTML = '';
    }
}

document.addEventListener('DOMContentLoaded', () => {
    loadCatalog();
});