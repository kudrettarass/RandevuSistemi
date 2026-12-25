using System.ComponentModel.DataAnnotations;

namespace RandevuSistemi.Models;

public class Hizmet
{
    public int Id { get; set; }

    [Required]
    public string Ad { get; set; } = "";

    public string Aciklama { get; set; } = "";

    public int SureDakika { get; set; } = 30;
}