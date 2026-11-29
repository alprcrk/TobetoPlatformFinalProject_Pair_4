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
- JWT imzalama anahtarı `appsettings.json` içinde tutulmaz. Geliştirmede `appsettings.Development.json`'daki anahtar kullanılır; üretimde `TokenOptions__SecurityKey` ortam değişkeni tanımlanmalıdır (yoksa uygulama açılışta anlaşılır bir hata verir).
- Kullanıcılar yalnızca kendi verileriyle çalışabilir: `userId` sorgu parametresi ve gövdedeki `UserId` alanı token'daki kullanıcıyla aynı olmalıdır (`UserOwnershipFilter`), güncellenen/silinen kaydın sahibi de servis katmanında doğrulanır (`OwnershipGuard`). Admin rolü muaftır.
- Şifre işlemleri: `PUT api/Users/ChangePassword` (mevcut şifreyle), `POST api/Auths/forgot-password` ve `POST api/Auths/reset-password` (e-postadaki tek kullanımlık, 1 saat geçerli kod).
  E-posta için `MailSettings` doldurulmalıdır; `Host` boşsa sıfırlama bağlantısı konsola yazılır.
- Profil verileri için kullanıcıya özel listeler: `Certificates`, `ForeignLanguage`, `SocialMedia`, `Experience`, `Education` ve `UserSkills` altında `GetListByUserId`.
- `SocialMediaAccounts` tablosuna `UserId` kolonu eklendi (sosyal medya hesapları artık kullanıcıya bağlı).
