# SoundWave

**SoundWave**, ASP.NET Core MVC arayüzü ve REST API üzerinde çalışan, abonelik paketlerine göre müzik erişimini JWT rol claim’leriyle denetleyen bir örnek platformdur. Kullanıcılar keşfet sayfasında tüm kataloğu görebilir; şarkıyı dinleme ve dinlenme sayısını artırma işlemleri ise paket seviyesine göre ayrıca doğrulanır.

## İçindekiler

- [Özellikler](#özellikler)
- [Ekran görüntüleri](#ekran-görüntüleri)
- [Görsel mimari](#görsel-mimari)
- [Abonelik ve erişim matrisi](#abonelik-ve-erişim-matrisi)
- [Teknolojiler ve katmanlar](#teknolojiler-ve-katmanlar)
- [Gereksinimler](#gereksinimler)
- [Kurulum ve çalıştırma](#kurulum-ve-çalıştırma)
- [Demo hesapları](#demo-hesapları)
- [API uçları](#api-uçları)
- [Veri modeli ve örnek veriler](#veri-modeli-ve-örnek-veriler)
- [Proje dizinleri](#proje-dizinleri)
- [Lisans notu](#lisans-notu)

## Özellikler

- Kayıt sırasında Free, Standard, Premium veya Diamond paketini seçme.
- ASP.NET Core Identity ile kullanıcı ve rol yönetimi.
- JWT içine kullanıcı kimliği, adı, e-posta ve rollerin eklenmesi.
- MVC tarafında JWT’nin `HttpOnly`, `Secure`, `SameSite=Strict` cookie’de tutulması; API çağrılarına Bearer token olarak eklenmesi.
- Rol tabanlı policy’lerle Free’den Diamond’a kademeli içerik erişimi.
- Arama, paket filtresi ve sayfalama içeren keşfet kataloğu.
- Yetkisiz içerikte yükseltme sayfası; API erişiminde ayrıca sunucu tarafı yetki kontrolü.
- Şarkı oynatımı, oynatma başladığında dinlenme sayacı güncellemesi ve yönetici paneli.
- İlk API başlangıcında migration’ların uygulanması ve örnek verilerin eklenmesi.

## Ekran görüntüleri

Görüntüler `docs/screenshots/` klasöründedir ve demo hesaplarıyla yerel ortamda alınmıştır.

### Kullanıcı tarafı

| Giriş | Kayıt (paket seçimi) |
|---|---|
| ![Giriş](docs/screenshots/kullanici-giris.png) | ![Kayıt](docs/screenshots/kullanici-kayit.png) |

**Keşfet** (Diamond hesabı): paket seviyesine göre gruplanmış katalog, arama ve paket rozetleri.

![Keşfet](docs/screenshots/kullanici-kesfet.png)

**Tüm şarkılar**: arama, paket filtresi ve sayfalama.

![Tüm şarkılar](docs/screenshots/kullanici-tum-sarkilar.png)

**Oynatıcı**: oynatma başlayınca dinlenme sayacı artar.

![Oynatıcı](docs/screenshots/kullanici-oynatici.png)

**Paket yükseltme sayfası** (Free hesabı yetkisiz içeriğe girince):

![Erişim engeli](docs/screenshots/kullanici-erisim-engeli.png)

### Yönetici paneli (`/Admin`)

| Genel bakış | Şarkılar |
|---|---|
| ![Admin genel bakış](docs/screenshots/admin-panel.png) | ![Admin şarkılar](docs/screenshots/admin-sarkilar.png) |

| Yeni şarkı formu | Kullanıcılar ve paket değiştirme |
|---|---|
| ![Şarkı formu](docs/screenshots/admin-sarki-formu.png) | ![Admin kullanıcılar](docs/screenshots/admin-kullanicilar.png) |

## Görsel mimari

Aşağıdaki Mermaid diyagramları kaynak kodla eşleşir; GitHub bunları görsel olarak işler.

### Katmanlar ve istek akışı

```mermaid
flowchart LR
    Browser[Tarayıcı / Razor MVC] -->|JWT HttpOnly cookie| WebUI[SoundWave.WebUI]
    WebUI -->|Bearer token ekleyen HttpClient| API[SoundWave.API]
    API --> Business[SoundWave.Business]
    Business --> Data[SoundWave.DataAccess / EF Core]
    Data --> DB[(SQL Server)]
    Shared[SoundWave.Shared<br/>roller, policy ve yardımcılar] -.-> WebUI
    Shared -.-> API
    Shared -.-> Business
    Entity[SoundWave.Entity<br/>Identity ve müzik modelleri] --> Data
    DTO[SoundWave.Dto<br/>API sözleşmeleri] -.-> WebUI
    DTO -.-> API
    DTO -.-> Business
```

### Kimlik doğrulama ve dinleme akışı

```mermaid
sequenceDiagram
    actor U as Kullanıcı
    participant W as WebUI
    participant A as API
    participant I as Identity / SQL Server
    U->>W: Giriş formu
    W->>A: POST /api/auth/login
    A->>I: E-posta ve parola doğrula, rolleri oku
    I-->>A: Kullanıcı + paket rolü
    A-->>W: İmzalı JWT
    W-->>U: JWT HttpOnly cookie’ye yazılır
    U->>W: Bir şarkıyı dinle
    W->>A: Cookie token’ı Bearer olarak ilet
    A->>A: JWT doğrula ve RequiredLevel policy’sini denetle
    alt Paket erişebilir
        A-->>W: Şarkı ve AudioUrl
        W-->>U: Oynatıcıyı göster
        U->>W: Oynatmayı başlat
        W->>A: POST /api/songs/{id}/play
        A->>A: Yetkiyi tekrar denetle, PlayCount artır
    else Paket yetersiz
        A-->>W: 403 Forbidden
        W-->>U: Paket yükseltme sayfası
    end
```

## Abonelik ve erişim matrisi

Üst paketler kendilerinden düşük seviyedeki içeriklere de erişebilir.

| Paket / JWT rolü | Seviye 1 · Free | Seviye 2 · Standard | Seviye 3 · Premium | Seviye 4 · Diamond |
|---|:---:|:---:|:---:|:---:|
| **Free** | ✓ | — | — | — |
| **Standard** | ✓ | ✓ | — | — |
| **Premium** | ✓ | ✓ | ✓ | — |
| **Diamond** | ✓ | ✓ | ✓ | ✓ |

`SubscriptionLevel` enum değerleri sırasıyla `Free = 1`, `Standard = 2`, `Premium = 3`, `Diamond = 4` şeklindedir. Ortak policy’ler `SoundWave.Shared.Authorization.SubscriptionPolicies` üzerinden tanımlanır. API, şarkı ayrıntısını ve oynatma sayacı isteğini karşılamadan önce kullanıcının paketini kontrol eder.

## Teknolojiler ve katmanlar

- **Platform:** .NET 9 / ASP.NET Core MVC ve Web API
- **Arayüz:** Razor Views, Bootstrap 5, jQuery doğrulama kütüphaneleri ve Fetch API tabanlı oynatıcı
- **Kimlik:** ASP.NET Core Identity ve JWT Bearer
- **Veri:** Microsoft SQL Server, Entity Framework Core Code-First ve migration’lar
- **Eşleme:** Mapster
- **API keşfi:** Geliştirme ortamında OpenAPI belgesi (`/openapi/v1.json`)

Solution yedi projeden oluşur: `Shared`, `Entity`, `Dto`, `DataAccess`, `Business`, `API` ve `WebUI`. WebUI veritabanına doğrudan bağlanmaz; API ile yapılandırılmış `HttpClient` üzerinden konuşur.

## Gereksinimler

- .NET 9 SDK
- SQL Server veya Windows LocalDB
- HTTPS geliştirme sertifikası (`dotnet dev-certs https --trust`)

Varsayılan bağlantı dizesi `SoundWave.API/appsettings.json` içinde LocalDB’de `SoundWaveCaseDb` veritabanını hedefler. SQL Server kurulumuna göre `SoundWaveConnection` değerini güncelleyin.

## Kurulum ve çalıştırma

1. Depoyu klonlayın ve çözüm köküne geçin:

   ```powershell
   git clone <repository-url>
   cd SoundWave
   dotnet restore SoundWave.sln
   ```

2. API ve WebUI için aynı, en az 32 karakterlik JWT imza anahtarını User Secrets’a kaydedin. İki projede ayrı ayrı aynı değeri kullanın:

   ```powershell
   $jwtKey = "Yerel geliştirme için en az 32 karakterli bir anahtar"
   dotnet user-secrets set "Jwt:Key" $jwtKey --project SoundWave.API
   dotnet user-secrets set "Jwt:Key" $jwtKey --project SoundWave.WebUI
   ```

   `Jwt:Issuer` ve `Jwt:Audience` değerleri API ve WebUI yapılandırmalarında sırasıyla `SoundWave.API` ve `SoundWave.WebUI` olarak eşleşmelidir. İmza anahtarını kaynak koda veya paylaşılan `appsettings` dosyasına koymayın.

3. API’yi bir terminalde başlatın:

   ```powershell
   dotnet run --project SoundWave.API --launch-profile https
   ```

   API adresi `https://localhost:7185` olur. API başlangıç sırasında bekleyen migration’ları uygular, demo kullanıcılarını ve katalog verisini ekler.

4. WebUI’yi ikinci terminalde başlatın:

   ```powershell
   dotnet run --project SoundWave.WebUI --launch-profile https
   ```

   Arayüz `https://localhost:7091` adresinde açılır. WebUI’nin `ApiBaseUrl` değeri varsayılan olarak `https://localhost:7185/` adresini kullanır.

> Geliştirme dışı dağıtımlarda otomatik migration/seed akışını ve demo parolalarını üretim için kullanmayın. Üretim sırlarını güvenli bir secret store’dan sağlayın.

## Demo hesapları

Seeder dört abonelik rolü için birer hesap ve ayrıca yönetici hesabı oluşturur. Yerel demo parolası hepsi için `SoundWave1!` değeridir.

| Kullanıcı adı | E-posta | Paket / rol |
|---|---|---|
| `free` | `free@soundwave.com` | Free |
| `standard` | `standard@soundwave.com` | Standard |
| `premium` | `premium@soundwave.com` | Premium |
| `diamond` | `diamond@soundwave.com` | Diamond |
| `admin` | `admin@soundwave.com` | Admin + Diamond |

Bu kimlik bilgileri yalnızca yerel örnek veriler içindir. Seeder her açılışta mevcut kayıtları kontrol ederek eksik rol/kullanıcıları tamamlar; katalogda sanatçı kaydı varsa müzik kataloğunu yeniden eklemez.

## API uçları

| Metot | Yol | Açıklama |
|---|---|---|
| `POST` | `/api/auth/register` | Kullanıcı kaydı ve seçilen paket rolünün atanması |
| `POST` | `/api/auth/login` | JWT üretimi |
| `GET` | `/api/songs?search=&level=&page=&pageSize=` | Giriş yapmış kullanıcılar için filtrelenebilir katalog |
| `GET` | `/api/songs/{id}` | Şarkı ayrıntısı; paket seviyesi API’de doğrulanır |
| `POST` | `/api/songs/{id}/play` | Paketi doğrular ve oynatma sayısını artırır |
| `GET` | `/api/admin/stats` | Yönetici özeti |
| `GET` | `/api/admin/users` | Yönetici kullanıcı listesi |
| `PUT` | `/api/admin/users/{id}/package` | Kullanıcı paketini değiştirir; yeni rol sonraki girişte token’a yansır |
| `GET/POST/PUT/DELETE` | `/api/admin/songs` | Yönetici şarkı listeleme ve kataloğu yönetme uçları |

API OpenAPI belgesi geliştirme ortamında `/openapi/v1.json` yolunda sunulur. MVC arayüzünde `/Auth/AccessDenied` yetkisiz içerik mesajını, `/Admin` ise yönetici panelini açar (yönetici panelinin kod rehberi için bkz. [ADMIN_PANEL_REHBERI.md](ADMIN_PANEL_REHBERI.md)).

## Veri modeli ve örnek veriler

- **Artist:** sanatçı adı, görsel URL’si ve biyografi.
- **Album:** başlık, kapak URL’si, yayın yılı ve sanatçı ilişkisi.
- **Song:** başlık, süre, ses URL’si, oynatma sayısı, gerekli abonelik seviyesi ve albüm ilişkisi.
- **AppUser / AppRole:** tamsayı anahtarlı ASP.NET Core Identity kullanıcıları ve rolleri.

Örnek katalogda 4 sanatçı, 5 albüm ve toplam 58 şarkı seed edilir: Free 15, Standard 17, Premium 14 ve Diamond 12. Şarkı ve görsel kaynaklarının URL’leri haricî servislerdedir; bu kaynaklara erişim ağ bağlantısına bağlıdır.

## Proje dizinleri

```text
SoundWave.API/         REST uçları, JWT doğrulama ve API başlangıcı
SoundWave.Business/    Kimlik doğrulama, token, katalog ve yönetici servisleri
SoundWave.DataAccess/  EF Core DbContext, SQL Server, migration ve seed
SoundWave.Dto/         API istek/yanıt modelleri
SoundWave.Entity/      Identity ve müzik alan modelleri
SoundWave.Shared/      Paket enum’u, policy’ler ve claim yardımcıları
SoundWave.WebUI/       MVC controller’ları, Razor görünümleri, ViewComponent’ler ve Admin area
docs/screenshots/      README ekran görüntüleri
```

## Lisans notu

Seeder yorumlarında kullanılan örnek seslerin Creative Commons kaynakları belirtilmiştir: Kevin MacLeod (CC BY 4.0), Lee Rosevere (CC BY 4.0), Komiku (CC0) ve Chris Zabriskie (CC BY 3.0). Bu depo için ayrıca bir açık kaynak lisansı dosyası tanımlanmamıştır. Dağıtım öncesinde medya atıflarını kaynakların güncel koşullarına göre doğrulayın.
