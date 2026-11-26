# SoundWave: Yapılacaklar

Durum: 26.11.2026, `Add project files.` commit'ine göre.

## Tamamlananlar

- [x] Solution ve 7 proje (Shared, Entity, Dto, DataAccess, Business, API, WebUI), paketler ve referanslar
- [x] Entity'ler: Artist, Album, Song, AppUser, AppRole
- [x] `SubscriptionLevel` enum ve `GetDisplayName` uzantısı
- [x] `AppDbContext`, `AddDataAccess`, `InitialCreate` migration, veritabanı
- [x] DTO'lar: Login, Register, TokenResponse, SongList, SongPlay
- [x] Seed kodu: 4 rol, 4 kullanıcı, her seviyeden 3 şarkı
- [x] Git deposu

## 1. Seed ve veri

- [ ] Eski demo veriyi sil: `DELETE FROM Artists WHERE Name = N'Demo Sanatçı';`
- [ ] API'yi çalıştır, 12 gerçek parçanın eklendiğini kontrol et
- [ ] `SongPlayDto`'ya `RequiredLevel` ekle

## 2. Business

- [ ] `DependencyInjection.cs` içinde `AddBusiness`
- [ ] JWT ayarları: Issuer, Audience, süre `appsettings.json`'da; gizli anahtar User Secrets'ta
- [ ] `TokenService` (`JwtSecurityTokenHandler`): `NameIdentifier`, `Name`, `Email`, `Role` claim'leri
- [ ] `AuthService`: kayıt (seçilen paketin rolünü ata) ve giriş
- [ ] `SongService`: liste (`ProjectToType`), çalma, `PlayCount` artırma

## 3. API

- [ ] `AddJwtBearer` ve `UseAuthentication()` (`UseAuthorization()`'dan önce)
- [ ] Policy'ler: `CanListenStandard`, `CanListenPremium`, `CanListenDiamond`
- [ ] `AuthController`: register, login
- [ ] `SongsController`: liste ve çalma
- [ ] Çalma action'ında `song.RequiredLevel` kontrolü, yetki yoksa 403
- [ ] `AudioUrl` yalnızca yetki kontrolünden sonra dönsün
- [ ] Postman testi: 4 kullanıcıyla token ve erişim

## 4. WebUI: altyapı

- [ ] Typed `HttpClient` servisleri (WebUI veritabanına erişmez)
- [ ] JWT'yi HttpOnly cookie'de (`access_token`) sakla
- [ ] `AddJwtBearer`: `OnMessageReceived` ile token'ı cookie'den oku
- [ ] `OnChallenge` → `/Auth/Login`, `OnForbidden` → `/Auth/AccessDenied`
- [ ] `TokenHandler : DelegatingHandler` ile API isteklerine Bearer ekle
- [ ] API'den gelen 401 ve 403 yanıtlarını ele al

## 5. WebUI: sayfalar

- [ ] `/Auth/Login`, `/Auth/Register` (paket seçimi), çıkış
- [ ] Keşfet sayfası: tüm şarkılar ve seviye rozetleri
- [ ] Yetkiye göre "Çal" veya "Kilidi Aç" butonu
- [ ] Müzik çalar (Fetch API veya jQuery)
- [ ] `/Auth/AccessDenied` sayfası; URL'den yetkisiz erişim buraya düşsün (örn. `/Song/ListenHiFi/12`)
- [ ] Paket yükseltme sayfası (rol değişince yeni token üret)
- [ ] Navbar: kullanıcı adı ve paket rozeti (örn. "Diamond Üye")
- [ ] ViewComponent'ler: SongList, UserBadge, PopularSongs, Player
- [ ] Footer: "Kevin MacLeod (incompetech.com), CC BY 4.0"

## 6. Teslim öncesi

- [ ] Erişim matrisi testi: 4 kullanıcı × 4 seviye
- [ ] `README.md`: kurulum, test kullanıcıları, ekran görüntüleri
