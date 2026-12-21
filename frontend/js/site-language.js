"use strict";

(() => {
    const storageKey = "robgear-language";
    const sourceLang = document.documentElement.lang === "ru" ? "ru" : "en";
    const originalText = new WeakMap();
    const originalAttributes = new WeakMap();
    const dynamicText = new Map();
    const attributes = ["aria-label", "title", "placeholder", "content", "alt"];
    let current = sourceLang;

    function savedLanguage() {
        try {
            const saved = localStorage.getItem(storageKey);
            return saved === "ru" || saved === "en" ? saved : "en";
        } catch {
            return current;
        }
    }

    function translatePage() {
        for (const element of document.querySelectorAll("[data-ru], [data-en]")) {
            if (!originalText.has(element)) originalText.set(element, element.textContent);
            const text = element.dataset[current] ?? originalText.get(element);
            if (element.textContent !== text) element.textContent = text;
        }
        for (const attribute of attributes) {
            for (const element of document.querySelectorAll("[data-" + attribute + "-en], [data-" + attribute + "-ru]")) {
                if (!originalAttributes.has(element)) originalAttributes.set(element, {});
                const original = originalAttributes.get(element);
                if (!(attribute in original)) original[attribute] = element.getAttribute(attribute);
                const value = element.getAttribute("data-" + attribute + "-" + current) ?? original[attribute];
                if (value !== null) element.setAttribute(attribute, value);
            }
        }
        for (const [element, messages] of dynamicText) {
            if (element.isConnected) element.textContent = messages[current];
            else dynamicText.delete(element);
        }
        for (const control of document.querySelectorAll("[data-language-switch]")) {
            control.value = current;
            control.setAttribute("aria-label", current === "ru" ? "Язык сайта" : "Site language");
        }
    }

    function setLanguage(language) {
        current = language === "ru" ? "ru" : "en";
        document.documentElement.lang = current;
        translatePage();
        window.dispatchEvent(new CustomEvent("robgear:languagechange", { detail: current }));
    }

    function message(element, en, ru) {
        if (!element) return;
        dynamicText.set(element, { en, ru });
        element.textContent = current === "ru" ? ru : en;
    }

    function error(element, exception, en, ru) {
        const detail = exception?.message;
        const limited = detail === "HTTP 429" || exception?.status === 429;
        message(element, limited ? "Too many requests. Try again shortly." : (detail || en),
            limited ? "Слишком много запросов. Попробуйте чуть позже." : ru);
    }

    window.siteLanguage = {
        get current() { return current; },
        message,
        error,
        refresh: translatePage
    };

    for (const control of document.querySelectorAll("[data-language-switch]")) {
        control.addEventListener("change", () => {
            try { localStorage.setItem(storageKey, control.value); } catch { /* use the current page language */ }
            setLanguage(control.value);
        });
    }
    window.addEventListener("storage", (event) => {
        if (event.key === storageKey || event.key === null) setLanguage(savedLanguage());
    });
    window.addEventListener("pageshow", (event) => {
        if (event.persisted) setLanguage(savedLanguage());
    });
    setLanguage(savedLanguage());
})();
