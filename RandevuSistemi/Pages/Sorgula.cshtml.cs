using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using RandevuSistemi.Data;
using RandevuSistemi.Models;

namespace RandevuSistemi.Pages;

[EnableRateLimiting("hassas")]
public class SorgulaModel : PageModel
{
    private readonly AppDbContext _db;

    public SorgulaModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public string Kod { get; set; } = "";

    [BindProperty]
    public string Telefon { get; set; } = "";

    public Randevu? Bulunan { get; set; }
    public string? Hata { get; set; }
    public string? Bilgi { get; set; }

    public void OnGet(string? kod)
    {
        if (!string.IsNullOrWhiteSpace(kod))
        {
            Kod = kod;
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await BulAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostIptalAsync()
    {
        await BulAsync();

        if (Bulunan != null)
        {
            var iptalEdilebilir = (Bulunan.Durum == RandevuDurumu.Beklemede || Bulunan.Durum == RandevuDurumu.Onaylandi)
                                  && Bulunan.Baslangic > DateTime.Now;

            if (iptalEdilebilir)
            {
                Bulunan.Durum = RandevuDurumu.Iptal;
                await _db.SaveChangesAsync();
                Bilgi = "Randevunuz iptal edildi.";
            }
            else
            {
                Hata = "Bu randevu iptal edilemez.";
            }
        }

        return Page();
    }

    private async Task BulAsync()
    {
        var kod = (Kod ?? "").Trim().ToUpperInvariant();
        var telefon = SonOnHane(Telefon);

        var randevu = await _db.Randevular
            .Include(x => x.Uzman)
            .Include(x => x.Hizmet)
            .FirstOrDefaultAsync(x => x.Kod == kod);

        // Kod yanlış da olsa telefon yanlış da olsa aynı mesaj: hangisinin doğru olduğu sızdırılmaz.
        if (randevu == null || telefon.Length < 7 || SonOnHane(randevu.Telefon) != telefon)
        {
            Hata = "Bu bilgilerle bir randevu bulunamadı.";
            return;
        }

        Bulunan = randevu;
    }

    private static string SonOnHane(string? metin)
    {
        var rakamlar = new string((metin ?? "").Where(char.IsDigit).ToArray());
        return rakamlar.Length > 10 ? rakamlar[^10..] : rakamlar;
    }
}