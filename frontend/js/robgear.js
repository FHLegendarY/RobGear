"use strict";

const siteNav = document.getElementById("site-nav");
const menuToggle = document.querySelector(".nav-toggle");
const menuLabel = menuToggle.querySelector(".nav-current");
const header = siteNav.closest("header");
const navItems = Array.from(siteNav.querySelectorAll("a"), (link) => ({
  link,
  section: document.getElementById(link.hash.slice(1))
}));
const brandTitle = document.querySelector("#hero-title span:first-child");
const slogan = brandTitle.nextElementSibling;
const headlineContext = document.createElement("canvas").getContext("2d");

function measureHeadline(element) {
  const style = getComputedStyle(element);
  headlineContext.font = `${style.fontWeight} ${style.fontSize} ${style.fontFamily}`;
  headlineContext.letterSpacing = style.letterSpacing;
  const bounds = headlineContext.measureText(element.textContent);
  return {
    left: bounds.actualBoundingBoxLeft,
    width: bounds.actualBoundingBoxLeft + bounds.actualBoundingBoxRight,
    fontSize: parseFloat(style.fontSize)
  };
}

function fitSlogan() {
  if (!headlineContext) return;
  slogan.style.removeProperty("--slogan-size");
  const brand = measureHeadline(brandTitle);
  let fitted = measureHeadline(slogan);
  for (let attempt = 0; attempt < 2 && Math.abs(brand.width - fitted.width) > .3; attempt++) {
    slogan.style.setProperty("--slogan-size", `${fitted.fontSize * brand.width / fitted.width}px`);
    fitted = measureHeadline(slogan);
  }
  slogan.style.setProperty("--slogan-offset", `${fitted.left - brand.left}px`);
}

new ResizeObserver(fitSlogan).observe(brandTitle);
document.fonts.ready.then(fitSlogan);

let activeLink = navItems[0].link;

function setCurrentSection(link) {
  if (link !== activeLink) {
    activeLink.removeAttribute("aria-current");
    link.setAttribute("aria-current", "location");
    activeLink = link;
  }
  const label = activeLink.textContent;
  const menuName = document.documentElement.lang === "ru" ? "Меню" : "Menu";
  menuLabel.textContent = label;
  menuToggle.setAttribute("aria-label", `${menuName} · ${label}`);
}

function refreshLandingLanguage() {
  siteNav.setAttribute("aria-label", siteLanguage.current === "ru" ? "Основная навигация" : "Main navigation");
  setCurrentSection(activeLink);
  fitSlogan();
}

window.addEventListener("robgear:languagechange", refreshLandingLanguage);
refreshLandingLanguage();

function closeMenu() {
  menuToggle.setAttribute("aria-expanded", "false");
}

menuToggle.addEventListener("click", () => {
  menuToggle.setAttribute("aria-expanded", String(menuToggle.getAttribute("aria-expanded") !== "true"));
});
document.addEventListener("click", (event) => {
  const insideNav = siteNav.contains(event.target);
  if ((insideNav && event.target.closest("a")) || (!insideNav && !menuToggle.contains(event.target))) closeMenu();
});
document.addEventListener("keydown", (event) => {
  if (event.key !== "Escape" || menuToggle.getAttribute("aria-expanded") !== "true") return;
  closeMenu();
  menuToggle.focus();
});

function updateCurrentSection() {
  const position = window.scrollY;
  const maxScroll = document.documentElement.scrollHeight - window.innerHeight;
  const headerHeight = header.offsetHeight;
  const candidates = navItems.map(({ link, section }) => {
    const margin = parseFloat(getComputedStyle(section).scrollMarginBlockStart) || 0;
    const offset = section.getBoundingClientRect().top + position - headerHeight - margin;
    return { link, offset: Math.min(maxScroll, Math.max(0, offset)) };
  }).filter(({ offset }) => offset <= position + 2);

  const latest = candidates.at(-1);
  if (!latest) return;
  const tied = candidates.filter(({ offset }) => Math.abs(offset - latest.offset) < 2);
  const hashMatch = tied.find(({ link }) => link.hash === window.location.hash);
  const natural = position >= maxScroll - 2 ? latest : tied[0];
  setCurrentSection((hashMatch || natural).link);
}

for (const event of ["scroll", "resize", "hashchange", "load"]) {
  window.addEventListener(event, updateCurrentSection, { passive: true });
}
for (const { link } of navItems) {
  link.addEventListener("click", () => setCurrentSection(link));
}
updateCurrentSection();

if ("IntersectionObserver" in window && !matchMedia("(prefers-reduced-motion: reduce)").matches) {
  const observer = new IntersectionObserver((entries) => {
    for (const entry of entries) {
      if (!entry.isIntersecting) continue;
      entry.target.classList.remove("feature-card-pending");
      observer.unobserve(entry.target);
    }
  }, { threshold: 0.12 });

  for (const card of document.querySelectorAll(".feature-card")) {
    if (card.getBoundingClientRect().top < window.innerHeight) continue;
    card.classList.add("feature-card-pending");
    observer.observe(card);
  }
}
