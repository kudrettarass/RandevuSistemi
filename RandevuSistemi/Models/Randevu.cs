using System.ComponentModel.DataAnnotations;

namespace RandevuSistemi.Models;

public class Randevu
{
    public int Id { get; set; }

    [Display(Name = "Randevu Kodu")]
    public string Kod { get; set; } = "";

    [Display(Name = "Ad Soyad")]
    [Required(ErrorMessage = "Ad soyad gerekli")]
    [StringLength(80)]
    public string AdSoyad { get; set; } = "";

    [Display(Name = "Telefon")]
    [Required(ErrorMessage = "Telefon gerekli")]
    [Phone(ErrorMessage = "Geçerli bir telefon numarası girin")]
    public string Telefon { get; set; } = "";

    [Display(Name = "Not")]
    [StringLength(300)]
    public string? Not { get; set; }

    public int UzmanId { get; set; }
    public Uzman? Uzman { get; set; }

    public int HizmetId { get; set; }
    public Hizmet? Hizmet { get; set; }

    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }

    public RandevuDurumu Durum { get; set; } = RandevuDurumu.Beklemede;

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
}