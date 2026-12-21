"use strict";

const loginForm = document.getElementById("login-form");
const registerForm = document.getElementById("register-form");
const forms = document.querySelector(".account-forms");
const modeLinks = document.querySelectorAll("[data-account-mode]");
const loginPanel = loginForm.closest(".account-form-panel");
const registerPanel = registerForm.closest(".account-form-panel");

function showAccountMode() {
    const registering = new URLSearchParams(window.location.search).get("mode") === "register";
    const incoming = registering ? registerPanel : loginPanel;
    const outgoing = registering ? loginPanel : registerPanel;

    if (!incoming.classList.contains("is-active")) {
        const animate = forms.classList.contains("transitions-ready");
        outgoing.classList.remove("is-active", "is-entering");
        outgoing.classList.toggle("is-leaving", animate);
        outgoing.inert = true;
        incoming.classList.remove("is-leaving");
        incoming.classList.add("is-active");
        incoming.classList.toggle("is-entering", animate);
        incoming.inert = false;
    }
    siteLanguage.message(document.querySelector("title"),
        registering ? "Create an account — RobGear" : "Log in — RobGear",
        registering ? "Регистрация — RobGear" : "Вход — RobGear");

    const activeMode = registering ? "register" : "login";
    for (const link of modeLinks) {
        if (link.dataset.accountMode === activeMode) {
            link.setAttribute("aria-current", "true");
        } else {
            link.removeAttribute("aria-current");
        }
    }
}

for (const link of modeLinks) {
    link.addEventListener("click", (event) => {
        if (event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;

        event.preventDefault();
        if (link.hasAttribute("aria-current")) return;

        history.pushState(null, "", link.href);
        showAccountMode();
    });
}

window.addEventListener("popstate", showAccountMode);
showAccountMode();
requestAnimationFrame(() => {
    requestAnimationFrame(() => forms.classList.add("transitions-ready"));
});

loginForm.addEventListener("submit", async (event) => {
    event.preventDefault();
    const error = loginForm.querySelector(".account-error");
    const { email, password } = loginForm.elements;
    siteLanguage.message(error, "", "");
    try {
        await login(email.value, password.value);
        window.location.href = "/";
    } catch (exception) {
        siteLanguage.error(error, exception, "Login failed.", "Не удалось войти. Проверьте почту и пароль.");
    }
});

registerForm.addEventListener("submit", async (event) => {
    event.preventDefault();
    const error = registerForm.querySelector(".account-error");
    const { email, password, passwordConfirmation, displayName } = registerForm.elements;
    const name = displayName.value.trim();
    siteLanguage.message(error, "", "");

    if (!name) {
        siteLanguage.message(error, "Enter a display name.", "Введите отображаемое имя.");
        displayName.focus();
        return;
    }
    if (password.value !== passwordConfirmation.value) {
        siteLanguage.message(error, "Passwords do not match.", "Пароли не совпадают.");
        passwordConfirmation.focus();
        return;
    }

    try {
        const pending = await register(email.value, password.value, name, registerForm.elements.acceptPrivacyPolicy.checked);
        sessionStorage.setItem("robgear-registration-id", pending.registrationId);
        window.location.href = "/verify-registration.html";
    } catch (exception) {
        siteLanguage.error(error, exception, "Registration failed.", "Не удалось зарегистрироваться. Проверьте данные и попробуйте ещё раз.");
    }
});
