"use strict";

const registrationId = sessionStorage.getItem("robgear-registration-id");
const verificationForm = document.getElementById("verification-form");
const verificationMessage = document.getElementById("verification-message");

if (!registrationId) {
    verificationForm.hidden = true;
    siteLanguage.message(verificationMessage, "Start registration to receive a verification code.", "Начните регистрацию, чтобы получить код подтверждения.");
    document.getElementById("verification-register").hidden = false;
}

verificationForm.addEventListener("submit", async (event) => {
    event.preventDefault();
    const button = verificationForm.querySelector("button");
    button.disabled = true;
    try {
        await api.post("/api/auth/verify-registration", {
            registrationId,
            code: verificationForm.elements.code.value
        });
        sessionStorage.removeItem("robgear-registration-id");
        window.location.replace("/");
    } catch (error) {
        if (error.message === "HTTP 429") {
            siteLanguage.message(verificationMessage, "Too many requests. Try again shortly.", "Слишком много запросов. Попробуйте чуть позже.");
        } else {
            siteLanguage.message(verificationMessage, "Could not verify the code. Check it or restart registration.", "Код не удалось подтвердить. Проверьте код или начните регистрацию заново.");
        }
    } finally {
        button.disabled = false;
    }
});
