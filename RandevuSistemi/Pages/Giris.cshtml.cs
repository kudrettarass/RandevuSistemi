using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;

namespace RandevuSistemi.Pages;

[EnableRateLimiting("hassas")]
public class GirisModel : PageModel
{
    private readonly IConfiguration _config;
    private readonly ILogger<GirisModel> _log;

    public GirisModel(IConfiguration config, ILogger<GirisModel> log)
    {
        _config = config;
        _log = log;
    }

    [BindProperty]
    public string KullaniciAdi { get; set; } = "";

    [BindProperty]
    public string Sifre { get; set; } = "";

    public string? Hata { get; set; }

    public IActionResult OnGet()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToPage("/Yonetim/Liste");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var dogruAd = _config["Admin:KullaniciAdi"];
        var dogruSifre = _config["Admin:Sifre"];

        if (string.IsNullOrEmpty(dogruAd) || string.IsNullOrEmpty(dogruSifre))
        {
            _log.LogWarning("Yönetici bilgileri bulunamadı. 'Admin:KullaniciAdi' ve 'Admin:Sifre' ayarlarını kontrol edin.");
            Hata = "Yönetici girişi şu anda yapılandırılmamış.";
            return Page();
        }

        var adDogru = SabitSureliKarsilastir(KullaniciAdi, dogruAd);
        var sifreDogru = SabitSureliKarsilastir(Sifre, dogruSifre);

        if (!(adDogru && sifreDogru))
        {
            _log.LogWarning("Başarısız yönetici girişi denemesi. IP: {Ip}", HttpContext.Connection.RemoteIpAddress);
            await Task.Delay(600);
            Hata = "Kullanıcı adı veya şifre hatalı.";
            return Page();
        }

        var claims = new List<Claim> { new Claim(ClaimTypes.Name, KullaniciAdi) };
        var kimlik = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(kimlik));

        return RedirectToPage("/Yonetim/Liste");
    }

    private static bool SabitSureliKarsilastir(string? girilen, string dogru)
    {
        var a = Encoding.UTF8.GetBytes(girilen ?? "");
        var b = Encoding.UTF8.GetBytes(dogru);
        return CryptographicOperations.FixedTimeEquals(a, b);
    }
}