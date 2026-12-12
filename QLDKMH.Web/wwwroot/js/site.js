(function () {
    "use strict";

    // Mobile sidebar drawer toggle
    const sidebar = document.getElementById("uitSidebar");
    const backdrop = document.getElementById("uitSidebarBackdrop");
    const toggleBtn = document.getElementById("uitSidebarToggle");

    function closeSidebar() {
        if (sidebar) sidebar.classList.remove("open");
        if (backdrop) backdrop.classList.remove("show");
    }

    if (toggleBtn && sidebar) {
        toggleBtn.addEventListener("click", function () {
            sidebar.classList.toggle("open");
            if (backdrop) backdrop.classList.toggle("show");
        });
    }

    if (backdrop) {
        backdrop.addEventListener("click", closeSidebar);
    }

    // Password visibility toggles
    document.querySelectorAll("[data-toggle-password]").forEach(function (btn) {
        btn.addEventListener("click", function () {
            const targetId = btn.getAttribute("data-toggle-password");
            const input = targetId ? document.getElementById(targetId) : null;
            if (!input) return;

            const isPassword = input.type === "password";
            input.type = isPassword ? "text" : "password";
            const icon = btn.querySelector("i");
            if (icon) {
                icon.className = isPassword ? "bi bi-eye-slash" : "bi bi-eye";
            }
        });
    });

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
            '<button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>' +
            "</div>";
        toastEl.querySelector(".toast-body").textContent = message;
        container.appendChild(toastEl);

        const toast = new bootstrap.Toast(toastEl, { delay: 3500 });
        toast.show();
        toastEl.addEventListener("hidden.bs.toast", function () {
            toastEl.remove();
        });
    };

    // Global Confirm Delete modal helper for upcoming CRUD modules
    window.confirmUitDelete = function (message, onConfirm) {
        const modalEl = document.getElementById("uitConfirmDeleteModal");
        if (!modalEl || typeof bootstrap === "undefined") {
            if (window.confirm(message)) onConfirm();
            return;
        }
        const msgEl = document.getElementById("uitConfirmDeleteMessage");
        const okBtn = document.getElementById("uitConfirmDeleteOkBtn");
        if (msgEl) msgEl.textContent = message;

        const modal = bootstrap.Modal.getOrCreateInstance(modalEl);
        const handler = function () {
            okBtn.removeEventListener("click", handler);
            modal.hide();
            onConfirm();
        };
        okBtn.addEventListener("click", handler);
        modal.show();
    };
})();
