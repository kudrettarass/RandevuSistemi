namespace RandevuSistemi.Models;

public enum RandevuDurumu
{
    Beklemede,
    Onaylandi,
    Iptal,
    Tamamlandi
}

public static class RandevuDurumuYardimci
{
    public static string Metin(this RandevuDurumu durum) => durum switch
    {
        RandevuDurumu.Beklemede => "Beklemede",
        RandevuDurumu.Onaylandi => "Onaylandı",
        RandevuDurumu.Iptal => "İptal edildi",
        RandevuDurumu.Tamamlandi => "Tamamlandı",
        _ => durum.ToString()
    };

    public static string Sinif(this RandevuDurumu durum) => durum switch
    {
        RandevuDurumu.Beklemede => "durum-beklemede",
        RandevuDurumu.Onaylandi => "durum-onaylandi",
        RandevuDurumu.Iptal => "durum-iptal",
        RandevuDurumu.Tamamlandi => "durum-tamamlandi",
        _ => "durum-beklemede"
    };
}