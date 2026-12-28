(function () {
    "use strict";

    // Mobile sidebar drawer toggle
    const sidebar = document.getElementById("uitSidebar");
    const backdrop = document.getElementById("uitSidebarBackdrop");
    const toggleBtn = document.getElementById("uitSidebarToggle");

    function closeSidebar() {
        if (sidebar) sidebar.classList.remove("open");
        if (backdrop) backdrop.classList.remove("show");
        if (toggleBtn) toggleBtn.setAttribute("aria-expanded", "false");
    }

    if (toggleBtn && sidebar) {
        toggleBtn.addEventListener("click", function () {
            const isOpen = sidebar.classList.toggle("open");
            if (backdrop) backdrop.classList.toggle("show", isOpen);
            toggleBtn.setAttribute("aria-expanded", isOpen ? "true" : "false");
        });
    }

    if (backdrop) {
        backdrop.addEventListener("click", closeSidebar);
    }

    // Password visibility toggles with accessible state
    document.querySelectorAll("[data-toggle-password]").forEach(function (btn) {
        btn.addEventListener("click", function () {
            const targetId = btn.getAttribute("data-toggle-password");
            const input = targetId ? document.getElementById(targetId) : null;
            if (!input) return;

            const showPlain = input.type === "password";
            input.type = showPlain ? "text" : "password";
            btn.setAttribute("aria-pressed", showPlain ? "true" : "false");
            btn.setAttribute("aria-label", showPlain ? "Ẩn mật khẩu" : "Hiện mật khẩu");

            const icon = btn.querySelector("i");
            if (icon) {
                icon.className = showPlain ? "bi bi-eye-slash" : "bi bi-eye";
            }
        });
    });

    // Focusable Error Summary after failed server validation
    const errorSummary = document.querySelector(".validation-summary-errors");
    if (errorSummary) {
        errorSummary.setAttribute("tabindex", "-1");
        errorSummary.focus();
    }

    // Prevent double-submit on primary forms
    document.querySelectorAll("form[data-uit-submit-lock]").forEach(function (form) {
        form.addEventListener("submit", function () {
            if (typeof jQuery !== "undefined" && typeof jQuery(form).valid === "function" && !jQuery(form).valid()) {
                return;
            }
            const btn = form.querySelector('button[type="submit"]');
            if (btn && !btn.disabled) {
                btn.disabled = true;
                const loadingText = btn.getAttribute("data-loading-text") || "Đang xử lý...";
                btn.textContent = loadingText;
            }
        });
    });

    // Use for every server value interpolated into an innerHTML string.
    window.escapeHtml = function (value) {
        return String(value ?? "").replace(/[&<>"']/g, c => `&#${c.charCodeAt(0)};`);
    };

    // Global Toast helper for upcoming CRUD modules
    window.showUitToast = function (message, type) {
        const container = document.getElementById("uitToastContainer");
        if (!container || typeof bootstrap === "undefined") return;

        const bgClass = type === "danger"
            ? "text-bg-danger"
            : type === "warning"
                ? "text-bg-warning"
                : "text-bg-success";

        const toastEl = document.createElement("div");
        toastEl.className = "toast align-items-center border-0 " + bgClass;
        toastEl.setAttribute("role", "alert");
        toastEl.innerHTML =
            '<div class="d-flex">' +
            '<div class="toast-body fw-medium"></div>' +
            '<button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Đóng thông báo"></button>' +
            "</div>";
        toastEl.querySelector(".toast-body").textContent = message;
        container.appendChild(toastEl);

        const toast = new bootstrap.Toast(toastEl, { delay: 3500 });
        toast.show();
        toastEl.addEventListener("hidden.bs.toast", function () {
            toastEl.remove();
        });
    };

    // Global Confirm Delete modal helper with proper listener cleanup
    window.confirmUitDelete = function (message, onConfirm, title, okText) {
        const modalEl = document.getElementById("uitConfirmDeleteModal");
        if (!modalEl || typeof bootstrap === "undefined") {
            if (window.confirm(message)) onConfirm();
            return;
        }
        const msgEl = document.getElementById("uitConfirmDeleteMessage");
        const okBtn = document.getElementById("uitConfirmDeleteOkBtn");
        if (msgEl) msgEl.textContent = message;
        modalEl.querySelector("#uitConfirmDeleteTitle").textContent = title || "Xác nhận xóa dữ liệu";
        okBtn.textContent = okText || "Xác nhận xóa";

        const modal = bootstrap.Modal.getOrCreateInstance(modalEl);

        const cleanup = function () {
            okBtn.removeEventListener("click", onOk);
            modalEl.removeEventListener("hidden.bs.modal", cleanup);
        };
        const onOk = function () {
            cleanup();
            modal.hide();
            onConfirm();
        };

        okBtn.addEventListener("click", onOk);
        modalEl.addEventListener("hidden.bs.modal", cleanup);
        modal.show();
    };
})();
