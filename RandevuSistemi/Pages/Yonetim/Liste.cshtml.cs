using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RandevuSistemi.Data;
using RandevuSistemi.Models;

namespace RandevuSistemi.Pages.Yonetim;

public class ListeModel : PageModel
{
    private readonly AppDbContext _db;

    public ListeModel(AppDbContext db)
    {
        _db = db;
    }

    public List<Randevu> Randevular { get; set; } = new();

    public int BugunSayisi { get; set; }
    public int HaftaSayisi { get; set; }
    public int BekleyenSayisi { get; set; }
    public int ToplamSayisi { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Durum { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Ara { get; set; }

    public async Task OnGetAsync()
    {
        var bugun = DateTime.Today;
        var yarin = bugun.AddDays(1);
        var haftaSonu = bugun.AddDays(7);

        var aktif = _db.Randevular.Where(r => r.Durum != RandevuDurumu.Iptal);

        BugunSayisi = await aktif.CountAsync(r => r.Baslangic >= bugun && r.Baslangic < yarin);
        HaftaSayisi = await aktif.CountAsync(r => r.Baslangic >= bugun && r.Baslangic < haftaSonu);
        BekleyenSayisi = await _db.Randevular.CountAsync(r => r.Durum == RandevuDurumu.Beklemede);
        ToplamSayisi = await _db.Randevular.CountAsync();

        var sorgu = _db.Randevular
            .Include(r => r.Uzman)
            .Include(r => r.Hizmet)
            .AsQueryable();

        if (Enum.TryParse<RandevuDurumu>(Durum, out var durum))
        {
            sorgu = sorgu.Where(r => r.Durum == durum);
        }

        if (!string.IsNullOrWhiteSpace(Ara))
        {
            var aranan = Ara.Trim();
            var kod = aranan.ToUpperInvariant();
            sorgu = sorgu.Where(r => r.AdSoyad.Contains(aranan) || r.Telefon.Contains(aranan) || r.Kod.Contains(kod));
        }

        Randevular = await sorgu.OrderByDescending(r => r.Baslangic).Take(200).ToListAsync();
    }

    public async Task<IActionResult> OnPostDurumAsync(int id, RandevuDurumu durum)
    {
        var randevu = await _db.Randevular.FindAsync(id);

        if (randevu != null)
        {
            randevu.Durum = durum;
            await _db.SaveChangesAsync();
            TempData["Mesaj"] = "Randevu durumu güncellendi.";
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostSilAsync(int id)
    {
        var randevu = await _db.Randevular.FindAsync(id);

        if (randevu != null)
        {
            _db.Randevular.Remove(randevu);
            await _db.SaveChangesAsync();
            TempData["Mesaj"] = "Randevu silindi.";
        }

        return RedirectToPage();
    }
}