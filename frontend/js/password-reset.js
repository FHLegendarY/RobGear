"use strict";

const requestForm = document.getElementById("request-reset-form");
const resetForm = document.getElementById("reset-password-form");
const message = document.getElementById("recovery-message");
const token = new URLSearchParams(location.hash.slice(1)).get("token");

if (token !== null) {
    requestForm.hidden = true;
    resetForm.hidden = false;
    siteLanguage.message(document.getElementById("recovery-title"), "New password", "Новый пароль");
}

function showRecoveryMessage(en, ru, isError = false) {
    siteLanguage.message(message, en, ru);
    message.classList.toggle("account-error", isError);
}

requestForm.addEventListener("submit", async (event) => {
    event.preventDefault();
    const button = requestForm.querySelector("button");
    button.disabled = true;
    showRecoveryMessage("", "");

    try {
        await api.post("/api/auth/forgot-password", { email: requestForm.elements.email.value.trim() });
        requestForm.hidden = true;
        showRecoveryMessage("If an account exists for this address, you will receive a password reset link.", "Если аккаунт с таким адресом существует, на почту придёт ссылка для восстановления.");
    } catch (error) {
        if (error.message === "HTTP 429") {
            showRecoveryMessage("Too many requests. Try again shortly.", "Слишком много запросов. Попробуйте чуть позже.", true);
        } else {
            showRecoveryMessage("Could not request a reset link. Try again later.", "Не удалось запросить ссылку. Попробуйте позже.", true);
        }
    } finally {
        button.disabled = false;
    }
});

resetForm.addEventListener("submit", async (event) => {
    event.preventDefault();
    const { newPassword, confirmPassword } = resetForm.elements;
    if (newPassword.value !== confirmPassword.value) {
        showRecoveryMessage("Passwords do not match.", "Пароли не совпадают.", true);
        confirmPassword.focus();
        return;
    }
    if (new TextEncoder().encode(newPassword.value).byteLength > 72) {
        showRecoveryMessage("Your password must be no more than 72 bytes.", "Пароль должен занимать не более 72 байт.", true);
        newPassword.focus();
        return;
    }

    const button = resetForm.querySelector("button");
    button.disabled = true;
    showRecoveryMessage("", "");
    try {
        await api.post("/api/auth/reset-password", {
            token,
            newPassword: newPassword.value,
            confirmPassword: confirmPassword.value
        });
        resetForm.reset();
        resetForm.hidden = true;
        history.replaceState(null, "", location.pathname);
        document.getElementById("recovery-login").hidden = false;
        showRecoveryMessage("Password updated. You can now sign in with your new password.", "Пароль обновлён. Теперь можно войти с новым паролем.");
    } catch (error) {
        if (error.message.includes("reset link")) {
            showRecoveryMessage("This link is invalid or has already been used. Request a new one.", "Ссылка недействительна или уже использована. Запросите новую.", true);
        } else {
            showRecoveryMessage("Could not save your password. Try again later.", "Не удалось сохранить пароль. Попробуйте позже.", true);
        }
    } finally {
        button.disabled = false;
    }
});
