(function () {
    const form = document.getElementById('randevuForm');
    if (!form) {
        return;
    }

    const tarih = document.getElementById('tarih');
    const kutu = document.getElementById('slotlar');
    const ozetHizmet = document.getElementById('ozetHizmet');
    const ozetUzman = document.getElementById('ozetUzman');
    const ozetZaman = document.getElementById('ozetZaman');

    let tercih = form.dataset.onceki || '';
    let istekNo = 0;

    function secili(ad) {
        return form.querySelector('input[name="' + ad + '"]:checked');
    }

    function bicimle(deger) {
        const parcalar = deger.split('T');
        const tarihParcalari = parcalar[0].split('-');
        return tarihParcalari[2] + '.' + tarihParcalari[1] + '.' + tarihParcalari[0] + ' ' + parcalar[1];
    }

    function ozetGuncelle() {
        const hizmet = secili('Giris.HizmetId');
        const uzman = secili('Giris.UzmanId');
        const saat = secili('Giris.Saat');

        ozetHizmet.textContent = hizmet ? hizmet.closest('label').querySelector('.baslik').textContent : '-';
        ozetUzman.textContent = uzman ? uzman.closest('label').querySelector('.baslik').textContent : '-';
        ozetZaman.textContent = saat ? bicimle(saat.value) : '-';
    }

    function mesajGoster(metin, sinif) {
        kutu.innerHTML = '';
        const p = document.createElement('p');
        p.className = sinif + ' mb-0';
        p.textContent = metin;
        kutu.appendChild(p);
    }

    async function slotlariYukle() {
        const hizmet = secili('Giris.HizmetId');
        const uzman = secili('Giris.UzmanId');
        ozetGuncelle();

        if (!hizmet || !uzman || !tarih.value) {
            mesajGoster('Önce hizmet, uzman ve tarih seçin.', 'text-muted');
            return;
        }

        const bu = ++istekNo;
        mesajGoster('Müsait saatler getiriliyor...', 'text-muted');

        try {
            const adres = '?handler=Slotlar&uzmanId=' + uzman.value + '&hizmetId=' + hizmet.value + '&tarih=' + tarih.value;
            const yanit = await fetch(adres);
            if (!yanit.ok) {
                throw new Error('İstek başarısız');
            }

            const liste = await yanit.json();
            if (bu !== istekNo) {
                return;
            }

            if (liste.length === 0) {
                mesajGoster('Bu tarihte müsait saat yok. Başka bir gün seçin.', 'text-muted');
                return;
            }

            kutu.innerHTML = '';
            liste.forEach(function (s) {
                const etiket = document.createElement('label');
                etiket.className = 'slot';

                const girdi = document.createElement('input');
                girdi.type = 'radio';
                girdi.name = 'Giris.Saat';
                girdi.value = s.deger;
                if (s.deger === tercih) {
                    girdi.checked = true;
                }
                girdi.addEventListener('change', ozetGuncelle);

                const yazi = document.createElement('span');
                yazi.textContent = s.metin;

                etiket.appendChild(girdi);
                etiket.appendChild(yazi);
                kutu.appendChild(etiket);
            });

            tercih = '';
            ozetGuncelle();
        } catch (hata) {
            if (bu === istekNo) {
                mesajGoster('Saatler alınamadı. Sayfayı yenileyip tekrar deneyin.', 'text-danger');
            }
        }
    }

    form.querySelectorAll('input[name="Giris.HizmetId"], input[name="Giris.UzmanId"]').forEach(function (girdi) {
        girdi.addEventListener('change', function () {
            tercih = '';
            slotlariYukle();
        });
    });

    tarih.addEventListener('change', function () {
        tercih = '';
        slotlariYukle();
    });

    if (tercih) {
        tarih.value = tercih.substring(0, 10);
    }

    slotlariYukle();
})();