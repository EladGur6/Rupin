"use strict";

const serviceCities = [
    "קריית אונו",
    "גני תקווה",
    "סביון",
    "יהוד",
    "אור יהודה",
    "פתח תקווה",
    "גבעת שמואל",
    "רמת גן"
];

const cityAliases = [
    ["קרית אונו", "קריית אונו"],
    ["גני תקוה", "גני תקווה"],
    ["פתח תקוה", "פתח תקווה"]
];

const whatsappBase = "https://wa.me/972532845121";

const form = document.getElementById("areaForm");
const input = document.getElementById("cityInput");
const toggle = document.getElementById("cityToggle");
const options = document.getElementById("cityOptions");
const result = document.getElementById("areaResult");
const actions = document.getElementById("areaActions");
const whatsapp = document.getElementById("areaWhatsapp");
const inquiry = document.getElementById("areaInquiry");
const inquiryWhatsapp = document.getElementById("areaInquiryWhatsapp");
const map = document.getElementById("serviceMap");
const mapCaption = document.getElementById("mapCaption");

const initialMapUrl = map.src;
const initialMapTitle = map.title;
const initialMapCaption = mapCaption.textContent;

function normalizeCity(value) {
    return value.trim().replace(/[\s\-־–]+/g, " ");
}

const cityByName = new Map(
    serviceCities.map((city) => [normalizeCity(city), city])
);

for (const [alias, city] of cityAliases) {
    cityByName.set(normalizeCity(alias), city);
}

function closeOptions() {
    options.hidden = true;
    toggle.setAttribute("aria-expanded", "false");
}

function openOptions(query = "") {
    const search = normalizeCity(query);
    const matches = new Set();

    for (const [name, city] of cityByName) {
        if (name.includes(search)) {
            matches.add(city);
        }
    }

    options.replaceChildren();

    for (const city of matches) {
        const item = document.createElement("li");
        const button = document.createElement("button");

        button.type = "button";
        button.textContent = city;
        button.addEventListener("click", () => {
            input.value = city;
            input.focus();
            form.requestSubmit();
        });

        item.append(button);
        options.append(item);
    }

    if (matches.size === 0) {
        const item = document.createElement("li");
        item.className = "city-no-match";
        item.textContent = "אין התאמה ברשימה. לחצו על בדקו כדי לברר עם אלון.";
        options.append(item);
    }

    options.hidden = false;
    toggle.setAttribute("aria-expanded", "true");
}

function clearResult() {
    result.textContent = "";
    result.classList.remove("is-served");

    actions.hidden = true;
    whatsapp.removeAttribute("href");

    inquiry.hidden = true;
    inquiryWhatsapp.removeAttribute("href");
}

function resetMap() {
    if (map.src !== initialMapUrl) {
        map.src = initialMapUrl;
    }

    map.title = initialMapTitle;
    mapCaption.textContent = initialMapCaption;
}

function updateMap(city) {
    const query = encodeURIComponent(`${city}, ישראל`);
    const url = `https://maps.google.com/maps?q=${query}&z=14&output=embed`;

    if (map.src !== url) {
        map.src = url;
    }

    map.title = `מפת ${city}`;
    mapCaption.textContent = `מיקום במפה: ${city}`;
}

form.addEventListener("submit", (event) => {
    event.preventDefault();
    closeOptions();
    clearResult();

    const enteredCity = normalizeCity(input.value);

    if (!enteredCity) {
        resetMap();
        input.focus();
        return;
    }

    const city = cityByName.get(enteredCity);

    if (!city) {
        resetMap();

        result.textContent =
            `לא מצאנו את "${enteredCity}" ברשימת אזורי השירות. אפשר לברר ישירות עם אלון.`;

        const message =
            `היי אלון, אשמח לדעת אם אתה מגיע ליישוב ${enteredCity} לצורך תיקון.`;

        inquiryWhatsapp.href = `${whatsappBase}?text=${encodeURIComponent(message)}`;
        inquiry.hidden = false;
        return;
    }

    input.value = city;
    result.textContent =
        `אלון נותן שירות ביישוב ${city}. אפשר להתקשר או לשלוח בקשה לתיקון.`;
    result.classList.add("is-served");

    const message = [
        "היי אלון, אשמח להזמין תיקון.",
        `יישוב: ${city}`,
        "סוג המכשיר: ",
        "תיאור התקלה: ",
        "מתי אפשר לתאם הגעה?"
    ].join("\n");

    whatsapp.href = `${whatsappBase}?text=${encodeURIComponent(message)}`;
    actions.hidden = false;
    updateMap(city);
});

input.addEventListener("input", () => {
    clearResult();
    resetMap();

    if (input.value.trim()) {
        openOptions(input.value);
    } else {
        closeOptions();
    }
});

toggle.addEventListener("click", () => {
    if (options.hidden) {
        openOptions();
        options.querySelector("button")?.focus();
    } else {
        closeOptions();
        input.focus();
    }
});

input.addEventListener("keydown", (event) => {
    if (event.key !== "ArrowDown") {
        return;
    }

    event.preventDefault();

    if (options.hidden) {
        openOptions(input.value);
    }

    options.querySelector("button")?.focus();
});

options.addEventListener("keydown", (event) => {
    if (event.key !== "ArrowDown" && event.key !== "ArrowUp") {
        return;
    }

    const buttons = Array.from(options.querySelectorAll("button"));
    const index = buttons.indexOf(document.activeElement);

    if (index === -1) {
        return;
    }

    event.preventDefault();

    const step = event.key === "ArrowDown" ? 1 : -1;
    const nextIndex = (index + step + buttons.length) % buttons.length;
    buttons[nextIndex].focus();
});

form.addEventListener("keydown", (event) => {
    if (event.key === "Escape" && !options.hidden) {
        event.preventDefault();
        closeOptions();
        input.focus();
    }
});

form.addEventListener("focusout", (event) => {
    if (!form.contains(event.relatedTarget)) {
        closeOptions();
    }
});

document.addEventListener("click", (event) => {
    if (!form.contains(event.target)) {
        closeOptions();
    }
});

function initBrandCarousel() {
    const viewport = document.querySelector(".brand-carousel-window");
    if (!viewport) {
        return;
    }

    const track = viewport.querySelector(".brand-carousel-track");
    const brands = Array.from(track.children);
    const mobile = window.matchMedia("(max-width: 680px)");
    const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)");

    let position = 0;
    let timer;

    for (const brand of brands) {
        const copy = brand.cloneNode(true);
        copy.dataset.brandCopy = "";
        copy.setAttribute("aria-hidden", "true");
        track.append(copy);
    }

    function setPosition(index) {
        position = index;
        viewport.style.setProperty("--brand-position", position);
    }

    function advance() {
        if (document.hidden || viewport.matches(":hover")) {
            return;
        }

        if (position === brands.length) {
            // Reset to the matching original items without a visible jump.
            viewport.classList.remove("is-sliding");
            setPosition(0);
            track.getBoundingClientRect();
        }

        viewport.classList.add("is-sliding");
        setPosition(position + 1);
    }

    function updateCarousel() {
        window.clearInterval(timer);

        const visibleBrands = mobile.matches ? 3 : 5;
        const shouldMove = !reducedMotion.matches && brands.length > visibleBrands;

        viewport.classList.remove("is-sliding");
        viewport.classList.toggle("is-moving", shouldMove);
        setPosition(0);

        if (shouldMove) {
            timer = window.setInterval(advance, 4000);
        }
    }

    mobile.addEventListener("change", updateCarousel);
    reducedMotion.addEventListener("change", updateCarousel);
    updateCarousel();
}

initBrandCarousel();