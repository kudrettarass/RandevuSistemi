using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using RandevuSistemi.Data;
using RandevuSistemi.Models;
using RandevuSistemi.Services;

namespace RandevuSistemi.Pages;

[EnableRateLimiting("hassas")]
public class OnayModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public OnayModel(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public Randevu Randevu { get; set; } = default!;
    public string SorguAdresi { get; set; } = "";
    public string QrSvg { get; set; } = "";

    public async Task<IActionResult> OnGetAsync(string? kod)
    {
        if (string.IsNullOrWhiteSpace(kod))
        {
            return RedirectToPage("/Index");
        }

        var randevu = await BulAsync(kod);
        if (randevu == null)
        {
            return NotFound();
        }

        Randevu = randevu;
        SorguAdresi = SorguAdresiOlustur(randevu.Kod);
        QrSvg = string.IsNullOrEmpty(SorguAdresi) ? "" : QrUretici.SvgUret(SorguAdresi);

        return Page();
    }

    public async Task<IActionResult> OnGetTakvimAsync(string? kod)
    {
        if (string.IsNullOrWhiteSpace(kod))
        {
            return NotFound();
        }

        var r = await BulAsync(kod);
        if (r == null)
        {
            return NotFound();
        }

        var sb = new StringBuilder();
        sb.Append("BEGIN:VCALENDAR\r\n");
        sb.Append("VERSION:2.0\r\n");
        sb.Append("PRODID:-//RandevuSistemi//TR\r\n");
        sb.Append("BEGIN:VEVENT\r\n");
        sb.Append($"UID:{r.Kod}@randevusistemi\r\n");
        sb.Append($"DTSTAMP:{DateTime.UtcNow:yyyyMMdd'T'HHmmss'Z'}\r\n");
        sb.Append($"DTSTART:{r.Baslangic:yyyyMMdd'T'HHmmss}\r\n");
        sb.Append($"DTEND:{r.Bitis:yyyyMMdd'T'HHmmss}\r\n");
        sb.Append($"SUMMARY:{Kacis(r.Hizmet?.Ad ?? "Randevu")} - {Kacis(r.Uzman?.AdSoyad ?? "")}\r\n");
        sb.Append($"DESCRIPTION:Randevu kodu: {r.Kod}\r\n");
        sb.Append("END:VEVENT\r\n");
        sb.Append("END:VCALENDAR\r\n");

        return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/calendar; charset=utf-8", $"randevu-{r.Kod}.ics");
    }

    public string GoogleTakvimAdresi(Randevu r)
    {
        var baslik = Uri.EscapeDataString($"{r.Hizmet?.Ad ?? "Randevu"} - {r.Uzman?.AdSoyad ?? ""}".Trim(' ', '-'));
        var detay = Uri.EscapeDataString($"Randevu kodu: {r.Kod}");
        var baslangic = r.Baslangic.ToString("yyyyMMddTHHmmss");
        var bitis = r.Bitis.ToString("yyyyMMddTHHmmss");

        return $"https://calendar.google.com/calendar/render?action=TEMPLATE&text={baslik}&dates={baslangic}/{bitis}&details={detay}";
    }

    private string SorguAdresiOlustur(string kod)
    {
        var genelAdres = _config["App:PublicBaseUrl"];
        if (string.IsNullOrWhiteSpace(genelAdres))
        {
            genelAdres = _config["Uygulama:GenelAdres"];
        }

        if (!string.IsNullOrWhiteSpace(genelAdres))
        {
            return $"{genelAdres.TrimEnd('/')}/Onay?handler=Takvim&kod={Uri.EscapeDataString(kod)}";
        }

        var tabanAdres = $"{Request.Scheme}://{Request.Host}";
        return $"{tabanAdres}/Onay?handler=Takvim&kod={Uri.EscapeDataString(kod)}";
    }

    private Task<Randevu?> BulAsync(string kod)
    {
        var temiz = kod.Trim().ToUpperInvariant();

        return _db.Randevular
            .AsNoTracking()
            .Include(x => x.Uzman)
            .Include(x => x.Hizmet)
            .FirstOrDefaultAsync(x => x.Kod == temiz);
    }

    private static string Kacis(string metin)
    {
        return metin
            .Replace("\\", "\\\\")
            .Replace(";", "\\;")
            .Replace(",", "\\,")
            .Replace("\n", "\\n");
    }
}