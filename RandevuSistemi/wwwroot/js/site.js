(function () {
    const modalEl = document.getElementById('onayModal');

    if (!modalEl || !window.bootstrap) {
        return;
    }

    const modal = new bootstrap.Modal(modalEl);
    const baslikEl = document.getElementById('onayBaslik');
    const mesajEl = document.getElementById('onayMesaj');
    const evetBtn = document.getElementById('onayEvet');
    let bekleyenForm = null;

    document.addEventListener('submit', function (olay) {
        const form = olay.target;

        if (!(form instanceof HTMLFormElement) || !form.dataset.onay || form.dataset.onaylandi === '1') {
            return;
        }

        olay.preventDefault();
        bekleyenForm = form;
        baslikEl.textContent = form.dataset.onayBaslik || 'Emin misiniz?';
        mesajEl.textContent = form.dataset.onay;
        evetBtn.textContent = form.dataset.onayDugme || 'Evet';
        modal.show();
    });

    evetBtn.addEventListener('click', function () {
        if (!bekleyenForm) {
            return;
        }

        const form = bekleyenForm;
        bekleyenForm = null;
        form.dataset.onaylandi = '1';
        modal.hide();
        form.requestSubmit();
    });

    modalEl.addEventListener('hidden.bs.modal', function () {
        bekleyenForm = null;
    });
})();