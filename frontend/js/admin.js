// admin.js — upload software via admin form.

document.addEventListener('DOMContentLoaded', async () => {
    const user = await requireAdmin();
    if (!user) return;

    const form = document.getElementById('upload-form');
    const errorEl = document.getElementById('error');
    const successEl = document.getElementById('success');

    form.addEventListener('submit', async (e) => {
        e.preventDefault();
        siteLanguage.message(errorEl, "", "");
        siteLanguage.message(successEl, "", "");

        const fd = new FormData(form);

        try {
            const result = await api.upload('/api/admin/software', fd);
            siteLanguage.message(successEl, `Uploaded '${result.name}' (${result.id}).`,
                `Загружено: «${result.name}» (${result.id}).`);
            form.reset();
        } catch (ex) {
            siteLanguage.error(errorEl, ex, "Upload failed.", "Не удалось загрузить файл.");
        }
    });
});