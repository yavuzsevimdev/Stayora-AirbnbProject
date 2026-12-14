
"use strict";

/* =========================================================
   STAYORA - PROPERTY DETAIL
   ========================================================= */

const $ = (selector, root = document) => root.querySelector(selector);
const $$ = (selector, root = document) => [...root.querySelectorAll(selector)];

const page = $("#detailPage");

if (page) {
    const houseId = page.dataset.houseId;
    const guestCapacity = Number(page.dataset.capacity);
    const nightlyPrice = Number(page.dataset.nightlyPrice);

    const unavailableUrl = page.dataset.unavailableUrl;
    const priceUrl = page.dataset.priceUrl;
    const createUrl = page.dataset.createUrl;

    const FAV_KEY = "stayora:favorites";

    const state = {
        checkIn: $("#bIn")?.value || "",
        checkOut: $("#bOut")?.value || "",
        guests: Number($("#gOut")?.textContent || 1),

        calendarStart: "",
        unavailableDates: new Set(),

        price: null,
        priceRequestId: 0,

        gallery: [],
        galleryIndex: 0,

        favorites: loadFavorites()
    };

    /* =====================================================
       GENEL YARDIMCILAR
       ===================================================== */

    window.imgLoaded = function (element) {
        element.classList.add("is-loaded");
    };

    window.imgFailed = function (element) {
        if (element.parentElement) {
            element.parentElement.classList.add("is-broken");
        }
    };

    function escapeHtml(value) {
        return String(value ?? "").replace(/[&<>"']/g, char => ({
            "&": "&amp;",
            "<": "&lt;",
            ">": "&gt;",
            '"': "&quot;",
            "'": "&#39;"
        })[char]);
    }

    function parseDate(value) {
        const [year, month, day] = value.split("-").map(Number);
        return new Date(year, month - 1, day);
    }

    function toISO(date) {
        const year = date.getFullYear();
        const month = String(date.getMonth() + 1).padStart(2, "0");
        const day = String(date.getDate()).padStart(2, "0");

        return `${year}-${month}-${day}`;
    }

    function addDays(value, amount) {
        const date = parseDate(value);
        date.setDate(date.getDate() + amount);

        return toISO(date);
    }

    function addMonths(value, amount) {
        const date = parseDate(value);
        date.setDate(1);
        date.setMonth(date.getMonth() + amount);

        return toISO(date);
    }

    function firstDayOfMonth(value) {
        return value.substring(0, 7) + "-01";
    }

    function getToday() {
        return toISO(new Date());
    }

    function formatDate(value, options = {}) {
        return parseDate(value).toLocaleDateString(
            page.dataset.culture || "tr-TR",
            options
        );
    }

    function formatMonth(value) {
        return formatDate(value, {
            month: "long",
            year: "numeric"
        });
    }

    function formatCurrency(value) {
        return new Intl.NumberFormat(
            page.dataset.culture || "tr-TR",
            {
                style: "currency",
                currency: "EUR",
                maximumFractionDigits: 0
            }
        ).format(value);
    }

    function icon(name, className = "icon") {
        return `
            <svg class="${className}" aria-hidden="true">
                <use href="#${escapeHtml(name)}"></use>
            </svg>`;
    }

    /* =====================================================
       TOAST
       ===================================================== */

    let toastTimer;

    function showToast(message, isError = false) {
        const toast = $("#toast");

        if (!toast) return;

        toast.innerHTML = `
            ${icon(isError ? "i-alert" : "i-info", "icon icon-sm")}
            <span>${escapeHtml(message)}</span>
        `;

        toast.classList.add("is-show");

        clearTimeout(toastTimer);

        toastTimer = setTimeout(() => {
            toast.classList.remove("is-show");
        }, 3200);
    }

    /* =====================================================
       FAVORİLER
       ===================================================== */

    function loadFavorites() {
        try {
            const data = JSON.parse(localStorage.getItem(FAV_KEY) || "[]");

            return new Set(Array.isArray(data) ? data : []);
        } catch {
            return new Set();
        }
    }

    function saveFavorites() {
        try {
            localStorage.setItem(
                FAV_KEY,
                JSON.stringify([...state.favorites])
            );
        } catch {
            showToast("Favori bilgisi kaydedilemedi.", true);
        }
    }

    function updateFavoriteButton() {
        const button = $("#favBtn");

        if (!button) return;

        const isFavorite = state.favorites.has(houseId);

        button.classList.toggle("is-fav", isFavorite);
        button.setAttribute("aria-pressed", String(isFavorite));

        const addLabel = button.dataset.favAdd;
        const removeLabel = button.dataset.favRemove;
        const activeLabel = button.dataset.favActive;

        button.setAttribute(
            "aria-label",
            isFavorite ? removeLabel : addLabel
        );

        const label = $("span[data-fav-label]", button);

        if (label) {
            label.textContent = isFavorite
                ? activeLabel
                : addLabel;
        }
    }

    function toggleFavorite() {
        if (state.favorites.has(houseId)) {
            state.favorites.delete(houseId);
        } else {
            state.favorites.add(houseId);
        }

        saveFavorites();
        updateFavoriteButton();

        showToast(
            state.favorites.has(houseId)
                ? "Favorilerinize eklendi."
                : "Favorilerinizden çıkarıldı."
        );
    }

    window.addEventListener("storage", event => {
        if (event.key !== FAV_KEY) return;

        state.favorites = loadFavorites();
        updateFavoriteButton();
    });

    /* =====================================================
       AÇIKLAMA
       ===================================================== */

    function setupDescription() {
        const description = $("#desc");
        const button = $("#descToggle");

        if (!description || !button) return;

        const label = $("span", button);

        if (!label) return;

        const collapsedHeight = 120;
        const moreLabel = button.dataset.moreLabel;
        const lessLabel = button.dataset.lessLabel;

        // İçeriğin gerçek yüksekliğini ölç.
        requestAnimationFrame(() => {
            const isExpandable =
                description.scrollHeight > collapsedHeight + 20;

            // Açıklama kısa ise butonu tamamen gizle.
            if (!isExpandable) {
                description.style.maxHeight = "none";
                description.classList.add("is-open");

                button.hidden = true;
                button.style.display = "none";
                button.setAttribute("aria-expanded", "true");

                return;
            }

            // Açıklama uzunsa genişletme butonunu göster.
            button.hidden = false;
            button.style.display = "";

            description.classList.remove("is-open");
            description.style.maxHeight = `${collapsedHeight}px`;

            button.setAttribute("aria-expanded", "false");
            button.setAttribute("aria-label", moreLabel);

            label.textContent = moreLabel;

            button.addEventListener("click", () => {
                const isOpen = description.classList.toggle("is-open");

                description.style.maxHeight = isOpen
                    ? `${description.scrollHeight}px`
                    : `${collapsedHeight}px`;

                button.setAttribute("aria-expanded", String(isOpen));

                const currentLabel = isOpen ? lessLabel : moreLabel;

                label.textContent = currentLabel;
                button.setAttribute("aria-label", currentLabel);
            });
        });
    }

    /* =====================================================
       FOTOĞRAF GALERİSİ
       ===================================================== */

    function initializeGallery() {
        state.gallery = $$("#galleryData [data-src]").map(element => ({
            src: element.dataset.src,
            alt: element.dataset.alt || ""
        }));

        if (!state.gallery.length) return;

        $("#lbPrev")?.addEventListener("click", () => {
            showLightboxImage(state.galleryIndex - 1);
        });

        $("#lbNext")?.addEventListener("click", () => {
            showLightboxImage(state.galleryIndex + 1);
        });

        $("#lbThumbs")?.addEventListener("click", event => {
            const button = event.target.closest("[data-lbthumb]");

            if (!button) return;

            showLightboxImage(Number(button.dataset.lbthumb));
        });

        $("#gallery")?.addEventListener("scroll", () => {
            const gallery = $("#gallery");
            const counter = $("#gCounter");

            if (!gallery || !counter || !gallery.clientWidth) return;

            const index = Math.round(
                gallery.scrollLeft / gallery.clientWidth
            );

            counter.textContent = `${index + 1} / ${state.gallery.length}`;
        });
    }

    function openLightbox(index) {
        if (!state.gallery.length) return;

        const lightbox = $("#lightbox");

        const photoAriaFormat =
            lightbox.dataset.photoAriaFormat || "Photo {0}";

        $("#lbThumbs").innerHTML = state.gallery.map((image, i) => `
        <button type="button"
                data-lbthumb="${i}"
                aria-label="${escapeHtml(
            photoAriaFormat.replace("{0}", String(i + 1))
        )}">

            <img src="${escapeHtml(image.src)}"
                 alt=""
                 loading="lazy"
                 onerror="imgFailed(this)">
        </button>
    `).join("");

        showLightboxImage(index);
        openModal(lightbox);
    }

    function showLightboxImage(index) {
        if (!state.gallery.length) return;

        state.galleryIndex = Math.max(
            0,
            Math.min(index, state.gallery.length - 1)
        );

        const image = state.gallery[state.galleryIndex];

        const lightbox = $("#lightbox");

        const imageError =
            lightbox.dataset.imageError || "Image could not be loaded";

        $("#lbImgWrap").innerHTML = `
        <img src="${escapeHtml(image.src)}"
             alt="${escapeHtml(image.alt)}">

        <span class="img-fallback">
            ${icon("i-image")}
            <span>${escapeHtml(imageError)}</span>
        </span>
    `;

        $("#lbCaption").textContent =
            `${state.galleryIndex + 1} / ${state.gallery.length}`;

        $("#lbCount").textContent =
            `${state.galleryIndex + 1} / ${state.gallery.length}`;

        $("#lbPrev").disabled = state.galleryIndex === 0;

        $("#lbNext").disabled =
            state.galleryIndex === state.gallery.length - 1;

        $$("[data-lbthumb]").forEach(button => {
            button.classList.toggle(
                "is-active",
                Number(button.dataset.lbthumb) === state.galleryIndex
            );
        });

        $(`[data-lbthumb="${state.galleryIndex}"]`)
            ?.scrollIntoView({
                block: "nearest",
                inline: "center"
            });
    }

    /* =====================================================
       MODALLAR
       ===================================================== */

    let activeModal = null;
    let previousFocus = null;

    function openModal(element) {
        if (!element) return;

        previousFocus = document.activeElement;
        activeModal = element;

        element.classList.add("is-open");
        element.setAttribute("aria-hidden", "false");

        document.body.classList.add("modal-open");

        element.querySelector("[data-close]")?.focus();
    }

    function closeModal() {
        if (!activeModal) return;

        activeModal.classList.remove("is-open");
        activeModal.setAttribute("aria-hidden", "true");

        activeModal = null;

        document.body.classList.remove("modal-open");

        previousFocus?.focus({ preventScroll: true });
    }

    document.addEventListener("keydown", event => {
        if (!activeModal) return;

        if (event.key === "Escape") {
            event.preventDefault();
            closeModal();
            return;
        }

        if (activeModal.id === "lightbox") {
            if (event.key === "ArrowRight") {
                showLightboxImage(state.galleryIndex + 1);
            }

            if (event.key === "ArrowLeft") {
                showLightboxImage(state.galleryIndex - 1);
            }
        }
    });

    $$(".modal, .lightbox").forEach(element => {
        element.addEventListener("click", event => {
            if (
                event.target === element ||
                event.target.closest("[data-close]")
            ) {
                closeModal();
            }
        });
    });

    /* =====================================================
       TÜM OLANAKLAR
       ===================================================== */

    function openAmenities() {
        const modal = $("#amenModal");

        const amenities = $$("#amenityData [data-name]");

        const body = $("#amenModalBody");

        if (!amenities.length) {
            body.textContent = modal.dataset.emptyText || "";
            openModal(modal);
            return;
        }

        body.innerHTML = `
        <ul>
            ${amenities.map(element => `
                <li class="amen">

                    ${icon(element.dataset.icon || "i-check")}

                    <span>

                        ${escapeHtml(element.dataset.name)}

                        ${element.dataset.description
                ? `<small>${escapeHtml(element.dataset.description)}</small>`
                : ""
            }

                    </span>

                </li>
            `).join("")}
        </ul>
    `;

        openModal(modal);
    }

    /* =====================================================
       TÜM YORUMLAR
       ===================================================== */

    function openReviews() {
        const modal = $("#revModal");

        const reviews = $$("#reviewData article");

        const body = $("#revModalBody");

        if (!reviews.length) {
            body.textContent = modal.dataset.emptyText || "";
            openModal(modal);
            return;
        }

        const guestFallback =
            modal.dataset.guestFallback || "Guest";

        body.innerHTML = `
        <div class="rev-grid">

            ${reviews.map(element => {

            const author =
                element.dataset.author || guestFallback;

            const rating = Number(element.dataset.rating);

            const date = element.dataset.date;

            const comment =
                $("p", element)?.textContent || "";

            return `
                    <article class="review">

                        <header>

                            ${element.dataset.profile
                    ? `
                                    <img class="avatar"
                                         src="${escapeHtml(element.dataset.profile)}"
                                         alt="${escapeHtml(author)}">
                                  `
                    : `
                                    <span class="avatar">
                                        ${escapeHtml(author.charAt(0).toUpperCase())}
                                    </span>
                                  `
                }

                            <div>

                                <h4>
                                    ${escapeHtml(author)}
                                </h4>

                                <p>
                                    ${date ? formatDate(date, {
                    month: "long",
                    year: "numeric"
                }) : ""}
                                </p>

                            </div>

                        </header>

                        <div class="mini-stars">

                            ${Array.from({ length: 5 }, (_, i) => `
                                <svg class="icon ${i >= rating ? "off" : ""}">
                                    <use href="#i-star"></use>
                                </svg>
                            `).join("")}

                        </div>

                        <blockquote>
                            ${escapeHtml(comment)}
                        </blockquote>

                    </article>
                `;

        }).join("")}

        </div>
    `;

        openModal(modal);
    }

    /* =====================================================
       TAKVİM - BACKEND MUSAYETLİK BİLGİSİ
       ===================================================== */

    function visibleMonths() {
        return window.matchMedia("(max-width:760px)").matches ? 1 : 2;
    }

    async function loadUnavailableDates() {
        const monthCount = visibleMonths();

        const fromDate = firstDayOfMonth(state.calendarStart);
        const toDate = addMonths(fromDate, monthCount);

        const url = new URL(unavailableUrl, location.origin);

        url.searchParams.set("houseId", houseId);
        url.searchParams.set("fromDate", fromDate);
        url.searchParams.set("toDate", toDate);

        const response = await fetch(url, {
            method: "GET",
            credentials: "same-origin"
        });

        const result = await response.json();

        if (!response.ok) {
            throw new Error(result.message || "Müsaitlik bilgisi alınamadı.");
        }

        state.unavailableDates = new Set(
            result.map(value => {
                return typeof value === "string"
                    ? value.substring(0, 10)
                    : value.date.substring(0, 10);
            })
        );
    }
    function hasUnavailableNight(checkIn, checkOut) {
        if (!checkIn || !checkOut || checkOut <= checkIn) {
            return false;
        }

        for (const unavailableDate of state.unavailableDates) {
            if (
                unavailableDate >= checkIn &&
                unavailableDate < checkOut
            ) {
                return true;
            }
        }

        return false;
    }

    async function refreshCalendar() {
        const calendar = $("#calMonths");

        const loadingText = getCalendarText("loadingText");
        const errorText = getCalendarText("loadError");

        calendar.innerHTML = `
        <p class="d-sub">
            ${escapeHtml(loadingText)}
        </p>
    `;

        try {
            await loadUnavailableDates();
            renderCalendar();
        } catch (error) {
            console.error("GetUnavailableDates servis hatası:", error);

            const actualError = error.message ||
                "Müsaitlik bilgisi alınamadı.";

            calendar.innerHTML = `
        <p class="b-msg is-error">
            ${escapeHtml(actualError)}
        </p>
    `;

            showToast(actualError, true);
        }
    }

    function renderCalendar() {
        const container = $("#calMonths");

        if (!container) return;

        const count = visibleMonths();
        const today = getToday();

        const firstAvailableMonth = firstDayOfMonth(today);

        const maximumMonth = addMonths(
            firstAvailableMonth,
            11 - count + 1
        );

        if (state.calendarStart < firstAvailableMonth) {
            state.calendarStart = firstAvailableMonth;
        }

        if (state.calendarStart > maximumMonth) {
            state.calendarStart = maximumMonth;
        }

        const calendarCulture = page.dataset.culture || "tr-TR";

        const weekdays = Array.from({ length: 7 }, (_, index) => {
            const date = new Date(2024, 0, 1 + index);

            return new Intl.DateTimeFormat(calendarCulture, {
                weekday: "short"
            }).format(date);
        });

        let html = "";

        for (let monthIndex = 0; monthIndex < count; monthIndex++) {
            const monthStart = addMonths(
                state.calendarStart,
                monthIndex
            );

            const date = parseDate(monthStart);
            const leadingDays = (date.getDay() + 6) % 7;

            const dayCount = new Date(
                date.getFullYear(),
                date.getMonth() + 1,
                0
            ).getDate();

            let cells = "";

            for (let i = 0; i < leadingDays; i++) {
                cells += `<div class="cell" aria-hidden="true"></div>`;
            }

            for (let day = 1; day <= dayCount; day++) {
                const dateValue =
                    monthStart.substring(0, 8) +
                    String(day).padStart(2, "0");

                const isPast = dateValue < today;
                const isBooked =
                    state.unavailableDates.has(dateValue);

                const isCheckIn = dateValue === state.checkIn;
                const isCheckOut = dateValue === state.checkOut;

                const hasSelectedRange =
                    state.checkIn &&
                    state.checkOut &&
                    dateValue > state.checkIn &&
                    dateValue < state.checkOut;

                const waitingForCheckout =
                    Boolean(state.checkIn && !state.checkOut);

                const isSelectingCheckout =
                    waitingForCheckout && dateValue > state.checkIn;

                const hasBookedNightInRange =
                    isSelectingCheckout &&
                    hasUnavailableNight(state.checkIn, dateValue);

                // Geçmiş tarihler seçilemez.
                // Dolu günler giriş tarihi olarak seçilemez.
                // Çıkış tarihi, arada dolu gece bulunmuyorsa seçilebilir.
                // Ancak seçilen aralık dolu bir geceyi içeriyorsa seçilemez.
                const disabled =
                    isPast ||
                    (isBooked && !isSelectingCheckout && !isCheckOut) ||
                    hasBookedNightInRange;

                let dayClass = "day";

                if (isBooked) dayClass += " is-booked";
                if (isCheckIn) dayClass += " is-start";
                if (isCheckOut) dayClass += " is-end";
                if (dateValue === today) dayClass += " is-today";

                let cellClass = "cell";

                if (hasSelectedRange) cellClass += " band";
                if (isCheckIn && state.checkOut) cellClass += " band-start";
                if (isCheckOut) cellClass += " band-end";

                const dateLabel = formatDate(dateValue, {
                    day: "numeric",
                    month: "long",
                    year: "numeric"
                });

                cells += `
                    <div class="${cellClass}" data-cell="${dateValue}">
                        <button type="button"
                                class="${dayClass}"
                                data-day="${dateValue}"
                                ${disabled ? "disabled" : ""}
                                aria-label="${dateLabel}">
                            ${day}
                        </button>
                    </div>
                `;
            }

            html += `
                <div class="cal-month">

                    <h4>${escapeHtml(formatMonth(monthStart))}</h4>

                    <div class="cal-dow" aria-hidden="true">
                        ${weekdays.map(day => `<span>${day}</span>`).join("")}
                    </div>

                    <div class="cal-grid">
                        ${cells}
                    </div>

                </div>
            `;
        }

        container.innerHTML = html;

        $("#calPrev").disabled =
            state.calendarStart <= firstAvailableMonth;

        $("#calNext").disabled =
            state.calendarStart >= maximumMonth;

        updateCalendarMessage();
    }

    function updateCalendarMessage() {
        const message = $("#calMsg");

        if (!message) return;

        const selectedRangeFormat = getCalendarText(
            "selectedDatesFormat"
        );

        const checkOutFormat = getCalendarText(
            "selectCheckoutFormat"
        );

        const selectCheckIn = getCalendarText(
            "selectCheckin"
        );

        if (state.checkIn && state.checkOut && state.price) {

            const nightCount =
                state.price.nightCount ??
                state.price.NightCount;

            message.textContent = selectedRangeFormat
                .replace("{0}", String(nightCount))
                .replace("{1}", formatDate(state.checkIn))
                .replace("{2}", formatDate(state.checkOut));

            return;
        }

        if (state.checkIn && !state.checkOut) {

            message.textContent = checkOutFormat.replace(
                "{0}",
                formatDate(state.checkIn)
            );

            return;
        }

        message.textContent = selectCheckIn;
    }

    function selectCalendarDate(value) {

        // Yeni giriş tarihi seçiliyorsa
        // dolu bir günün giriş olarak seçilmesine izin verme.
        if (!state.checkIn || state.checkOut || value <= state.checkIn) {

            if (state.unavailableDates.has(value)) {
                return;
            }

            state.checkIn = value;
            state.checkOut = "";

        } else {

            // Çıkış tarihi seçiliyorsa aradaki bütün geceleri kontrol et.
            if (hasUnavailableNight(state.checkIn, value)) {
                return;
            }

            state.checkOut = value;
        }

        state.price = null;

        syncDateInputs();
    }

    function getCalendarText(key) {
        return $("#availability")?.dataset[key] || "";
    }
    /* =====================================================
       FİYAT - BACKEND HESAPLAMASI
       ===================================================== */

    async function calculatePrice() {
        if (!state.checkIn || !state.checkOut) {
            return null;
        }

        const requestId = ++state.priceRequestId;

        const url = new URL(priceUrl, location.origin);

        url.searchParams.set("houseId", houseId);
        url.searchParams.set("checkInDate", state.checkIn);
        url.searchParams.set("checkOutDate", state.checkOut);
        url.searchParams.set("guestCount", String(state.guests));

        const response = await fetch(url, {
            method: "GET",
            credentials: "same-origin"
        });

        const result = await response.json();

        if (requestId !== state.priceRequestId) {
            return null;
        }

        if (!response.ok) {
            throw new Error(result.message || "Fiyat hesaplanamadı.");
        }

        state.price = result;

        return result;
    }

    function renderPrice(result) {
        const bookingCard = $("#bookingCard");

        const nightCount = result.nightCount ?? result.NightCount;
        const pricePerNight = result.nightlyPrice ?? result.NightlyPrice;
        const totalPrice = result.totalPrice ?? result.TotalPrice;

        const nightFormat = bookingCard.dataset.nightCountFormat;
        const totalLabel = bookingCard.dataset.totalLabel;

        const nightText = nightFormat.replace(
            "{0}",
            String(nightCount)
        );

        $("#bSum").innerHTML = `
        <div class="b-row">

            <span>
                ${formatCurrency(pricePerNight)} × ${nightText}
            </span>

            <span>
                ${formatCurrency(totalPrice)}
            </span>

        </div>

        <div class="b-total">

            <span>${escapeHtml(totalLabel)}</span>

            <span>${formatCurrency(totalPrice)}</span>

        </div>
    `;

        $("#bMsg").textContent = "";
        $("#bMsg").className = "b-msg";

        updateCalendarMessage();
        renderMobileBar();
    }

    async function refreshPrice() {
        const bookingCard = $("#bookingCard");

        const summary = $("#bSum");
        const message = $("#bMsg");

        const priceHint = bookingCard.dataset.priceHint;
        const priceCalculating = bookingCard.dataset.priceCalculating;
        const priceUnavailable = bookingCard.dataset.priceUnavailable;

        state.price = null;

        if (!state.checkIn || !state.checkOut) {

            summary.innerHTML = `
            <p class="b-hint">
                ${escapeHtml(priceHint)}
            </p>
        `;

            message.textContent = "";
            message.className = "b-msg";

            updateCalendarMessage();
            renderMobileBar();

            return false;
        }

        summary.innerHTML = `
        <p class="b-hint">
            ${escapeHtml(priceCalculating)}
        </p>
    `;

        message.textContent = "";

        try {
            const result = await calculatePrice();

            if (!result) return false;

            renderPrice(result);

            return true;
        } catch (error) {

            summary.innerHTML = `
            <p class="b-hint">
                ${escapeHtml(priceUnavailable)}
            </p>
        `;

            message.textContent = error.message;
            message.className = "b-msg is-error";

            state.calMessage = error.message;

            updateCalendarMessage();
            renderMobileBar();

            return false;
        }
    }

    /* =====================================================
       TARİH INPUTLARI VE MİSAFİR SAYISI
       ===================================================== */

    function syncDateInputs() {
        $("#bIn").value = state.checkIn;
        $("#bOut").value = state.checkOut;

        $("#bIn").min = getToday();

        $("#bOut").min = state.checkIn
            ? addDays(state.checkIn, 1)
            : getToday();

        renderCalendar();
        refreshPrice();
    }

    function renderGuests() {
        $("#gOut").textContent = state.guests;

        $("#gMinus").disabled = state.guests <= 1;
        $("#gPlus").disabled = state.guests >= guestCapacity;

        renderMobileBar();
    }

    function bindBooking() {
        $("#bIn").addEventListener("change", event => {
            state.checkIn = event.target.value;
            state.checkOut = "";

            if (state.checkIn) {
                state.calendarStart = firstDayOfMonth(state.checkIn);
            }

            syncDateInputs();
        });

        $("#bOut").addEventListener("change", event => {
            state.checkOut = event.target.value;

            syncDateInputs();
        });

        $("#gMinus").addEventListener("click", () => {
            state.guests = Math.max(1, state.guests - 1);

            renderGuests();
            refreshPrice();
        });

        $("#gPlus").addEventListener("click", () => {
            state.guests = Math.min(
                guestCapacity,
                state.guests + 1
            );

            renderGuests();
            refreshPrice();
        });

        $("#calPrev").addEventListener("click", async () => {
            state.calendarStart = addMonths(state.calendarStart, -1);

            await refreshCalendar();
        });

        $("#calNext").addEventListener("click", async () => {
            state.calendarStart = addMonths(state.calendarStart, 1);

            await refreshCalendar();
        });

        $("#calClear").addEventListener("click", () => {
            state.checkIn = "";
            state.checkOut = "";

            syncDateInputs();
        });

        $("#calMonths").addEventListener("click", event => {
            const button = event.target.closest("[data-day]");

            if (!button || button.disabled) return;

            selectCalendarDate(button.dataset.day);
        });
    }

    /* =====================================================
       MOBİL ALT FİYAT BAR
       ===================================================== */

    function renderMobileBar() {
        const bar = $("#mBar");

        if (!bar) return;

        const total = state.price?.totalPrice ??
            state.price?.TotalPrice;

        if (total !== undefined && total !== null) {
            bar.innerHTML = `
                <div>
                    <strong>${formatCurrency(total)}</strong>
                    <span class="per">toplam</span>

                    <small>
                        ${formatDate(state.checkIn)} –
                        ${formatDate(state.checkOut)}
                    </small>
                </div>

                <button type="button"
                        class="btn btn-accent"
                        data-mbar="continue">
                    Devam et
                </button>
            `;
        } else {
            bar.innerHTML = `
                <div>
                    <strong>${formatCurrency(nightlyPrice)}</strong>
                    <span class="per">/ gece</span>
                    <small>Tarih seçin</small>
                </div>

                <button type="button"
                        class="btn btn-accent"
                        data-mbar="dates">
                    Tarih seç
                </button>
            `;
        }

        bar.hidden = false;
        document.body.classList.add("has-mbar");
    }

    /* =====================================================
       REZERVASYON MODALI
       ===================================================== */

    async function continueBooking() {
        const isValid = await refreshPrice();

        if (!isValid) {
            $("#booking").scrollIntoView({
                behavior: "smooth",
                block: "center"
            });

            return;
        }

        $("#formCheckIn").value = state.checkIn;
        $("#formCheckOut").value = state.checkOut;
        $("#formGuestCount").value = state.guests;

        openModal($("#reservationModal"));
    }

    function bindReservationForm() {
        const form = $("#visitorReservationForm");

        const modal = $("#reservationModal");

        form.addEventListener("submit", async event => {

            event.preventDefault();

            const submitButton = $("#reservationSubmit");

            const message = $("#reservationMessage");

            const submitText = modal.dataset.submitText;

            const sendingText = modal.dataset.sendingText;

            if (!form.reportValidity()) return;

            $("#formCheckIn").value = state.checkIn;

            $("#formCheckOut").value = state.checkOut;

            $("#formGuestCount").value = state.guests;

            const token = $(
                'input[name="__RequestVerificationToken"]',
                form
            )?.value;

            if (!token) {
                showToast(modal.dataset.tokenError, true);
                return;
            }

            submitButton.disabled = true;

            submitButton.textContent = sendingText;

            message.textContent = "";

            try {

                const response = await fetch(createUrl, {

                    method: "POST",

                    credentials: "same-origin",

                    headers: {
                        "RequestVerificationToken": token
                    },

                    body: new FormData(form)

                });

                const result = await response.json();

                if (!response.ok) {

                    throw new Error(
                        result.message ||
                        modal.dataset.createError
                    );

                }

                const reservationId =
                    result.data?.reservationId ||
                    result.data?.ReservationId;

                const successMessage = reservationId
                    ? modal.dataset.successWithIdFormat.replace(
                        "{0}",
                        reservationId
                    )
                    : modal.dataset.successText;

                closeModal();

                showToast(successMessage);

                form.reset();

                // Yeni talep sonrasında takvim bilgisini güncelle.
                await refreshCalendar();

            } catch (error) {

                message.textContent = error.message;

                message.className = "b-msg is-error";

            } finally {

                submitButton.disabled = false;

                submitButton.textContent = submitText;

            }

        });
    }

    /* =====================================================
       HARİTA
       ===================================================== */

    function initializeMap() {
        const mapElement = $("#map");

        if (!mapElement) return;

        const latitude = Number(mapElement.dataset.lat);
        const longitude = Number(mapElement.dataset.lng);

        const fallback = $("#mapFallback");

        if (!Number.isFinite(latitude) || !Number.isFinite(longitude)) {
            if (fallback) {
                fallback.textContent =
                    "Harita koordinatları henüz eklenmemiş.";
            }

            return;
        }

        if (!window.L) {
            if (fallback) {
                fallback.innerHTML = `
                    Harita yüklenemedi.
                    <a href="https://www.openstreetmap.org/?mlat=${latitude}&mlon=${longitude}"
                       target="_blank"
                       rel="noopener">
                        OpenStreetMap üzerinde görüntüle
                    </a>
                `;
            }

            return;
        }

        fallback?.remove();

        const map = L.map(mapElement, {
            scrollWheelZoom: false
        }).setView([latitude, longitude], 14);

        L.tileLayer(
            "https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png",
            {
                maxZoom: 18,
                attribution:
                    '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'
            }
        ).addTo(map);

        L.circle([latitude, longitude], {
            radius: 450,
            color: "#E76F51",
            weight: 1.5,
            fillColor: "#E76F51",
            fillOpacity: 0.14
        }).addTo(map);
    }

    /* =====================================================
       PAYLAŞ
       ===================================================== */

    async function sharePage() {
        const data = {
            title: document.title,
            url: window.location.href
        };

        if (navigator.share) {
            try {
                await navigator.share(data);
                return;
            } catch (error) {
                if (error.name === "AbortError") return;
            }
        }

        try {
            await navigator.clipboard.writeText(window.location.href);
            showToast("Bağlantı panoya kopyalandı.");
        } catch {
            showToast("Bağlantı kopyalanamadı.", true);
        }
    }

    /* =====================================================
       GENEL TIKLAMALAR
       ===================================================== */

    document.addEventListener("click", event => {
        const target = event.target;

        if (target.closest("#favBtn")) {
            toggleFavorite();
            return;
        }

        const lightboxButton = target.closest("[data-lb]");

        if (lightboxButton) {
            openLightbox(Number(lightboxButton.dataset.lb));
            return;
        }

        if (target.closest("#shareBtn")) {
            sharePage();
            return;
        }

        if (target.closest("#amenMore")) {
            openAmenities();
            return;
        }

        if (target.closest("#revMore")) {
            openReviews();
            return;
        }

        if (target.closest("#descToggle")) {
            return;
        }

        if (target.closest("#bCta")) {
            continueBooking();
            return;
        }

        const mobileButton = target.closest("[data-mbar]");

        if (mobileButton) {
            if (mobileButton.dataset.mbar === "dates") {
                $("#availability").scrollIntoView({
                    behavior: "smooth",
                    block: "start"
                });
            } else {
                $("#booking").scrollIntoView({
                    behavior: "smooth",
                    block: "center"
                });

                continueBooking();
            }
        }
    });

    /* =====================================================
       MOBİL MENÜ
       ===================================================== */

    const menuButton = $("#menuBtn");

    menuButton?.addEventListener("click", () => {
        const isOpen = document.body.classList.toggle("menu-open");

        menuButton.setAttribute("aria-expanded", String(isOpen));

        menuButton.innerHTML = icon(
            isOpen ? "i-close" : "i-menu"
        );
    });

    $$("#mobileMenu a").forEach(link => {
        link.addEventListener("click", () => {
            document.body.classList.remove("menu-open");

            menuButton?.setAttribute("aria-expanded", "false");
        });
    });

    /* =====================================================
       BAŞLAT
       ===================================================== */

    async function initialize() {
        state.calendarStart = firstDayOfMonth(
            state.checkIn || getToday()
        );

        updateFavoriteButton();
        setupDescription();
        initializeGallery();
        initializeMap();

        bindBooking();
        bindReservationForm();

        renderGuests();
        renderMobileBar();

        await refreshCalendar();

        if (state.checkIn && state.checkOut) {
            await refreshPrice();
        }
    }

    initialize();
}
