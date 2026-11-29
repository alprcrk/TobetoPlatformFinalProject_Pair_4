# TobetoPlatformFinalProject_Pair_4

This is a Tobeto project for Tobeto .Net & React Bootcamp


## Contributors to this project:
- [Alper Çırak](https://github.com/alprcrk)
- [Cemal Sezer](https://github.com/cemalsezer)
- [Enes Samancıoğlu](https://github.com/enessamancioglu)
- [M. İlyas Tuman](https://github.com/mxyast)
- [Nisa Yavuz](https://github.com/nisayavuz)
- [Tolga Kayış](https://github.com/tolgakayis)
  

## Çalıştırma notları

- Veritabanı bağlantısı `WebApi/appsettings.Development.json` içindeki `ConnectionStrings:Tobeto` değeridir.
- Frontend'in adresi `Cors:AllowedOrigins` listesinde olmalıdır (varsayılan: `http://localhost:5173`).
- `api/Auths/login` ve `api/Auths/register` dışındaki tüm endpoint'ler geçerli bir JWT ister.
  Kullanıcı yalnızca kendi kullanıcı kaydını görüntüleyip güncelleyebilir; kullanıcı listesi yalnızca `admin` rolüne açıktır.
- Hatalar `ProblemDetails` formatında döner: iş kuralı (400), doğrulama (400, `errors` alanıyla), yetki (403), beklenmeyen hata (500, ayrıntı gizli).
- `Experience.BusinessEndDate` artık boş bırakılabilir (devam eden iş). Mevcut bir veritabanında bu kolonun `NULL` kabul etmesi gerekir.
- Üretim ortamında `TokenOptions:SecurityKey` değeri repodaki değerden farklı, gizli bir anahtarla (ortam değişkeni / user-secrets) değiştirilmelidir.
