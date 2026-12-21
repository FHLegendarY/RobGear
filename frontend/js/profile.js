"use strict";

const nameForm = document.getElementById("display-name-form");
const nameInput = nameForm.elements.displayName;
const saveNameButton = nameForm.querySelector("button");
const nameMessage = document.getElementById("display-name-message");

function showProfileIdentity(user) {
    const email = document.getElementById("profile-email");
    siteLanguage.message(document.getElementById("profile-name"), user.displayName || "Profile", user.displayName || "Профиль");
    email.textContent = user.email;
}

const subscriptionPlans = new Map([
    ["30-days", ["1 month", "1 месяц"]],
    ["90-days", ["3 months", "3 месяца"]],
    ["180-days", ["6 months", "6 месяцев"]]
]);

function showSubscription(user) {
    const plan = subscriptionPlans.get(user.subscriptionPlan);
    const expiry = user.subscriptionExpiresAt ? new Date(user.subscriptionExpiresAt) : null;
    const hasSubscription = Boolean(plan && expiry && Number.isFinite(expiry.getTime()));
    const active = hasSubscription && expiry.getTime() > Date.now();
    const expiryTime = document.getElementById("profile-subscription-expiry");

    siteLanguage.message(document.getElementById("profile-subscription-plan"),
        hasSubscription ? plan[0] : "No active subscription",
        hasSubscription ? plan[1] : "Нет активной подписки");
    siteLanguage.message(document.getElementById("profile-subscription-term"),
        hasSubscription && !active ? "Expired on" : "Valid until",
        hasSubscription && !active ? "Истекла" : "Действует до");
    document.getElementById("profile-subscription-empty").hidden = hasSubscription;
    expiryTime.hidden = !hasSubscription;
    if (hasSubscription) {
        expiryTime.dateTime = expiry.toISOString();
        siteLanguage.message(expiryTime,
            new Intl.DateTimeFormat("en-US", { dateStyle: "long" }).format(expiry),
            new Intl.DateTimeFormat("ru-RU", { dateStyle: "long" }).format(expiry));
    }
}

function showProfile(user) {
    showProfileIdentity(user);
    showSubscription(user);
    nameInput.value = user.displayName || "";
    document.getElementById("profile-details").hidden = false;
    document.getElementById("profile-status").hidden = true;
}

async function loadProfile() {
    const user = await requireAuth();
    if (user) showProfile(user);
}

nameForm.addEventListener("submit", async (event) => {
    event.preventDefault();
    const displayName = nameInput.value.trim();
    siteLanguage.message(nameMessage, "", "");
    nameMessage.removeAttribute("data-error");
    if (!displayName) {
        siteLanguage.message(nameMessage, "Enter a display name.", "Введите отображаемое имя.");
        nameMessage.setAttribute("data-error", "");
        nameInput.focus();
        return;
    }

    nameInput.disabled = true;
    saveNameButton.disabled = true;
    try {
        const updatedUser = await api.put("/api/auth/me/display-name", { displayName });
        showProfile(updatedUser);
        siteLanguage.message(nameMessage, "Name saved.", "Имя сохранено.");
    } catch (error) {
        siteLanguage.error(nameMessage, error, "Could not save your name.", "Не удалось сохранить имя.");
        nameMessage.setAttribute("data-error", "");
    } finally {
        nameInput.disabled = false;
        saveNameButton.disabled = false;
    }
});

const emailForm = document.getElementById("change-email-form");
const emailButton = emailForm.querySelector("button");
const emailMessage = document.getElementById("change-email-message");

emailForm.addEventListener("submit", async (event) => {
    event.preventDefault();
    const { email, currentPassword } = emailForm.elements;
    siteLanguage.message(emailMessage, "", "");
    emailMessage.removeAttribute("data-error");
    emailButton.disabled = true;

    try {
        const updatedUser = await api.put("/api/auth/me/email", {
            email: email.value.trim(),
            currentPassword: currentPassword.value
        });
        showProfileIdentity(updatedUser);
        emailForm.reset();
        siteLanguage.message(emailMessage, "Email updated.", "Почта обновлена.");
    } catch (error) {
        siteLanguage.error(emailMessage, error, "Could not change your email.", "Не удалось изменить почту.");
        emailMessage.setAttribute("data-error", "");
    } finally {
        emailButton.disabled = false;
    }
});

const passwordForm = document.getElementById("change-password-form");
const passwordButton = passwordForm.querySelector("button");
const passwordMessage = document.getElementById("change-password-message");

passwordForm.addEventListener("submit", async (event) => {
    event.preventDefault();
    const { currentPassword, newPassword, confirmPassword } = passwordForm.elements;
    siteLanguage.message(passwordMessage, "", "");
    passwordMessage.removeAttribute("data-error");

    if (newPassword.value !== confirmPassword.value) {
        siteLanguage.message(passwordMessage, "The new passwords do not match.", "Новые пароли не совпадают.");
        passwordMessage.setAttribute("data-error", "");
        confirmPassword.focus();
        return;
    }

    passwordButton.disabled = true;
    try {
        await api.put("/api/auth/me/password", {
            currentPassword: currentPassword.value,
            newPassword: newPassword.value,
            confirmPassword: confirmPassword.value
        });
        passwordForm.reset();
        siteLanguage.message(passwordMessage, "Password changed.", "Пароль изменён.");
    } catch (error) {
        siteLanguage.error(passwordMessage, error, "Could not change your password.", "Не удалось изменить пароль.");
        passwordMessage.setAttribute("data-error", "");
    } finally {
        passwordButton.disabled = false;
    }
});

const deleteDialog = document.getElementById("delete-account-dialog");
const deleteForm = document.getElementById("delete-account-form");
const deleteError = document.getElementById("delete-account-message");
const deleteButton = deleteForm.querySelector('button[type="submit"]');
const cancelDelete = document.getElementById("cancel-delete-account");

document.getElementById("open-delete-account").addEventListener("click", () => {
    deleteForm.reset();
    siteLanguage.message(deleteError, "", "");
    deleteDialog.showModal();
});
cancelDelete.addEventListener("click", () => deleteDialog.close());
deleteDialog.addEventListener("cancel", (event) => {
    if (deleteButton.disabled) event.preventDefault();
});
deleteDialog.addEventListener("close", () => deleteForm.reset());

deleteForm.addEventListener("submit", async (event) => {
    event.preventDefault();
    siteLanguage.message(deleteError, "", "");
    deleteButton.disabled = true;
    cancelDelete.disabled = true;

    try {
        await api.post("/api/auth/me/delete", {
            currentPassword: deleteForm.elements.currentPassword.value
        });
        document.getElementById("profile-details").hidden = true;
        const title = document.getElementById("profile-title");
        siteLanguage.message(title, "Account deleted", "Аккаунт удалён");
        title.tabIndex = -1;
        document.getElementById("account-deleted").hidden = false;
        deleteDialog.close();
        title.focus();
    } catch (error) {
        siteLanguage.error(deleteError, error, "Could not delete your account.", "Не удалось удалить аккаунт.");
    } finally {
        deleteButton.disabled = false;
        cancelDelete.disabled = false;
    }
});

loadProfile();
