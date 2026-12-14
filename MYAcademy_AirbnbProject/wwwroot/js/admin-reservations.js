(() => {
    "use strict";

    /* Metinler ve kültür bilgisi view'daki satır içi script'ten gelir.
       Statik .js dosyalarında Razor (@...) çalışmaz. */
    const I18N = window.ADMIN_RESERVATION_I18N;
    if (!I18N) {
        console.error("ADMIN_RESERVATION_I18N bulunamadı: view'daki satır içi script bloğunu kontrol edin.");
        return;
    }
    const TEXT = I18N.text;
    const CULTURE = I18N.culture;

    const root = document.getElementById("reservationAdminPage");
    if (!root) return;

    const CFG = {
        updateUrl: root.dataset.updateUrl,
        cancelStatus: root.dataset.cancelStatus,
        refundStatus: root.dataset.refundStatus,
        paidStatus: root.dataset.paidStatus,
        pageSize: 8
    };

    /* ---------- Yardımcılar ---------- */
    const $ = (s, el = document) => el.querySelector(s);
    const $$ = (s, el = document) => [...el.querySelectorAll(s)];
    const esc = s => String(s ?? "").replace(/[&<>"']/g, c => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));
    const norm = s => String(s ?? "").toLocaleLowerCase("tr").normalize("NFD").replace(/[\u0300-\u036f]/g, "").replace(/ı/g, "i");

    const fmtInt = n => Number(n).toLocaleString(CULTURE, { maximumFractionDigits: 2 });

    const fmtEUR = n => new Intl.NumberFormat(CULTURE, {
        style: "currency",
        currency: "EUR",
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    }).format(Number(n));

    const parseISO = iso => {
        const [y, m, d] = iso.slice(0, 10).split("-").map(Number);
        return new Date(Date.UTC(y, m - 1, d));
    };

    const fmtDate = iso => parseISO(iso).toLocaleDateString(CULTURE, {
        day: "numeric",
        month: "short",
        year: "numeric",
        timeZone: "UTC"
    });
    const fmtTime = iso => iso.slice(11, 16);

    /* Veritabanındaki Türkçe durum değerleri korunur; yalnızca ekranda çevrilir. */
    function statusKey(s) {
        const v = String(s ?? "").toLocaleLowerCase("tr");
        if (v.includes("iptal")) return "cancel";
        if (v.includes("tamam")) return "done";
        if (v.includes("bekle")) return "wait";
        if (v.includes("onay")) return "ok";
        return "wait";
    }

    function payKey(s) {
        const v = String(s ?? "").toLocaleLowerCase("tr");
        if (v.includes("iade")) return "refund";
        if (v.includes("bekle") || v.includes("ödenmedi")) return "wait";
        if (v.includes("öde")) return "paid";
        return "wait";
    }

    function translateStatus(status) {
        switch (status) {
            case "Beklemede": return TEXT.reservationPending;
            case "Onaylandı": return TEXT.reservationApproved;
            case "Tamamlandı": return TEXT.reservationCompleted;
            case "İptal": return TEXT.reservationCancelled;
            default: return status ?? "-";
        }
    }

    function translatePayment(status) {
        switch (status) {
            case "Beklemede": return TEXT.paymentPending;
            case "Ödendi": return TEXT.paymentPaid;
            case "Başarısız": return TEXT.paymentFailed;
            case "İade Edildi": return TEXT.paymentRefunded;
            default: return status ?? "-";
        }
    }

    const PAY_ICON = {
        paid: '<path d="M5 12.5l4.5 4.5L19 7.5"/>',
        refund: '<path d="M9 14L4.5 9.5 9 5M4.5 9.5h10a5 5 0 010 10H11"/>',
        wait: '<circle cx="12" cy="12" r="8"/><path d="M12 8v4l2.5 1.5"/>'
    };

    const statusBadge = v =>
        `<span class="badge b-${statusKey(v)}">${esc(translateStatus(v))}</span>`;

    const paymentBadge = v => {
        const k = payKey(v);
        return `<span class="pay p-${k}"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round">${PAY_ICON[k]}</svg>${esc(translatePayment(v))}</span>`;
    };

    let toastTimer;
    function toast(msg) {
        $("#toastText").textContent = msg;
        $("#toast").classList.add("is-visible");
        clearTimeout(toastTimer);
        toastTimer = setTimeout(() => $("#toast").classList.remove("is-visible"), 3200);
    }

    /* ---------- Durum ---------- */
    const rows = $$("#tbody tr[data-id]");
    rows.forEach(tr => { tr._hay = norm(`${tr.dataset.id} ${tr.dataset.guest} ${tr.dataset.email} ${tr.dataset.house}`); });
    const byId = id => rows.find(tr => tr.dataset.id === String(id));

    const state = {
        page: 1,
        menuFor: null,
        activeId: null,
        filters: { q: "", status: "", payment: "", district: "", from: "", to: "" }
    };

    /* ---------- İstatistikler ---------- */
    function renderStats() {
        const d = rows.map(tr => tr.dataset);
        const count = k => d.filter(x => statusKey(x.status) === k).length;
        const paid = d.filter(x => payKey(x.payment) === "paid");
        const total = d.length;
        const confirmed = count("ok"), pending = count("wait"), cancelled = count("cancel"), completed = count("done");
        const revenue = paid.reduce((s, x) => s + Number(x.total), 0);
        const awaiting = d.filter(x => payKey(x.payment) === "wait" && statusKey(x.status) !== "cancel").length;
        const refunded = d.filter(x => payKey(x.payment) === "refund").length;
        const pct = (a, b) => b ? Math.round(a / b * 100) : 0;

        const set = (k, html) => { const el = $(`[data-stat="${k}"]`); if (el) el.innerHTML = html; };
        const note = (k, html) => { const el = $(`[data-stat-note="${k}"]`); if (el) el.innerHTML = html; };

        set("total", fmtInt(total));
        note("total", `<b>${completed}</b> ${TEXT.completedStay}`);

        set("confirmed", fmtInt(confirmed));
        note("confirmed", `${TEXT.allRecords} <b>%${pct(confirmed, total)}</b>`);

        set("pending", fmtInt(pending));
        note("pending", `<b>${awaiting}</b> ${TEXT.pendingPayment}`);

        set("cancelled", fmtInt(cancelled));
        note("cancelled", `<b>${refunded}</b> ${TEXT.refunded}`);

        set("revenue", `${fmtInt(revenue)}<small>€</small>`);
        note("revenue", `<b>${paid.length}</b> ${TEXT.paidReservations}`);

        // Layout'ta varsa (opsiyonel)
        const sb = $("#sbCancelCount"); if (sb) sb.textContent = cancelled;
        const dot = $("#notifDot"); if (dot) { dot.textContent = pending; dot.hidden = pending === 0; }
    }

    /* ---------- Filtre + sayfalama ---------- */
    function readFilters() {
        state.filters = {
            q: $("#fSearch").value,
            status: $("#fStatus").value,
            payment: $("#fPayment").value,
            district: $("#fDistrict").value,
            from: $("#fFrom").value,
            to: $("#fTo").value
        };
    }

    function matches(tr, f) {
        const d = tr.dataset;
        const q = norm(f.q.trim());
        let from = f.from, to = f.to;
        if (from && to && from > to) [from, to] = [to, from];

        if (q && !tr._hay.includes(q)) return false;
        if (f.status && d.status !== f.status) return false;
        if (f.payment && d.payment !== f.payment) return false;
        if (f.district && d.district !== f.district) return false;
        if (from && d.checkout <= from) return false;   // konaklama seçilen aralıkla kesişiyorsa listelenir
        if (to && d.checkin > to) return false;
        return true;
    }

    function renderTable({ highlight } = {}) {
        const f = state.filters;
        const visible = rows.filter(tr => matches(tr, f));
        const total = visible.length;
        const pages = Math.max(1, Math.ceil(total / CFG.pageSize));
        state.page = Math.min(Math.max(1, state.page), pages);
        const start = (state.page - 1) * CFG.pageSize;
        const pageSet = new Set(visible.slice(start, start + CFG.pageSize));

        rows.forEach(tr => { tr.hidden = !pageSet.has(tr); });
        $("#table").hidden = total === 0;
        $("#emptyState").hidden = total !== 0;
        $("#pager").hidden = total === 0;
        $("#resultCount").textContent = total;

        $("#pagerInfo").innerHTML = total
            ? `<b>${start + 1}–${start + pageSet.size}</b> ${TEXT.recordsShown} · ${TEXT.total} <b>${total}</b> ${TEXT.allBookings}`
            : "";

        const chev = d => `<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><path d="${d}"/></svg>`;

        let nav = `<button type="button" class="pg" data-page="${state.page - 1}" ${state.page === 1 ? "disabled" : ""} aria-label="${esc(TEXT.previous)}">${chev("M15 6l-6 6 6 6")}<span class="t">${esc(TEXT.previous)}</span></button>`;

        for (let i = 1; i <= pages; i++)
            nav += `<button type="button" class="pg" data-page="${i}" ${i === state.page ? 'aria-current="page"' : ""} aria-label="${esc(TEXT.page)} ${i}">${i}</button>`;

        nav += `<button type="button" class="pg" data-page="${state.page + 1}" ${state.page === pages ? "disabled" : ""} aria-label="${esc(TEXT.next)}"><span class="t">${esc(TEXT.next)}</span>${chev("M9 6l6 6-6 6")}</button>`;

        $("#pagerNav").innerHTML = nav;

        $$("#filters .select, #filters input[type=date]").forEach(el => el.classList.toggle("is-set", !!el.value));

        if (highlight) {
            const tr = byId(highlight);
            if (tr) { tr.classList.add("is-updated"); setTimeout(() => tr.classList.remove("is-updated"), 1600); }
        }
    }

    function onFilterChange() { readFilters(); state.page = 1; closeMenu(); renderTable(); }

    function clearFilters() {
        $("#filters").reset();
        const top = $("#topSearch"); if (top) top.value = "";
        onFilterChange();
    }

    function initTable() {
        let t;
        $("#fSearch").addEventListener("input", () => {
            const top = $("#topSearch"); if (top) top.value = $("#fSearch").value;
            clearTimeout(t); t = setTimeout(onFilterChange, 120);
        });

        ["#fStatus", "#fPayment", "#fDistrict", "#fFrom", "#fTo"].forEach(s => $(s).addEventListener("change", onFilterChange));
        $("#filters").addEventListener("submit", e => e.preventDefault());
        $("#clearFilters").addEventListener("click", clearFilters);
        root.addEventListener("click", e => { if (e.target.closest("[data-clear-filters]")) clearFilters(); });

        // Layout'taki üst bar araması varsa senkronla
        const top = $("#topSearch");
        if (top) top.addEventListener("input", () => { $("#fSearch").value = top.value; onFilterChange(); });

        $("#pagerNav").addEventListener("click", e => {
            const b = e.target.closest("[data-page]");
            if (!b || b.disabled) return;
            state.page = Number(b.dataset.page);
            closeMenu();
            renderTable();
            $("#tableTitle").scrollIntoView({ behavior: "smooth", block: "start" });
        });

        $("#tbody").addEventListener("click", e => {
            const b = e.target.closest("[data-menu]");
            if (b) openMenu(b);
        });
    }

    /* ---------- Satır işlem menüsü ---------- */
    let menuBtn = null;

    function openMenu(btn) {
        const id = btn.dataset.menu;
        if (state.menuFor === id) { closeMenu(); return; }
        closeMenu();

        const d = byId(id).dataset;
        const menu = $("#rowMenu");
        const ended = ["cancel", "done"].includes(statusKey(d.status));
        const cancelBtn = $('[data-action="cancel"]', menu);
        cancelBtn.disabled = ended;
        cancelBtn.title = ended ? TEXT.cancelUnavailable.replace("{0}", translateStatus(d.status)) : "";

        menu.classList.add("is-open");
        const rect = btn.getBoundingClientRect();
        const mw = menu.offsetWidth, mh = menu.offsetHeight;
        let left = rect.right - mw;
        let top = rect.bottom + 6;
        if (top + mh > window.innerHeight - 8) top = rect.top - mh - 6;
        left = Math.max(8, Math.min(left, window.innerWidth - mw - 8));
        menu.style.left = `${left}px`;
        menu.style.top = `${top}px`;

        state.menuFor = id; menuBtn = btn;
        btn.setAttribute("aria-expanded", "true");
        $("button:not(:disabled)", menu).focus();
    }

    function closeMenu({ restoreFocus = false } = {}) {
        $("#rowMenu").classList.remove("is-open");
        if (menuBtn) { menuBtn.setAttribute("aria-expanded", "false"); if (restoreFocus) menuBtn.focus(); }
        state.menuFor = null; menuBtn = null;
    }

    function initMenu() {
        const menu = $("#rowMenu");

        menu.addEventListener("click", e => {
            const b = e.target.closest("[data-action]");
            if (!b || b.disabled) return;
            const id = state.menuFor;
            closeMenu();
            ({ detail: openDetail, status: openStatus, cancel: openCancel })[b.dataset.action](id);
        });

        menu.addEventListener("keydown", e => {
            const items = $$("button:not(:disabled)", menu);
            const i = items.indexOf(document.activeElement);
            if (e.key === "ArrowDown") { e.preventDefault(); items[(i + 1) % items.length].focus(); }
            if (e.key === "ArrowUp") { e.preventDefault(); items[(i - 1 + items.length) % items.length].focus(); }
            if (e.key === "Tab") closeMenu();
        });

        document.addEventListener("click", e => {
            if (state.menuFor && !e.target.closest("#rowMenu") && !e.target.closest("[data-menu]")) closeMenu();
        });
        window.addEventListener("resize", () => closeMenu());
        document.addEventListener("scroll", () => closeMenu(), true);
    }

    /* ---------- Modallar ---------- */
    let returnFocus = null;

    function openModal(id) {
        returnFocus = document.activeElement;
        const m = document.getElementById(id);
        m.classList.add("is-open");
        m.setAttribute("aria-hidden", "false");
        document.body.classList.add("no-scroll");
        (m.querySelector("select, .dialog-foot .btn:last-child") || m.querySelector("[data-close]")).focus();
    }

    function closeModal(m = document.querySelector(".modal.is-open")) {
        if (!m) return;
        m.classList.remove("is-open");
        m.setAttribute("aria-hidden", "true");
        if (!document.querySelector(".modal.is-open")) document.body.classList.remove("no-scroll");
        const back = returnFocus && document.contains(returnFocus) ? returnFocus : $(`[data-menu="${state.activeId}"]`);
        if (back) back.focus();
    }

    const summaryHTML = d => `<span class="rid">${esc(d.id)}</span><span>${esc(d.guest)} · ${esc(d.house)}</span>`;

    function openDetail(id) {
        const tr = byId(id), d = tr.dataset; state.activeId = id;
        const nights = Number(d.nights), nightly = Number(d.nightly), total = Number(d.total);
        const sub = nightly * nights, other = total - sub;

        $("#detailTitle").textContent = `${TEXT.reservation} ${d.id}`;
        $("#detailSub").textContent = `${fmtDate(d.created)} ${fmtTime(d.created)} ${TEXT.createdAt}`;
        $("#detailBody").innerHTML = `
            <div class="detail-badges">${statusBadge(d.status)}${paymentBadge(d.payment)}</div>
            <dl class="dl">
                <div><dt>${esc(TEXT.customer)}</dt><dd>${esc(d.guest)}</dd></div>
                <div><dt>${esc(TEXT.email)}</dt><dd>${esc(d.email)}</dd></div>
                <div><dt>${esc(TEXT.accommodation)}</dt><dd>${esc(d.house)}</dd></div>
                <div><dt>${esc(TEXT.district)}</dt><dd>${esc(d.district)}, Wien</dd></div>
                <div><dt>${esc(TEXT.checkin)}</dt><dd>${fmtDate(d.checkin)}</dd></div>
                <div><dt>${esc(TEXT.checkout)}</dt><dd>${fmtDate(d.checkout)}</dd></div>
                <div><dt>${esc(TEXT.night)}</dt><dd>${nights}</dd></div>
                <div><dt>${esc(TEXT.guestCount)}</dt><dd>${esc(d.guests)}</dd></div>
            </dl>
            <div class="price-box">
                <div><span>${fmtEUR(nightly)} × ${nights} ${esc(TEXT.night)}</span><span>${fmtEUR(sub)}</span></div>
                ${other > 0.005 ? `<div><span>${esc(TEXT.otherCharges)}</span><span>${fmtEUR(other)}</span></div>` : ""}
                <div class="total"><span>${esc(TEXT.total)}</span><span>${fmtEUR(total)}</span></div>
            </div>`;

        const link = $("#detailPageLink");
        link.href = d.detailUrl || "#";
        link.hidden = !d.detailUrl;
        openModal("detailModal");
    }

    function openStatus(id) {
        const d = byId(id).dataset; state.activeId = id;
        $("#statusSummary").innerHTML = summaryHTML(d);
        $("#statusSelect").value = d.status;
        $("#paymentSelect").value = d.payment;
        openModal("statusModal");
    }

    function openCancel(id) {
        const d = byId(id).dataset; state.activeId = id;
        $("#cancelSummary").innerHTML = summaryHTML(d);
        $("#cancelText").textContent = payKey(d.payment) === "paid"
            ? TEXT.cancelPaidWarning
                .replace("{0}", translatePayment(CFG.refundStatus))
                .replace("{1}", fmtEUR(d.total))
            : TEXT.cancelUnpaidWarning;
        openModal("cancelModal");
    }

    /* ---------- Backend: durum güncelleme ---------- */
    async function postUpdate(id, status, payment) {
        const token = $('input[name="__RequestVerificationToken"]', root)?.value ?? "";
        const body = new URLSearchParams({
            reservationId: id,
            reservationStatus: status,
            paymentStatus: payment,
            __RequestVerificationToken: token
        });

        const res = await fetch(CFG.updateUrl, {
            method: "POST",
            credentials: "same-origin",
            headers: {
                "Content-Type": "application/x-www-form-urlencoded; charset=UTF-8",
                "RequestVerificationToken": token,
                "X-Requested-With": "XMLHttpRequest"
            },
            body
        });

        if (!res.ok) {
            // Sunucu, kuralı ihlal eden durumlarda { success:false, message } döndürür
            let message = "";
            try { message = (await res.json()).message || ""; } catch (e) { /* JSON değil */ }
            throw new Error(message || `HTTP ${res.status}`);
        }
    }

    function applyToRow(id, status, payment) {
        const tr = byId(id);
        tr.dataset.status = status;
        tr.dataset.payment = payment;
        $(".c-status", tr).innerHTML = statusBadge(status);
        $(".c-pay", tr).innerHTML = paymentBadge(payment);
        renderStats();
        renderTable({ highlight: id });
    }

    async function saveChange(id, status, payment, okMessage, btn) {
        if (btn) btn.disabled = true;
        try {
            await postUpdate(id, status, payment);
            closeModal();
            applyToRow(id, status, payment);
            toast(okMessage);
        } catch (err) {
            console.error(err);
            // Sunucunun iş kuralı mesajı varsa onu göster, yoksa genel hata metnini
            const isServerMessage = err.message && !/^HTTP \d+$/.test(err.message);
            toast(isServerMessage ? err.message : TEXT.updateFailed);
        } finally {
            if (btn) btn.disabled = false;
        }
    }

    function initModals() {
        $$(".modal").forEach(m => {
            m.addEventListener("click", e => { if (e.target === m || e.target.closest("[data-close]")) closeModal(m); });
            m.addEventListener("keydown", e => {
                if (e.key !== "Tab") return;
                const f = $$("button:not(:disabled), a[href], select, textarea, input", m).filter(x => x.offsetParent !== null);
                if (!f.length) return;
                if (e.shiftKey && document.activeElement === f[0]) { e.preventDefault(); f[f.length - 1].focus(); }
                else if (!e.shiftKey && document.activeElement === f[f.length - 1]) { e.preventDefault(); f[0].focus(); }
            });
        });

        document.addEventListener("keydown", e => {
            if (e.key !== "Escape") return;
            if (document.querySelector(".modal.is-open")) closeModal();
            else if (state.menuFor) closeMenu({ restoreFocus: true });
        });

        $("#detailToStatus").addEventListener("click", () => { const id = state.activeId; closeModal(); openStatus(id); });

        $("#statusForm").addEventListener("submit", e => {
            e.preventDefault();
            const id = state.activeId, d = byId(id).dataset;
            const status = $("#statusSelect").value, payment = $("#paymentSelect").value;

            if (status === d.status && payment === d.payment) {
                closeModal();
                toast(TEXT.noChanges);
                return;
            }

            saveChange(
                id, status, payment,
                TEXT.updated
                    .replace("{0}", id)
                    .replace("{1}", translateStatus(status))
                    .replace("{2}", translatePayment(payment)),
                $("#statusSubmit")
            );
        });

        $("#confirmCancel").addEventListener("click", e => {
            const id = state.activeId, d = byId(id).dataset;
            const payment = payKey(d.payment) === "paid" ? CFG.refundStatus : d.payment;

            saveChange(
                id, CFG.cancelStatus, payment,
                TEXT.cancelledMessage.replace("{0}", id),
                e.currentTarget
            );
        });
    }

    /* ---------- Başlat ---------- */
    function init() {
        initTable();
        initMenu();
        initModals();
        renderStats();
        readFilters();
        renderTable();
    }

    if (document.readyState === "loading") document.addEventListener("DOMContentLoaded", init);
    else init();
})();