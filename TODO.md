# SoundWave: Yapılacaklar

Durum: 28.11.2026. Çekirdek özellikler, WebUI ve yönetici paneli tamamlandı; kalanlar teslim öncesi kontrollerdir.

## Tamamlananlar

- [x] Solution ve 7 proje (Shared, Entity, Dto, DataAccess, Business, API, WebUI), paketler ve referanslar
- [x] Entity'ler, `SubscriptionLevel` enum'u, `AppDbContext`, migration ve veritabanı
- [x] Seed: 4 sanatçı, 5 albüm, 58 şarkı; Free/Standard/Premium/Diamond ve admin hesapları
- [x] DTO'lar (Auth, Songs, Admin, `PagedResult`); `SongPlayDto`'da `RequiredLevel`
- [x] Business: `AddBusiness`, `TokenService`, `AuthService`, `SongService`, `AdminService`, Mapster eşlemeleri
- [x] API: JWT Bearer, paket policy'leri, Auth/Songs/Admin controller'ları, çalma için 403 kontrolü
- [x] WebUI altyapı: typed `HttpClient`, HttpOnly JWT cookie, `TokenHandler`, 401/403 yönlendirmeleri
- [x] WebUI sayfalar: giriş, kayıt (paket seçimi), keşfet, tüm şarkılar (arama, filtre, sayfalama), oynatıcı, erişim engeli/yükseltme sayfası
- [x] Navbar kullanıcı adı ve paket rozeti, footer lisans notu
- [x] ViewComponent'ler: Pager, TierLadder, TrackRow, UserBadge
- [x] Admin area: genel bakış, şarkı CRUD (arama ve sayfalama), kullanıcı paket değiştirme; AdminSidebar, StatCard, AlbumSelect ViewComponent'leri
- [x] `README.md`: kurulum, demo hesapları, API uçları, ekran görüntüleri

## Teslim öncesi

- [ ] Erişim matrisi testi: 4 kullanıcı × 4 seviye (WebUI ve API'den, 403 beklenen hücreler dahil)
- [ ] Postman/`.http` ile API testi: login, liste, çalma, admin uçları
- [ ] Müzik çalar ve dinlenme sayacının tarayıcıda son kontrolü
- [ ] Paket yükseltme sonrası yeni token'ın üretildiğini doğrula (şu an yeni rol sonraki girişte yansıyor)
- [ ] Admin paneli yetki testi: Admin olmayan kullanıcı `/Admin` ve `/api/admin/*` için engellenmeli

## İsteğe bağlı

- [ ] `PopularSongs` ViewComponent'i ve `Player` ViewComponent'i (oynatıcı şu an `Song/Listen` görünümünde)
- [ ] Birim/entegrasyon testi projesi
- [ ] Depoya lisans dosyası ekle
