using System.ComponentModel.DataAnnotations;

namespace RandevuSistemi.Models;

public class Uzman
{
    public int Id { get; set; }

    [Required]
    public string AdSoyad { get; set; } = "";

    [Required]
    public string Unvan { get; set; } = "";

    [Required]
    public string Alan { get; set; } = "";

    public int BaslangicSaati { get; set; } = 9;
    public int BitisSaati { get; set; } = 17;
    public int OgleArasiBaslangic { get; set; } = 12;
    public int OgleArasiBitis { get; set; } = 13;
}