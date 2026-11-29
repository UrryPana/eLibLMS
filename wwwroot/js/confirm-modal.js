// Global reusable confirmation modal for critical actions (add, update, delete, logout)
(function () {
    let pendingForm = null;
    let pendingAction = null;

    function getElements() {
        return {
            modal: document.getElementById('globalConfirmModal'),
            title: document.getElementById('globalConfirmTitle'),
            message: document.getElementById('globalConfirmMessage'),
            confirmBtn: document.getElementById('globalConfirmBtn'),
            cancelBtn: document.getElementById('globalConfirmCancelBtn'),
            backdrop: document.getElementById('globalConfirmBackdrop')
        };
    }

    function openModal({ title, message, confirmText, variant, onConfirm }) {
        const els = getElements();
        if (!els.modal) {
            if (window.confirm(message || 'Are you sure?')) {
                onConfirm();
            }
            return;
        }

        els.title.textContent = title || 'Confirm Action';
        els.message.textContent = message || 'Are you sure you want to proceed?';
        els.confirmBtn.textContent = confirmText || 'Confirm';

        els.confirmBtn.className = variant === 'danger'
            ? 'px-4 py-2 rounded-lg text-sm font-medium text-white bg-rose-600 hover:bg-rose-700 focus:outline-none focus:ring-2 focus:ring-rose-500 transition cursor-pointer'
            : 'px-4 py-2 rounded-lg text-sm font-medium text-white bg-indigo-600 hover:bg-indigo-700 focus:outline-none focus:ring-2 focus:ring-indigo-500 transition cursor-pointer';

        pendingAction = onConfirm;
        els.modal.classList.remove('hidden');
        els.modal.setAttribute('aria-hidden', 'false');
        els.confirmBtn.focus();
    }

    function closeModal() {
        const els = getElements();
        if (!els.modal) return;
        els.modal.classList.add('hidden');
        els.modal.setAttribute('aria-hidden', 'true');
        pendingForm = null;
        pendingAction = null;
    }

    document.addEventListener('DOMContentLoaded', () => {
        const els = getElements();
        if (!els.modal) return;

        els.confirmBtn.addEventListener('click', () => {
            const action = pendingAction;
            closeModal();
            if (typeof action === 'function') {
                action();
            }
        });

        els.cancelBtn.addEventListener('click', closeModal);
        els.backdrop.addEventListener('click', closeModal);

        document.addEventListener('keydown', (e) => {
            if (e.key === 'Escape' && !els.modal.classList.contains('hidden')) {
                closeModal();
            }
        });

        // Intercept any form with data-confirm attribute
        document.addEventListener('submit', (e) => {
            const form = e.target;
            if (!(form instanceof HTMLFormElement)) return;
            if (form.dataset.confirmed === 'true') {
                form.dataset.confirmed = 'false';
                return;
            }

            const submitter = e.submitter;
            const confirmMsg = submitter?.dataset?.confirm || form.dataset.confirm;
            if (!confirmMsg) return;

            e.preventDefault();
            const title = submitter?.dataset?.confirmTitle || form.dataset.confirmTitle || 'Confirm Action';
            const confirmText = submitter?.dataset?.confirmText || form.dataset.confirmText || 'Confirm';
            const variant = submitter?.dataset?.confirmVariant || form.dataset.confirmVariant || 'primary';

            openModal({
                title,
                message: confirmMsg,
                confirmText,
                variant,
                onConfirm: () => {
                    form.dataset.confirmed = 'true';
                    if (submitter && typeof form.requestSubmit === 'function') {
                        form.requestSubmit(submitter);
                    } else {
                        form.submit();
                    }
                }
            });
        });
    });

    window.eLibraryConfirm = openModal;
})();
