using Microsoft.EntityFrameworkCore;
using RandevuSistemi.Models;

namespace RandevuSistemi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Randevu> Randevular => Set<Randevu>();
    public DbSet<Uzman> Uzmanlar => Set<Uzman>();
    public DbSet<Hizmet> Hizmetler => Set<Hizmet>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Randevu>(e =>
        {
            e.HasIndex(r => r.Kod).IsUnique();
            e.HasIndex(r => new { r.UzmanId, r.Baslangic });
            e.Property(r => r.Durum).HasConversion<string>();

            e.HasOne(r => r.Uzman)
                .WithMany()
                .HasForeignKey(r => r.UzmanId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(r => r.Hizmet)
                .WithMany()
                .HasForeignKey(r => r.HizmetId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Uzman>().HasData(
            new Uzman { Id = 1, AdSoyad = "Dr. Elif Aydın", Unvan = "Uzman Doktor", Alan = "Dahiliye" },
            new Uzman { Id = 2, AdSoyad = "Dr. Mert Kaya", Unvan = "Uzman Doktor", Alan = "Ortopedi" },
            new Uzman { Id = 3, AdSoyad = "Dyt. Zeynep Arslan", Unvan = "Diyetisyen", Alan = "Beslenme ve Diyet" }
        );

        modelBuilder.Entity<Hizmet>().HasData(
            new Hizmet { Id = 1, Ad = "İlk Muayene", Aciklama = "Ayrıntılı değerlendirme ve ilk görüşme", SureDakika = 30 },
            new Hizmet { Id = 2, Ad = "Kontrol Muayenesi", Aciklama = "Önceki muayene sonrası takip", SureDakika = 30 },
            new Hizmet { Id = 3, Ad = "Detaylı Danışmanlık", Aciklama = "Uzun süreli plan ve değerlendirme", SureDakika = 60 }
        );
    }
}