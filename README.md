# Randevu Sistemi

Küçük işletmeler için bir randevu uygulaması. ASP.NET Core Razor Pages ve SQLite ile yaptım. Müşteri hizmet, uzman ve saat seçerek randevu alıyor, işletme sahibi randevuları bir panelden yönetiyor.

![Ana sayfa](docs/ana-sayfa.png)

## Neler yapıyor

- Uzmanın mesaisine, öğle arasına ve dolu saatlere bakarak boş saatleri hesaplıyor
- Aynı saate ikinci randevuyu engelliyor. Seçilen saat kayıt anında sunucuda bir kez daha kontrol ediliyor
- Müşteri, randevu kodu ve telefon numarasıyla randevusunu sorgulayıp iptal edebiliyor
- Onay sayfasında kodu tek tıkla kopyalama, QR kod ve takvime ekleme (.ics) var
- Yönetim panelinde arama, durum filtresi ve randevuyu onaylama, tamamlama, iptal etme var

## Proje yapısı ve öne çıkan parçalar

- Randevu oluşturma, listeleme ve sorgulama sayfaları
- EF Core modelleri ve veritabanı geçişleri
- Silme ve iptal işlemleri için kullanıcıyı koruyan onay modalı entegrasyonu

## Ekran görüntüleri

### Randevu alma
![Randevu alma](docs/randevu-al.png)

### Onay (QR kodlu)
![Onay](docs/onay.png)

### Yönetim paneli
![Yönetim paneli](docs/yonetim.png)

### Takvim
![Takvim](docs/takvim.png)

### Mobil görünüm
![Mobil görünüm](docs/mobil.png)

### Silme onayı
![Silme onayı](docs/silme-modal.png)

## Kullandıklarım

- C# ve ASP.NET Core Razor Pages (.NET 10)
- Entity Framework Core ve SQLite
- Bootstrap 5
- QRCoder

## Çalıştırma

1. Projeyi klonlayıp Visual Studio ile açın.
2. Yönetici bilgilerini User Secrets ile tanımlayın (projeye sağ tık, "Kullanıcı Gizli Dizilerini Yönet"):

   ```json
   {
     "Admin": {
       "KullaniciAdi": "kullanici-adiniz",
       "Sifre": "kendi-sifreniz"
     }
   }
