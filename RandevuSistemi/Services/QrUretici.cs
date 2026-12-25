using QRCoder;

namespace RandevuSistemi.Services;

public static class QrUretici
{
    public static string SvgUret(string metin)
    {
        using var veri = QRCodeGenerator.GenerateQrCode(metin, QRCodeGenerator.ECCLevel.Q);
        using var cizici = new SvgQRCode(veri);
        return cizici.GetGraphic(6);
    }
}