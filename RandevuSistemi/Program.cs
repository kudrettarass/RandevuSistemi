using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using RandevuSistemi.Data;
using RandevuSistemi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Yonetim");
});

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("AppDbContext") ?? "Data Source=randevu.db"));

builder.Services.AddScoped<SlotServisi>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Giris";
        options.AccessDeniedPath = "/Giris";
        options.Cookie.Name = "RandevuSistemi.Yonetim";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = false;
    });

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("hassas", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "bilinmiyor",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 8,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));

    options.OnRejected = async (context, iptal) =>
    {
        context.HttpContext.Response.ContentType = "text/plain; charset=utf-8";
        await context.HttpContext.Response.WriteAsync(
            "Çok fazla deneme yaptınız. Lütfen bir dakika sonra tekrar deneyin.", iptal);
    };
});

var app = builder.Build();

using (var kapsam = app.Services.CreateScope())
{
    var db = kapsam.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// Geliştirmede CSP sadece raporlanır, canlıda uygulanır.
var cspBaslikAdi = app.Environment.IsDevelopment()
    ? "Content-Security-Policy-Report-Only"
    : "Content-Security-Policy";

var baglanti = app.Environment.IsDevelopment()
    ? "connect-src 'self' ws: wss:; "
    : "connect-src 'self'; ";

var csp = "default-src 'self'; " +
          "script-src 'self' https://cdn.jsdelivr.net; " +
          "style-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net https://fonts.googleapis.com; " +
          "font-src 'self' https://cdn.jsdelivr.net https://fonts.gstatic.com; " +
          "img-src 'self' data:; " +
          baglanti +
          "frame-ancestors 'none'; base-uri 'self'; form-action 'self'";

app.Use(async (context, devam) =>
{
    var baslik = context.Response.Headers;
    baslik["X-Content-Type-Options"] = "nosniff";
    baslik["X-Frame-Options"] = "DENY";
    baslik["Referrer-Policy"] = "strict-origin-when-cross-origin";
    baslik["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    baslik[cspBaslikAdi] = csp;
    await devam();
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

app.Run();