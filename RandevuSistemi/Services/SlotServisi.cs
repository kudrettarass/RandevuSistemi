using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using RandevuSistemi.Data;
using RandevuSistemi.Models;

namespace RandevuSistemi.Services;

public class SlotServisi
{
    public const int AdimDakika = 30;
    public const int MaksimumAktifRandevu = 3;
    private const int MaksimumGun = 60;

    private readonly AppDbContext _db;

    public SlotServisi(AppDbContext db)
    {
        _db = db;
    }

    public static string Rakamlar(string? metin)
    {
        return new string((metin ?? "").Where(char.IsDigit).ToArray());
    }

    public static string SonOnHane(string? metin)
    {
        var rakamlar = Rakamlar(metin);
        return rakamlar.Length > 10 ? rakamlar[^10..] : rakamlar;
    }

    public async Task<List<DateTime>> BosSlotlariGetirAsync(int uzmanId, int hizmetId, DateOnly tarih)
    {
        var uzman = await _db.Uzmanlar.AsNoTracking().FirstOrDefaultAsync(u => u.Id == uzmanId);
        var hizmet = await _db.Hizmetler.AsNoTracking().FirstOrDefaultAsync(h => h.Id == hizmetId);

        if (uzman == null || hizmet == null)
        {
            return new List<DateTime>();
        }

        if (tarih > DateOnly.FromDateTime(DateTime.Today.AddDays(MaksimumGun)))
        {
            return new List<DateTime>();
        }

        var gunBaslangic = tarih.ToDateTime(TimeOnly.MinValue);
        var gunBitis = gunBaslangic.AddDays(1);

        var dolu = await _db.Randevular
            .AsNoTracking()
            .Where(r => r.UzmanId == uzmanId
                        && r.Durum != RandevuDurumu.Iptal
                        && r.Baslangic < gunBitis
                        && r.Bitis > gunBaslangic)
            .Select(r => new { r.Baslangic, r.Bitis })
            .ToListAsync();

        var doluListe = dolu.Select(d => (d.Baslangic, d.Bitis)).ToList();

        return SlotlariHesapla(uzman, hizmet.SureDakika, tarih, doluListe, DateTime.Now);
    }

    // Saf fonksiyon: veritabanına bağlı değil, bu yüzden kolayca test edilebilir.
    public static List<DateTime> SlotlariHesapla(
        Uzman uzman,
        int sureDakika,
        DateOnly tarih,
        IReadOnlyList<(DateTime Baslangic, DateTime Bitis)> dolu,
        DateTime simdi)
    {
        var sonuc = new List<DateTime>();

        if (tarih.DayOfWeek == DayOfWeek.Sunday)
        {
            return sonuc;
        }

        var gun = tarih.ToDateTime(TimeOnly.MinValue);
        var mesaiBaslangic = gun.AddHours(uzman.BaslangicSaati);
        var mesaiBitis = gun.AddHours(uzman.BitisSaati);
        var ogleBaslangic = gun.AddHours(uzman.OgleArasiBaslangic);
        var ogleBitis = gun.AddHours(uzman.OgleArasiBitis);
        var enErken = simdi.AddMinutes(30);

        for (var baslangic = mesaiBaslangic;
             baslangic.AddMinutes(sureDakika) <= mesaiBitis;
             baslangic = baslangic.AddMinutes(AdimDakika))
        {
            var bitis = baslangic.AddMinutes(sureDakika);

            if (baslangic < enErken)
            {
                continue;
            }

            if (baslangic < ogleBitis && bitis > ogleBaslangic)
            {
                continue;
            }

            if (dolu.Any(d => d.Baslangic < bitis && d.Bitis > baslangic))
            {
                continue;
            }

            sonuc.Add(baslangic);
        }

        return sonuc;
    }

    public async Task<(Randevu? Randevu, string? Hata)> RandevuOlusturAsync(
        string adSoyad,
        string telefon,
        string? not,
        int uzmanId,
        int hizmetId,
        DateTime baslangic)
    {
        var temizAd = (adSoyad ?? "").Trim();
        if (temizAd.Length == 0 || temizAd.Length > 80)
        {
            return (null, "Ad soyad 1 ile 80 karakter arasında olmalıdır.");
        }

        var telefonRakam = Rakamlar(telefon);
        if (telefonRakam.Length < 10 || telefonRakam.Length > 15)
        {
            return (null, "Lütfen geçerli bir telefon numarası girin (alan koduyla birlikte en az 10 hane).");
        }

        var hizmet = await _db.Hizmetler.FindAsync(hizmetId);
        var uzman = await _db.Uzmanlar.FindAsync(uzmanId);

        if (hizmet == null || uzman == null)
        {
            return (null, "Seçilen uzman veya hizmet bulunamadı.");
        }

        // Kötüye kullanımı önlemek için: aynı telefonla sınırlı sayıda aktif randevu.
        var sonOn = SonOnHane(telefonRakam);
        var simdi = DateTime.Now;
        var aktifSayisi = await _db.Randevular.CountAsync(r =>
            r.Durum != RandevuDurumu.Iptal
            && r.Durum != RandevuDurumu.Tamamlandi
            && r.Baslangic > simdi
            && r.Telefon.EndsWith(sonOn));

        if (aktifSayisi >= MaksimumAktifRandevu)
        {
            return (null, $"Aynı telefon numarasıyla en fazla {MaksimumAktifRandevu} aktif randevu alınabilir.");
        }

        // Sunucu tarafında yeniden kontrol: iki kişi aynı anda aynı saati seçse bile çakışma olmaz.
        var bos = await BosSlotlariGetirAsync(uzmanId, hizmetId, DateOnly.FromDateTime(baslangic));
        if (!bos.Contains(baslangic))
        {
            return (null, "Seçtiğiniz saat artık müsait değil. Lütfen başka bir saat seçin.");
        }

        var randevu = new Randevu
        {
            Kod = await KodUretAsync(),
            AdSoyad = temizAd,
            Telefon = telefonRakam,
            Not = string.IsNullOrWhiteSpace(not) ? null : not.Trim(),
            UzmanId = uzmanId,
            HizmetId = hizmetId,
            Baslangic = baslangic,
            Bitis = baslangic.AddMinutes(hizmet.SureDakika),
            Durum = RandevuDurumu.Beklemede,
            OlusturmaTarihi = DateTime.Now
        };

        _db.Randevular.Add(randevu);
        await _db.SaveChangesAsync();

        return (randevu, null);
    }

    private async Task<string> KodUretAsync()
    {
        const string harfler = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

        while (true)
        {
            var karakterler = new char[8];
            for (var i = 0; i < karakterler.Length; i++)
            {
                karakterler[i] = harfler[RandomNumberGenerator.GetInt32(harfler.Length)];
            }

            var kod = new string(karakterler);

            if (!await _db.Randevular.AnyAsync(r => r.Kod == kod))
            {
                return kod;
            }
        }
    }
}