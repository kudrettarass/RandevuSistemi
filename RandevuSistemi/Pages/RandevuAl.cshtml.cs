using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RandevuSistemi.Data;
using RandevuSistemi.Models;
using RandevuSistemi.Services;

namespace RandevuSistemi.Pages;

public class RandevuAlModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly SlotServisi _slotlar;

    public RandevuAlModel(AppDbContext db, SlotServisi slotlar)
    {
        _db = db;
        _slotlar = slotlar;
    }

    public List<Hizmet> Hizmetler { get; set; } = new();
    public List<Uzman> Uzmanlar { get; set; } = new();

    [BindProperty]
    public GirisModeli Giris { get; set; } = new();

    public class GirisModeli
    {
        [Required(ErrorMessage = "Lütfen bir hizmet seçin")]
        public int? HizmetId { get; set; }

        [Required(ErrorMessage = "Lütfen bir uzman seçin")]
        public int? UzmanId { get; set; }

        [Required(ErrorMessage = "Lütfen bir saat seçin")]
        public string? Saat { get; set; }

        [Required(ErrorMessage = "Ad soyad gerekli")]
        [StringLength(80, ErrorMessage = "Ad soyad en fazla 80 karakter olabilir")]
        public string AdSoyad { get; set; } = "";

        [Required(ErrorMessage = "Telefon gerekli")]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası girin")]
        public string Telefon { get; set; } = "";

        [StringLength(300, ErrorMessage = "Not en fazla 300 karakter olabilir")]
        public string? Not { get; set; }

        public bool KvkkOnay { get; set; }

        // Bot tuzağı: gerçek kullanıcılar bu alanı görmez ve boş bırakır.
        public string? Web { get; set; }
    }

    public async Task OnGetAsync(int? uzmanId, int? hizmetId)
    {
        await ListeleriYukleAsync();
        Giris.UzmanId = uzmanId;
        Giris.HizmetId = hizmetId;
    }

    public async Task<IActionResult> OnGetSlotlarAsync(int uzmanId, int hizmetId, string tarih)
    {
        if (!DateOnly.TryParseExact(tarih, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var gun))
        {
            return BadRequest();
        }

        var slotlar = await _slotlar.BosSlotlariGetirAsync(uzmanId, hizmetId, gun);

        var sonuc = slotlar.Select(s => new
        {
            deger = s.ToString("yyyy-MM-dd'T'HH:mm", CultureInfo.InvariantCulture),
            metin = s.ToString("HH:mm", CultureInfo.InvariantCulture)
        });

        return new JsonResult(sonuc);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await ListeleriYukleAsync();

        if (!string.IsNullOrEmpty(Giris.Web))
        {
            // Bot tuzağı doldurulmuş: kaydı oluşturmadan sessizce ana sayfaya yönlendir.
            return RedirectToPage("/Index");
        }

        if (!Giris.KvkkOnay)
        {
            ModelState.AddModelError("Giris.KvkkOnay", "Devam etmek için aydınlatma metnini okuduğunuzu onaylamanız gerekir.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (!DateTime.TryParseExact(Giris.Saat, "yyyy-MM-dd'T'HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var baslangic))
        {
            ModelState.AddModelError("Giris.Saat", "Geçersiz saat seçimi.");
            return Page();
        }

        var (randevu, hata) = await _slotlar.RandevuOlusturAsync(
            Giris.AdSoyad,
            Giris.Telefon,
            Giris.Not,
            Giris.UzmanId!.Value,
            Giris.HizmetId!.Value,
            baslangic);

        if (randevu == null)
        {
            ModelState.AddModelError("Giris.Saat", hata ?? "Randevu oluşturulamadı.");
            return Page();
        }

        return RedirectToPage("/Onay", new { kod = randevu.Kod });
    }

    private async Task ListeleriYukleAsync()
    {
        Hizmetler = await _db.Hizmetler.AsNoTracking().OrderBy(h => h.Id).ToListAsync();
        Uzmanlar = await _db.Uzmanlar.AsNoTracking().OrderBy(u => u.Id).ToListAsync();
    }
}