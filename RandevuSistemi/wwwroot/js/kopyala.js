(function () {
    const dugme = document.querySelector('[data-kod-kopyala]');
    if (!dugme) {
        return;
    }

    const durum = document.getElementById('kopyaDurum');
    const ikon = dugme.querySelector('i');
    const ilkYazi = durum ? durum.textContent : '';

    function eskiYontemleKopyala(metin) {
        const alan = document.createElement('textarea');
        alan.value = metin;
        alan.setAttribute('readonly', '');
        alan.style.position = 'fixed';
        alan.style.opacity = '0';
        document.body.appendChild(alan);
        alan.select();

        let basarili = false;
        try {
            basarili = document.execCommand('copy');
        } catch (hata) {
            basarili = false;
        }

        document.body.removeChild(alan);
        return basarili;
    }

    async function kopyala() {
        const metin = dugme.getAttribute('data-kod-kopyala');
        let basarili = false;

        if (navigator.clipboard && window.isSecureContext) {
            try {
                await navigator.clipboard.writeText(metin);
                basarili = true;
            } catch (hata) {
                basarili = false;
            }
        }

        if (!basarili) {
            basarili = eskiYontemleKopyala(metin);
        }

        if (durum) {
            durum.textContent = basarili ? 'Kopyalandı' : 'Kopyalanamadı, kodu elle seçin';
        }

        if (!basarili) {
            return;
        }

        dugme.classList.add('kopyalandi');
        if (ikon) {
            ikon.className = 'bi bi-clipboard-check';
        }

        setTimeout(function () {
            dugme.classList.remove('kopyalandi');
            if (ikon) {
                ikon.className = 'bi bi-clipboard';
            }
            if (durum) {
                durum.textContent = ilkYazi;
            }
        }, 2000);
    }

    dugme.addEventListener('click', kopyala);
})();