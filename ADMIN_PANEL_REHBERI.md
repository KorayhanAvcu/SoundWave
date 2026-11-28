# Admin Paneli: adım adım kod

Bu rehberdeki kodu ben önce ayrı bir kopyada yazdım, derledim (0 hata) ve tarayıcıda denedim. Senin projene henüz **eklemedim**.
Sırayla ekle: her adımdan sonra `dotnet build` ile derlemeyi kontrol edebilirsin.

**Giriş:** `admin@soundwave.com` / `SoundWave1!` → sağ üstte **Admin paneli** linki → `/Admin`

**Klasör yapısı (WebUI):**

```
SoundWave.WebUI/
└── Areas/
    └── Admin/
        ├── Controllers/        AdminControllerBase, Dashboard, Songs, Users
        ├── ViewComponents/     AdminSidebar, StatCard, AlbumSelect
        └── Views/
            ├── _ViewImports.cshtml
            ├── _ViewStart.cshtml
            ├── Shared/
            │   ├── _AdminLayout.cshtml
            │   └── Components/ AdminSidebar/ StatCard/ AlbumSelect/  (her birinde Default.cshtml)
            ├── Dashboard/Index.cshtml
            ├── Songs/Index.cshtml, Form.cshtml
            └── Users/Index.cshtml
```


## 1. Shared: Admin rolü ve çoklu rol desteği

Admin kullanıcının iki rolü olacak: `Admin` ve `Diamond`. Eski `GetSubscriptionLevel` sadece İLK role bakıyordu. İlk rol `Admin` gelirse paket `null` olur ve admin hiçbir şarkıyı dinleyemezdi. Artık tüm rollere bakıp en yüksek paketi alıyoruz.

#### `SoundWave.Shared/Authorization/AppRoles.cs` (yeni dosya)

```csharp
namespace SoundWave.Shared.Authorization;

// Paket rolleri (Free, Standard...) dışındaki roller
public static class AppRoles
{
    public const string Admin = "Admin";
}
```

#### `SoundWave.Shared/Extensions/ClaimsPrincipalExtensions.cs` (değişiklik)

`-` ile başlayan satırı sil, `+` ile başlayan satırı ekle.

```diff
@@ -1,3 +1,4 @@
 using System.Security.Claims;
+using SoundWave.Shared.Authorization;
 using SoundWave.Shared.Enums;
 
@@ -6,12 +7,21 @@
 public static class ClaimsPrincipalExtensions
 {
+    // Kullanıcının birden fazla rolü olabilir (örn. "Admin" + "Diamond").
+    // Bu yüzden ilk role değil, TÜM rollere bakıp en yüksek paketi alıyoruz.
     public static SubscriptionLevel? GetSubscriptionLevel(this ClaimsPrincipal user)
     {
-        var role = user.FindFirst(ClaimTypes.Role)?.Value;
+        SubscriptionLevel? highest = null;
 
-        if (Enum.TryParse<SubscriptionLevel>(role, out var level))
-            return level;
+        foreach (var claim in user.FindAll(ClaimTypes.Role))
+        {
+            // "Admin" bir paket değil, TryParse false döner ve atlanır
+            if (!Enum.TryParse<SubscriptionLevel>(claim.Value, out var level))
+                continue;
 
-        return null;
+            if (highest is null || level > highest)
+                highest = level;
+        }
+
+        return highest;
     }
 
@@ -20,3 +30,5 @@
         return user.GetSubscriptionLevel() >= required;
     }
+
+    public static bool IsAdmin(this ClaimsPrincipal user) => user.IsInRole(AppRoles.Admin);
 }
```


## 2. Token: tüm roller token'a yazılsın

Eskiden token'a tek rol yazıyorduk. Artık her rol için ayrı bir claim yazılıyor.

#### `SoundWave.Business/Services/TokenServices/ITokenService.cs` (değişiklik)

`-` ile başlayan satırı sil, `+` ile başlayan satırı ekle.

```diff
@@ -6,5 +6,5 @@
     public interface ITokenService
     {
-        TokenResponseDto CreateToken(AppUser user, string role);
+        TokenResponseDto CreateToken(AppUser user, IEnumerable<string> roles);
     }
 }
```

#### `SoundWave.Business/Services/TokenServices/TokenService.cs` (değişiklik)

`-` ile başlayan satırı sil, `+` ile başlayan satırı ekle.

```diff
@@ -19,5 +19,5 @@
         private readonly JwtSettings _settings = options.Value;
 
-        public TokenResponseDto CreateToken(AppUser user, string role)
+        public TokenResponseDto CreateToken(AppUser user, IEnumerable<string> roles)
         {
             // 1. Token'ın içine yazılacak bilgiler
@@ -26,7 +26,9 @@
                 new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                 new(ClaimTypes.Name, user.UserName!),
-                new(ClaimTypes.Email, user.Email!),
-                new(ClaimTypes.Role, role)
+                new(ClaimTypes.Email, user.Email!)
             ];
+
+            // Her rol için ayrı bir claim (örn. Admin + Diamond)
+            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
 
             // 2. Gizli anahtarla imza bilgisi
```

#### `SoundWave.Business/Services/AuthServices/AuthService.cs` (değişiklik)

`-` ile başlayan satırı sil, `+` ile başlayan satırı ekle.

```diff
@@ -21,10 +21,11 @@
             return null;
 
-        // 3. Kullanıcının rolü (paketi) ne?
+        // 3. Kullanıcının rolleri (paketi + varsa Admin)
         var roles = await userManager.GetRolesAsync(user);
-        var role = roles.FirstOrDefault() ?? nameof(SubscriptionLevel.Free);
+        if (roles.Count == 0)
+            roles = [nameof(SubscriptionLevel.Free)];
 
         // 4. Bilekliği üret ve ver
-        return tokenService.CreateToken(user, role);
+        return tokenService.CreateToken(user, roles);
     }
 
```


## 3. Seed: admin kullanıcısı

`admin@soundwave.com` / `SoundWave1!` adresiyle giriş yapılır. Rolleri `Admin` ve `Diamond`. Seeder zaten var olanı atladığı için mevcut verine dokunmaz.

#### `SoundWave.DataAccess/Seed/DataSeeder.cs` (değişiklik)

`-` ile başlayan satırı sil, `+` ile başlayan satırı ekle.

```diff
@@ -4,4 +4,5 @@
 using SoundWave.DataAccess.Context;
 using SoundWave.Entity.Entities;
+using SoundWave.Shared.Authorization;
 using SoundWave.Shared.Enums;
 
@@ -32,4 +33,5 @@
 
         await SeedRolesAndUsersAsync(roleManager, userManager);
+        await SeedAdminAsync(roleManager, userManager);
         await SeedMusicAsync(context);
     }
@@ -58,4 +60,28 @@
             if (!await userManager.IsInRoleAsync(user, roleName))
                 EnsureSucceeded(await userManager.AddToRoleAsync(user, roleName));
+        }
+    }
+
+    // Admin: admin@soundwave.com → "Admin" + "Diamond" rolleri
+    // (Diamond: admin paneli dışında tüm şarkıları da dinleyebilsin)
+    private static async Task SeedAdminAsync(
+        RoleManager<AppRole> roleManager, UserManager<AppUser> userManager)
+    {
+        if (!await roleManager.RoleExistsAsync(AppRoles.Admin))
+            EnsureSucceeded(await roleManager.CreateAsync(new AppRole { Name = AppRoles.Admin }));
+
+        const string email = "admin@soundwave.com";
+        var admin = await userManager.FindByEmailAsync(email);
+
+        if (admin is null)
+        {
+            admin = new AppUser { UserName = "admin", Email = email };
+            EnsureSucceeded(await userManager.CreateAsync(admin, TestPassword));
+        }
+
+        foreach (var role in new[] { AppRoles.Admin, nameof(SubscriptionLevel.Diamond) })
+        {
+            if (!await userManager.IsInRoleAsync(admin, role))
+                EnsureSucceeded(await userManager.AddToRoleAsync(admin, role));
         }
     }
```


## 4. DTO'lar

Admin paneli için hepsi tek dosyada.

#### `SoundWave.Dto/Admin/AdminDtos.cs` (yeni dosya)

```csharp
using System.ComponentModel.DataAnnotations;
using SoundWave.Dto.Songs;
using SoundWave.Shared.Enums;

namespace SoundWave.Dto.Admin;

// Dashboard'daki sayılar
public class AdminStatsDto
{
    public int SongCount { get; set; }
    public int UserCount { get; set; }
    public int TotalPlays { get; set; }
    public Dictionary<SubscriptionLevel, int> SongsPerLevel { get; set; } = [];
    public Dictionary<SubscriptionLevel, int> UsersPerLevel { get; set; } = [];
    public List<SongListDto> TopSongs { get; set; } = [];
}

// Şarkı ekleme / düzenleme formu (hem API hem WebUI aynı sınıfı kullanır)
public class SongSaveDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Şarkı adı zorunlu.")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ses dosyası linki zorunlu.")]
    [Url(ErrorMessage = "Geçerli bir link gir.")]
    public string AudioUrl { get; set; } = string.Empty;

    [Range(1, 3600, ErrorMessage = "Süre 1 ile 3600 saniye arasında olmalı.")]
    public int DurationSeconds { get; set; }

    public SubscriptionLevel RequiredLevel { get; set; } = SubscriptionLevel.Free;

    [Range(1, int.MaxValue, ErrorMessage = "Bir albüm seç.")]
    public int AlbumId { get; set; }
}

// Albüm seçim listesi için
public class AlbumOptionDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ArtistName { get; set; } = string.Empty;
}

// Kullanıcı listesi
public class AdminUserDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public SubscriptionLevel? Package { get; set; }
    public bool IsAdmin { get; set; }
}

public class ChangePackageDto
{
    public SubscriptionLevel Package { get; set; }
}
```


## 5. Business: AdminService

Dashboard istatistiklerini, şarkı ekle/düzenle/sil işlemlerini, albüm listesini, kullanıcı listesini ve paket değiştirmeyi içerir.

#### `SoundWave.Business/Services/AdminServices/IAdminService.cs` (yeni dosya)

```csharp
using SoundWave.Dto.Admin;

namespace SoundWave.Business.Services.AdminServices;

public interface IAdminService
{
    Task<AdminStatsDto> GetStatsAsync();

    // Şarkılar (liste için ISongService.GetPagedAsync kullanılır)
    Task<SongSaveDto?> GetSongAsync(int id);
    Task<int> CreateSongAsync(SongSaveDto dto);
    Task<bool> UpdateSongAsync(int id, SongSaveDto dto);
    Task<bool> DeleteSongAsync(int id);
    Task<List<AlbumOptionDto>> GetAlbumsAsync();
    Task<bool> AlbumExistsAsync(int albumId);

    // Kullanıcılar
    Task<List<AdminUserDto>> GetUsersAsync();
    Task<bool> ChangePackageAsync(int userId, ChangePackageDto dto);
}
```

#### `SoundWave.Business/Services/AdminServices/AdminService.cs` (yeni dosya)

```csharp
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SoundWave.DataAccess.Context;
using SoundWave.Dto.Admin;
using SoundWave.Dto.Songs;
using SoundWave.Entity.Entities;
using SoundWave.Shared.Authorization;
using SoundWave.Shared.Enums;

namespace SoundWave.Business.Services.AdminServices;

public class AdminService(AppDbContext context, UserManager<AppUser> userManager) : IAdminService
{
    // ---------- Dashboard ----------

    public async Task<AdminStatsDto> GetStatsAsync()
    {
        var songsPerLevel = await context.Songs
            .GroupBy(s => s.RequiredLevel)
            .Select(g => new { Level = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Level, x => x.Count);

        // Rol adına göre kullanıcı sayısı ("Admin" dahil, paket olmayanları sonra atıyoruz)
        var usersPerRole = await context.UserRoles
            .Join(context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name!)
            .GroupBy(name => name)
            .Select(g => new { Role = g.Key, Count = g.Count() })
            .ToListAsync();

        var usersPerLevel = usersPerRole
            .Where(x => Enum.TryParse<SubscriptionLevel>(x.Role, out _))
            .ToDictionary(x => Enum.Parse<SubscriptionLevel>(x.Role), x => x.Count);

        return new AdminStatsDto
        {
            SongCount = await context.Songs.CountAsync(),
            UserCount = await context.Users.CountAsync(),
            TotalPlays = await context.Songs.SumAsync(s => s.PlayCount),
            SongsPerLevel = songsPerLevel,
            UsersPerLevel = usersPerLevel,
            TopSongs = await context.Songs
                .AsNoTracking()
                .Where(s => s.PlayCount > 0)
                .OrderByDescending(s => s.PlayCount)
                .Take(5)
                .ProjectToType<SongListDto>()
                .ToListAsync()
        };
    }

    // ---------- Şarkılar ----------

    public async Task<SongSaveDto?> GetSongAsync(int id)
    {
        var song = await context.Songs.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        if (song is null)
            return null;

        return new SongSaveDto
        {
            Id = song.Id,
            Title = song.Title,
            AudioUrl = song.AudioUrl,
            DurationSeconds = (int)song.Duration.TotalSeconds,
            RequiredLevel = song.RequiredLevel,
            AlbumId = song.AlbumId
        };
    }

    public async Task<int> CreateSongAsync(SongSaveDto dto)
    {
        var song = new Song();
        Apply(dto, song);

        context.Songs.Add(song);
        await context.SaveChangesAsync();
        return song.Id;
    }

    public async Task<bool> UpdateSongAsync(int id, SongSaveDto dto)
    {
        var song = await context.Songs.FindAsync(id);
        if (song is null)
            return false;

        Apply(dto, song);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteSongAsync(int id)
    {
        var deleted = await context.Songs.Where(s => s.Id == id).ExecuteDeleteAsync();
        return deleted > 0;
    }

    public Task<List<AlbumOptionDto>> GetAlbumsAsync()
    {
        return context.Albums
            .AsNoTracking()
            .OrderBy(a => a.Artist.Name).ThenBy(a => a.Title)
            .Select(a => new AlbumOptionDto { Id = a.Id, Title = a.Title, ArtistName = a.Artist.Name })
            .ToListAsync();
    }

    public Task<bool> AlbumExistsAsync(int albumId) =>
        context.Albums.AnyAsync(a => a.Id == albumId);

    // Formdan gelen değerleri entity'ye yaz (PlayCount'a dokunmuyoruz)
    private static void Apply(SongSaveDto dto, Song song)
    {
        song.Title = dto.Title.Trim();
        song.AudioUrl = dto.AudioUrl.Trim();
        song.Duration = TimeSpan.FromSeconds(dto.DurationSeconds);
        song.RequiredLevel = dto.RequiredLevel;
        song.AlbumId = dto.AlbumId;
    }

    // ---------- Kullanıcılar ----------

    public async Task<List<AdminUserDto>> GetUsersAsync()
    {
        // Her kullanıcı + rol adları tek sorguda
        var users = await context.Users
            .AsNoTracking()
            .OrderBy(u => u.Id)
            .Select(u => new
            {
                u.Id,
                u.UserName,
                u.Email,
                Roles = context.UserRoles
                    .Where(ur => ur.UserId == u.Id)
                    .Join(context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name!)
                    .ToList()
            })
            .ToListAsync();

        return users.Select(u => new AdminUserDto
        {
            Id = u.Id,
            UserName = u.UserName ?? string.Empty,
            Email = u.Email ?? string.Empty,
            IsAdmin = u.Roles.Contains(AppRoles.Admin),
            Package = u.Roles
                .Where(r => Enum.TryParse<SubscriptionLevel>(r, out _))
                .Select(Enum.Parse<SubscriptionLevel>)
                .Cast<SubscriptionLevel?>()
                .Max()
        }).ToList();
    }

    public async Task<bool> ChangePackageAsync(int userId, ChangePackageDto dto)
    {
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return false;

        // 1. Eski paket rollerini kaldır ("Admin" rolüne dokunma)
        var packageRoles = Enum.GetNames<SubscriptionLevel>();
        var currentPackages = (await userManager.GetRolesAsync(user))
            .Where(packageRoles.Contains)
            .ToList();

        var removed = await userManager.RemoveFromRolesAsync(user, currentPackages);
        if (!removed.Succeeded)
            return false;

        // 2. Yeni paketi ekle
        var added = await userManager.AddToRoleAsync(user, dto.Package.ToString());
        return added.Succeeded;
    }
}
```

#### `SoundWave.Business/DependencyInjection.cs` (değişiklik)

`-` ile başlayan satırı sil, `+` ile başlayan satırı ekle.

```diff
@@ -1,3 +1,4 @@
 using Microsoft.Extensions.DependencyInjection;
+using SoundWave.Business.Services.AdminServices;
 using SoundWave.Business.Services.AuthServices;
 using SoundWave.Business.Services.SongServices;
@@ -13,4 +14,5 @@
         services.AddScoped<IAuthService, AuthService>();
         services.AddScoped<ISongService, SongService>();
+        services.AddScoped<IAdminService, AdminService>();
 
         return services;
```


## 6. API: AdminController

`[Authorize(Roles = "Admin")]`: admin olmayan bir token 403 alır. Şarkı listesi için kullanıcı tarafındaki `GetPagedAsync` aynen kullanılıyor.

#### `SoundWave.API/Controllers/AdminController.cs` (yeni dosya)

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoundWave.Business.Services.AdminServices;
using SoundWave.Business.Services.SongServices;
using SoundWave.Dto.Admin;
using SoundWave.Dto.Songs;
using SoundWave.Shared.Authorization;

namespace SoundWave.API.Controllers;

// Sadece "Admin" rolü olan token'lar girebilir. Diğerleri 403 alır.
[ApiController]
[Route("api/admin")]
[Authorize(Roles = AppRoles.Admin)]
public class AdminController(IAdminService adminService, ISongService songService) : ControllerBase
{
    [HttpGet("stats")]
    public async Task<IActionResult> Stats() => Ok(await adminService.GetStatsAsync());

    // ---------- Şarkılar ----------

    // Liste: kullanıcı tarafındaki sayfalı arama aynen kullanılır
    [HttpGet("songs")]
    public async Task<IActionResult> Songs([FromQuery] SongQueryDto query) =>
        Ok(await songService.GetPagedAsync(query));

    [HttpGet("songs/{id:int}")]
    public async Task<IActionResult> GetSong(int id)
    {
        var song = await adminService.GetSongAsync(id);
        return song is null ? NotFound() : Ok(song);
    }

    [HttpPost("songs")]
    public async Task<IActionResult> CreateSong(SongSaveDto dto)
    {
        if (!await adminService.AlbumExistsAsync(dto.AlbumId))
            return AlbumNotFound();

        var id = await adminService.CreateSongAsync(dto);
        return CreatedAtAction(nameof(GetSong), new { id }, new { id });
    }

    [HttpPut("songs/{id:int}")]
    public async Task<IActionResult> UpdateSong(int id, SongSaveDto dto)
    {
        if (!await adminService.AlbumExistsAsync(dto.AlbumId))
            return AlbumNotFound();

        return await adminService.UpdateSongAsync(id, dto) ? NoContent() : NotFound();
    }

    [HttpDelete("songs/{id:int}")]
    public async Task<IActionResult> DeleteSong(int id) =>
        await adminService.DeleteSongAsync(id) ? NoContent() : NotFound();

    [HttpGet("albums")]
    public async Task<IActionResult> Albums() => Ok(await adminService.GetAlbumsAsync());

    // ---------- Kullanıcılar ----------

    [HttpGet("users")]
    public async Task<IActionResult> Users() => Ok(await adminService.GetUsersAsync());

    [HttpPut("users/{id:int}/package")]
    public async Task<IActionResult> ChangePackage(int id, ChangePackageDto dto) =>
        await adminService.ChangePackageAsync(id, dto) ? NoContent() : NotFound();

    private IActionResult AlbumNotFound()
    {
        ModelState.AddModelError(nameof(SongSaveDto.AlbumId), "Seçilen albüm bulunamadı.");
        return ValidationProblem(ModelState);
    }
}
```


## 7. WebUI: Program.cs (area route + 403 yönlendirme)

Area route'u **default route'tan önce** olmalı.

#### `SoundWave.WebUI/Program.cs` (değişiklik)

`-` ile başlayan satırı sil, `+` ile başlayan satırı ekle.

```diff
@@ -55,8 +55,10 @@
             },
 
-            // 403: paket yetersiz → Paket yükselt sayfasına
+            // 403: admin olmayan /Admin'e girerse ana sayfaya,
+            //      paketi yetmeyen şarkıya girerse Paket yükselt sayfasına
             OnForbidden = context =>
             {
-                context.Response.Redirect("/Auth/AccessDenied");
+                var target = context.Request.Path.StartsWithSegments("/Admin") ? "/" : "/Auth/AccessDenied";
+                context.Response.Redirect(target);
                 return Task.CompletedTask;
             }
@@ -91,4 +93,10 @@
 app.MapStaticAssets();
 
+// Area route'u default'tan ÖNCE olmalı: /Admin/Songs/Edit/5
+app.MapControllerRoute(
+    name: "areas",
+    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}")
+    .WithStaticAssets();
+
 app.MapControllerRoute(
     name: "default",
```


## 8. WebUI: navbar'a "Admin paneli" linki

Link sadece admin kullanıcılara görünür.

#### `SoundWave.WebUI/Models/UserBadgeViewModel.cs` (değişiklik)

`-` ile başlayan satırı sil, `+` ile başlayan satırı ekle.

```diff
@@ -8,4 +8,5 @@
         public string UserName { get; set; } = string.Empty;
         public SubscriptionLevel? Level { get; set; }
+        public bool IsAdmin { get; set; }
     }
 }
```

#### `SoundWave.WebUI/ViewComponents/UserBadgeViewComponent.cs` (değişiklik)

`-` ile başlayan satırı sil, `+` ile başlayan satırı ekle.

```diff
@@ -16,5 +16,6 @@
             IsAuthenticated = user.Identity?.IsAuthenticated == true,
             UserName = user.Identity?.Name ?? string.Empty,
-            Level = user.GetSubscriptionLevel()
+            Level = user.GetSubscriptionLevel(),
+            IsAdmin = user.IsAdmin()
         };
 
```

#### `SoundWave.WebUI/Views/Shared/Components/UserBadge/Default.cshtml` (değişiklik)

`-` ile başlayan satırı sil, `+` ile başlayan satırı ekle.

```diff
@@ -4,4 +4,8 @@
     @if (Model.IsAuthenticated)
     {
+        @if (Model.IsAdmin)
+        {
+            <a class="link-button" asp-area="Admin" asp-controller="Dashboard" asp-action="Index">Admin paneli</a>
+        }
         <span class="account-name">@Model.UserName</span>
         @if (Model.Level is not null)
```


## 9. Area: controller'lar

Önce klasör yapısını oluştur: `SoundWave.WebUI/Areas/Admin/` altına `Controllers`, `ViewComponents` ve `Views` klasörleri. Tüm admin controller'ları `AdminControllerBase`'den türer. `[Area]`, `[Authorize]` ve anti-forgery ayarları bir kere orada yazılır.

#### `SoundWave.WebUI/Areas/Admin/Controllers/AdminControllerBase.cs` (yeni dosya)

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoundWave.Shared.Authorization;
using SoundWave.WebUI.Helpers;

namespace SoundWave.WebUI.Areas.Admin.Controllers;

// Tüm admin controller'ları bundan türer:
// [Area] → URL /Admin/... olur, [Authorize] → sadece Admin rolü girer
[Area("Admin")]
[Authorize(Roles = AppRoles.Admin)]
[AutoValidateAntiforgeryToken]
public abstract class AdminControllerBase(IHttpClientFactory httpClientFactory) : Controller
{
    // Cookie'deki token'ı otomatik ekleyen API istemcisi
    protected HttpClient Api => httpClientFactory.CreateClient(AuthConstants.ApiClient);
}
```

#### `SoundWave.WebUI/Areas/Admin/Controllers/DashboardController.cs` (yeni dosya)

```csharp
using Microsoft.AspNetCore.Mvc;
using SoundWave.Dto.Admin;

namespace SoundWave.WebUI.Areas.Admin.Controllers;

public class DashboardController(IHttpClientFactory httpClientFactory) : AdminControllerBase(httpClientFactory)
{
    // /Admin
    public async Task<IActionResult> Index()
    {
        var stats = await Api.GetFromJsonAsync<AdminStatsDto>("api/admin/stats") ?? new();
        return View(stats);
    }
}
```

#### `SoundWave.WebUI/Areas/Admin/Controllers/SongsController.cs` (yeni dosya)

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using SoundWave.Dto.Admin;
using SoundWave.Dto.Common;
using SoundWave.Dto.Songs;
using SoundWave.Shared.Enums;
using SoundWave.WebUI.Models;

namespace SoundWave.WebUI.Areas.Admin.Controllers;

public class SongsController(IHttpClientFactory httpClientFactory) : AdminControllerBase(httpClientFactory)
{
    private const int PageSize = 15;

    // /Admin/Songs?search=...&level=...&page=...
    public async Task<IActionResult> Index(string? search, SubscriptionLevel? level, int page = 1)
    {
        var query = new Dictionary<string, string?>
        {
            ["search"] = search?.Trim(),
            ["level"] = level?.ToString(),
            ["page"] = page.ToString(),
            ["pageSize"] = PageSize.ToString()
        };
        var url = QueryHelpers.AddQueryString("api/admin/songs",
            query.Where(q => !string.IsNullOrEmpty(q.Value)));

        var result = await Api.GetFromJsonAsync<PagedResult<SongListDto>>(url) ?? new();

        // Kullanıcı tarafındaki model + Pager ViewComponent aynen kullanılır
        return View(new SongBrowseViewModel { Result = result, Search = search?.Trim(), Level = level });
    }

    public IActionResult Create() => View("Form", new SongSaveDto());

    [HttpPost]
    public async Task<IActionResult> Create(SongSaveDto dto)
    {
        if (!ModelState.IsValid)
            return View("Form", dto);

        var response = await Api.PostAsJsonAsync("api/admin/songs", dto);
        return AfterSave(response, dto, $"“{dto.Title}” eklendi.");
    }

    public async Task<IActionResult> Edit(int id)
    {
        var response = await Api.GetAsync($"api/admin/songs/{id}");
        if (!response.IsSuccessStatusCode)
            return NotFound();

        var dto = await response.Content.ReadFromJsonAsync<SongSaveDto>();
        return View("Form", dto);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, SongSaveDto dto)
    {
        dto.Id = id;
        if (!ModelState.IsValid)
            return View("Form", dto);

        var response = await Api.PutAsJsonAsync($"api/admin/songs/{id}", dto);
        return AfterSave(response, dto, $"“{dto.Title}” güncellendi.");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, string? title)
    {
        var response = await Api.DeleteAsync($"api/admin/songs/{id}");
        TempData["Message"] = response.IsSuccessStatusCode
            ? $"“{title}” silindi."
            : "Şarkı silinemedi, listeyi yenileyip tekrar dene.";

        return RedirectToAction(nameof(Index));
    }

    // Kaydetme başarılıysa listeye dön, değilse formu hatayla tekrar göster
    private IActionResult AfterSave(HttpResponseMessage response, SongSaveDto dto, string message)
    {
        if (response.IsSuccessStatusCode)
        {
            TempData["Message"] = message;
            return RedirectToAction(nameof(Index));
        }

        ModelState.AddModelError(string.Empty, "Kaydedilemedi. Albümü ve alanları kontrol et.");
        return View("Form", dto);
    }
}
```

#### `SoundWave.WebUI/Areas/Admin/Controllers/UsersController.cs` (yeni dosya)

```csharp
using Microsoft.AspNetCore.Mvc;
using SoundWave.Dto.Admin;
using SoundWave.Shared.Enums;
using SoundWave.Shared.Extensions;

namespace SoundWave.WebUI.Areas.Admin.Controllers;

public class UsersController(IHttpClientFactory httpClientFactory) : AdminControllerBase(httpClientFactory)
{
    // /Admin/Users
    public async Task<IActionResult> Index()
    {
        var users = await Api.GetFromJsonAsync<List<AdminUserDto>>("api/admin/users") ?? [];
        return View(users);
    }

    [HttpPost]
    public async Task<IActionResult> ChangePackage(int id, string userName, SubscriptionLevel package)
    {
        var response = await Api.PutAsJsonAsync($"api/admin/users/{id}/package", new ChangePackageDto { Package = package });

        // Not: kullanıcının yeni paketi, bir sonraki girişinde token'ına yazılır
        TempData["Message"] = response.IsSuccessStatusCode
            ? $"{userName} artık {package.GetDisplayName()} pakette. Değişiklik, bir sonraki girişinde geçerli olur."
            : $"{userName} için paket değiştirilemedi.";

        return RedirectToAction(nameof(Index));
    }
}
```


## 10. Area: ViewComponent'ler

- **AdminSidebar**: sol menü. Hangi sayfadaysan o link aktif görünür.
- **StatCard**: dashboard'daki sayı kartı. Parametre alır.
- **AlbumSelect**: albüm açılır listesi. **Async** çalışır ve veriyi kendisi API'den çeker, böylece controller albüm listesiyle uğraşmaz.
- Sayfalama için kullanıcı tarafındaki **Pager** ViewComponent'i aynen kullanılıyor. Area'daki view önce `Areas/Admin/Views/Shared`'a, bulamazsa `Views/Shared`'a bakar.

#### `SoundWave.WebUI/Areas/Admin/ViewComponents/AdminSidebarViewComponent.cs` (yeni dosya)

```csharp
using Microsoft.AspNetCore.Mvc;

namespace SoundWave.WebUI.Areas.Admin.ViewComponents;

public record SidebarItem(string Text, string Controller, string Icon, bool IsActive);

// Sol menü. Hangi sayfadaysak o link "aktif" işaretlenir.
// Çağırma: @await Component.InvokeAsync("AdminSidebar")
public class AdminSidebarViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var current = ViewContext.RouteData.Values["controller"]?.ToString();

        List<SidebarItem> items =
        [
            new("Genel bakış", "Dashboard", "M3 13h8V3H3zm10 8h8V11h-8zM3 21h8v-6H3zm10-18v6h8V3z", current == "Dashboard"),
            new("Şarkılar", "Songs", "M9 18V5l12-2v13M9 18a3 3 0 1 1-6 0 3 3 0 0 1 6 0zm12-2a3 3 0 1 1-6 0 3 3 0 0 1 6 0z", current == "Songs"),
            new("Kullanıcılar", "Users", "M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2M9 11a4 4 0 1 0 0-8 4 4 0 0 0 0 8zm13 10v-2a4 4 0 0 0-3-3.87M16 3.13a4 4 0 0 1 0 7.75", current == "Users")
        ];

        return View(items);
    }
}
```

#### `SoundWave.WebUI/Areas/Admin/ViewComponents/StatCardViewComponent.cs` (yeni dosya)

```csharp
using Microsoft.AspNetCore.Mvc;

namespace SoundWave.WebUI.Areas.Admin.ViewComponents;

public record StatCardModel(string Label, int Value, string? Note);

// Dashboard'daki sayı kartı
// Çağırma: @await Component.InvokeAsync("StatCard", new { label = "Şarkı", value = 58, note = "5 albüm" })
public class StatCardViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(string label, int value, string? note = null) =>
        View(new StatCardModel(label, value, note));
}
```

#### `SoundWave.WebUI/Areas/Admin/ViewComponents/AlbumSelectViewComponent.cs` (yeni dosya)

```csharp
using Microsoft.AspNetCore.Mvc;
using SoundWave.Dto.Admin;
using SoundWave.WebUI.Helpers;

namespace SoundWave.WebUI.Areas.Admin.ViewComponents;

public record AlbumSelectModel(List<AlbumOptionDto> Albums, int SelectedId);

// Albüm açılır listesi. Veriyi kendisi API'den çeker (async ViewComponent).
// Böylece formu açan controller albüm listesiyle uğraşmaz.
// Çağırma: @await Component.InvokeAsync("AlbumSelect", new { selectedId = Model.AlbumId })
public class AlbumSelectViewComponent(IHttpClientFactory httpClientFactory) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(int selectedId)
    {
        var api = httpClientFactory.CreateClient(AuthConstants.ApiClient);
        var albums = await api.GetFromJsonAsync<List<AlbumOptionDto>>("api/admin/albums") ?? [];

        return View(new AlbumSelectModel(albums, selectedId));
    }
}
```

#### `SoundWave.WebUI/Areas/Admin/Views/Shared/Components/AdminSidebar/Default.cshtml` (yeni dosya)

```cshtml
@model List<SidebarItem>

<aside class="sidebar">
    <a class="sidebar-brand" asp-area="Admin" asp-controller="Dashboard" asp-action="Index">
        <svg viewBox="0 0 28 28" aria-hidden="true">
            <rect x="2" y="11" width="3" height="6" rx="1.5" fill="var(--free)" />
            <rect x="8" y="7" width="3" height="14" rx="1.5" fill="var(--standard)" />
            <rect x="14" y="3" width="3" height="22" rx="1.5" fill="var(--premium)" />
            <rect x="20" y="8" width="3" height="12" rx="1.5" fill="var(--diamond)" />
        </svg>
        <span>SoundWave <small>Admin</small></span>
    </a>

    <nav class="sidebar-nav" aria-label="Yönetim menüsü">
        @foreach (var item in Model)
        {
            <a asp-area="Admin" asp-controller="@item.Controller" asp-action="Index"
               class="@(item.IsActive ? "is-active" : "")"
               aria-current="@(item.IsActive ? "page" : null)">
                <svg viewBox="0 0 24 24" aria-hidden="true"><path d="@item.Icon" /></svg>
                @item.Text
            </a>
        }
    </nav>

    <div class="sidebar-foot">
        <span class="sidebar-user">@User.Identity?.Name</span>
        <a asp-area="" asp-controller="Home" asp-action="Index">Siteye dön</a>
        <form asp-area="" asp-controller="Auth" asp-action="Logout" method="post">
            <button type="submit" class="link-button">Çıkış yap</button>
        </form>
    </div>
</aside>
```

#### `SoundWave.WebUI/Areas/Admin/Views/Shared/Components/StatCard/Default.cshtml` (yeni dosya)

```cshtml
@model StatCardModel

<div class="stat-card">
    <span class="stat-label">@Model.Label</span>
    <strong class="stat-value">@Model.Value.ToString("N0")</strong>
    @if (Model.Note is not null)
    {
        <span class="stat-note">@Model.Note</span>
    }
</div>
```

#### `SoundWave.WebUI/Areas/Admin/Views/Shared/Components/AlbumSelect/Default.cshtml` (yeni dosya)

```cshtml
@model AlbumSelectModel

<select id="AlbumId" name="AlbumId" class="admin-input">
    <option value="0">Albüm seç</option>
    @foreach (var group in Model.Albums.GroupBy(a => a.ArtistName))
    {
        <optgroup label="@group.Key">
            @foreach (var album in group)
            {
                <option value="@album.Id" selected="@(album.Id == Model.SelectedId)">@album.Title</option>
            }
        </optgroup>
    }
</select>
```


## 11. Area: layout (sidebar burada çağrılır) ve view'ler

`_ViewStart` dosyası area içindeki tüm sayfalara `_AdminLayout`'u verir. Sidebar bu layout'ta `@await Component.InvokeAsync("AdminSidebar")` ile çağrılıyor.

#### `SoundWave.WebUI/Areas/Admin/Views/_ViewImports.cshtml` (yeni dosya)

```cshtml
@using SoundWave.WebUI
@using SoundWave.WebUI.Models
@using SoundWave.WebUI.Helpers
@using SoundWave.WebUI.Areas.Admin.ViewComponents
@using SoundWave.Dto.Admin
@using SoundWave.Dto.Common
@using SoundWave.Dto.Songs
@using SoundWave.Shared.Enums
@using SoundWave.Shared.Extensions
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

#### `SoundWave.WebUI/Areas/Admin/Views/_ViewStart.cshtml` (yeni dosya)

```cshtml
@{
    Layout = "_AdminLayout";
}
```

#### `SoundWave.WebUI/Areas/Admin/Views/Shared/_AdminLayout.cshtml` (yeni dosya)

```cshtml
<!DOCTYPE html>
<html lang="tr">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>@ViewData["Title"] | SoundWave Admin</title>
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin />
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Bricolage+Grotesque:opsz,wght@12..96,400..800&display=swap" />
    <link rel="stylesheet" href="~/css/site.css" asp-append-version="true" />
    <link rel="stylesheet" href="~/css/admin.css" asp-append-version="true" />
</head>
<body class="admin">
    <div class="admin-shell">
        @await Component.InvokeAsync("AdminSidebar")

        <main class="admin-main">
            <header class="admin-head">
                <h1>@ViewData["Title"]</h1>
                @await RenderSectionAsync("Actions", required: false)
            </header>

            @if (TempData["Message"] is string message)
            {
                <p class="admin-flash" role="status">@message</p>
            }

            @RenderBody()
        </main>
    </div>

    <script>
        // data-confirm olan formlar göndermeden önce onay ister (örn. Sil)
        document.addEventListener("submit", (event) => {
            const message = event.target.dataset.confirm;
            if (message && !confirm(message)) event.preventDefault();
        });
    </script>
    @await RenderSectionAsync("Scripts", required: false)
</body>
</html>
```

#### `SoundWave.WebUI/Areas/Admin/Views/Dashboard/Index.cshtml` (yeni dosya)

```cshtml
@model AdminStatsDto
@{
    ViewData["Title"] = "Genel bakış";
    var maxSongs = Math.Max(1, Model.SongsPerLevel.Values.DefaultIfEmpty(0).Max());
    var maxUsers = Math.Max(1, Model.UsersPerLevel.Values.DefaultIfEmpty(0).Max());
}

<section class="stat-grid">
    @await Component.InvokeAsync("StatCard", new { label = "Şarkı", value = Model.SongCount })
    @await Component.InvokeAsync("StatCard", new { label = "Kullanıcı", value = Model.UserCount })
    @await Component.InvokeAsync("StatCard", new { label = "Toplam dinlenme", value = Model.TotalPlays })
</section>

<section class="admin-panels">
    <div class="admin-panel">
        <h2>Pakete göre</h2>
        <table class="level-table">
            <thead>
                <tr><th scope="col">Paket</th><th scope="col">Şarkı</th><th scope="col">Kullanıcı</th></tr>
            </thead>
            <tbody>
                @foreach (var level in Enum.GetValues<SubscriptionLevel>())
                {
                    var songs = Model.SongsPerLevel.GetValueOrDefault(level);
                    var users = Model.UsersPerLevel.GetValueOrDefault(level);

                    <tr class="@LevelUi.TierClass(level)">
                        <th scope="row"><span class="tier-chip">@level.GetDisplayName()</span></th>
                        <td>
                            <span class="meter"><span style="width:@(songs * 100 / maxSongs)%"></span></span>
                            @songs
                        </td>
                        <td>
                            <span class="meter"><span style="width:@(users * 100 / maxUsers)%"></span></span>
                            @users
                        </td>
                    </tr>
                }
            </tbody>
        </table>
    </div>

    <div class="admin-panel">
        <h2>En çok dinlenenler</h2>
        @if (Model.TopSongs.Count == 0)
        {
            <p class="admin-muted">Henüz dinlenen şarkı yok. Bir şarkı çalındığında burada görünür.</p>
        }
        else
        {
            <ol class="top-list">
                @foreach (var song in Model.TopSongs)
                {
                    <li class="@LevelUi.TierClass(song.RequiredLevel)">
                        <span>
                            <strong>@song.Title</strong>
                            <small>@song.AlbumArtistName</small>
                        </span>
                        <span class="top-plays">@song.PlayCount dinlenme</span>
                    </li>
                }
            </ol>
        }
    </div>
</section>
```

#### `SoundWave.WebUI/Areas/Admin/Views/Songs/Index.cshtml` (yeni dosya)

```cshtml
@model SongBrowseViewModel
@{
    ViewData["Title"] = "Şarkılar";
    var result = Model.Result;
}

@section Actions {
    <a class="btn-pill" asp-action="Create">Yeni şarkı</a>
}

<form class="admin-filter" asp-action="Index" method="get" role="search">
    <input class="admin-input" type="search" name="search" value="@Model.Search"
           placeholder="Şarkı, sanatçı veya albüm ara" aria-label="Ara" />
    <select class="admin-input" name="level" aria-label="Paket">
        <option value="">Tüm paketler</option>
        @foreach (var level in Enum.GetValues<SubscriptionLevel>())
        {
            <option value="@level" selected="@(Model.Level == level)">@level.GetDisplayName()</option>
        }
    </select>
    <button type="submit" class="btn-ghost">Filtrele</button>
    @if (Model.IsFiltered)
    {
        <a class="link-button" asp-action="Index">Temizle</a>
    }
</form>

<p class="admin-muted">@result.TotalCount şarkı bulundu.</p>

@if (result.Items.Count > 0)
{
    <div class="table-wrap">
        <table class="admin-table">
            <thead>
                <tr>
                    <th scope="col">Şarkı</th>
                    <th scope="col">Paket</th>
                    <th scope="col" class="num">Süre</th>
                    <th scope="col" class="num">Dinlenme</th>
                    <th scope="col"><span class="visually-hidden">İşlemler</span></th>
                </tr>
            </thead>
            <tbody>
                @foreach (var song in result.Items)
                {
                    <tr>
                        <td>
                            <strong>@song.Title</strong>
                            <small>@song.AlbumArtistName, @song.AlbumTitle</small>
                        </td>
                        <td><span class="tier-chip @LevelUi.TierClass(song.RequiredLevel)">@song.RequiredLevel.GetDisplayName()</span></td>
                        <td class="num">@song.Duration.ToString("m\\:ss")</td>
                        <td class="num">@song.PlayCount</td>
                        <td>
                            <div class="row-actions">
                            <a asp-action="Edit" asp-route-id="@song.Id">Düzenle</a>
                            <form asp-action="Delete" asp-route-id="@song.Id" method="post"
                                  data-confirm="“@song.Title” silinsin mi? Bu işlem geri alınamaz.">
                                <input type="hidden" name="title" value="@song.Title" />
                                <button type="submit" class="link-button danger">Sil</button>
                            </form>
                            </div>
                        </td>
                    </tr>
                }
            </tbody>
        </table>
    </div>

    @* Kullanıcı tarafındaki Pager ViewComponent'i aynen kullanılır *@
    @await Component.InvokeAsync("Pager", new { page = result.Page, totalPages = result.TotalPages, routeValues = Model.RouteValues() })
}
```

#### `SoundWave.WebUI/Areas/Admin/Views/Songs/Form.cshtml` (yeni dosya)
Create ve Edit aynı formu kullanır. `Model.Id > 0` ise düzenleme modundadır.

```cshtml
@model SongSaveDto
@{
    var isEdit = Model.Id > 0;
    ViewData["Title"] = isEdit ? "Şarkıyı düzenle" : "Yeni şarkı";
}

<form class="admin-form" asp-action="@(isEdit ? "Edit" : "Create")" asp-route-id="@(isEdit ? Model.Id : null)" method="post">
    <div asp-validation-summary="ModelOnly" class="form-errors"></div>

    <div class="field">
        <label asp-for="Title">Şarkı adı</label>
        <input asp-for="Title" class="admin-input" />
        <span asp-validation-for="Title" class="field-error"></span>
    </div>

    <div class="field">
        <label for="AlbumId">Albüm</label>
        @await Component.InvokeAsync("AlbumSelect", new { selectedId = Model.AlbumId })
        <span asp-validation-for="AlbumId" class="field-error"></span>
    </div>

    <div class="field">
        <label asp-for="AudioUrl">Ses dosyası linki (mp3)</label>
        <input asp-for="AudioUrl" class="admin-input" type="url" placeholder="https://..." />
        <span asp-validation-for="AudioUrl" class="field-error"></span>
    </div>

    <div class="field-row">
        <div class="field">
            <label asp-for="DurationSeconds">Süre (saniye)</label>
            <input asp-for="DurationSeconds" class="admin-input" type="number" min="1" max="3600" />
            <span asp-validation-for="DurationSeconds" class="field-error"></span>
        </div>

        <div class="field">
            <label asp-for="RequiredLevel">Gereken paket</label>
            <select asp-for="RequiredLevel" class="admin-input"
                    asp-items="Html.GetEnumSelectList<SubscriptionLevel>()"></select>
        </div>
    </div>

    <div class="form-actions">
        <button type="submit" class="btn-pill">@(isEdit ? "Değişiklikleri kaydet" : "Şarkıyı ekle")</button>
        <a class="btn-ghost" asp-action="Index">Vazgeç</a>
    </div>
</form>
```

#### `SoundWave.WebUI/Areas/Admin/Views/Users/Index.cshtml` (yeni dosya)

```cshtml
@model List<AdminUserDto>
@{
    ViewData["Title"] = "Kullanıcılar";
}

<p class="admin-muted">@Model.Count kullanıcı. Paket değişikliği, kullanıcı tekrar giriş yapınca geçerli olur.</p>

<div class="table-wrap">
    <table class="admin-table">
        <thead>
            <tr>
                <th scope="col">Kullanıcı</th>
                <th scope="col">Şu anki paket</th>
                <th scope="col">Paketi değiştir</th>
            </tr>
        </thead>
        <tbody>
            @foreach (var user in Model)
            {
                <tr>
                    <td>
                        <strong>@user.UserName</strong>
                        @if (user.IsAdmin)
                        {
                            <span class="admin-tag">Admin</span>
                        }
                        <small>@user.Email</small>
                    </td>
                    <td>
                        @if (user.Package is { } package)
                        {
                            <span class="tier-chip @LevelUi.TierClass(package)">@package.GetDisplayName()</span>
                        }
                        else
                        {
                            <span class="admin-muted">Yok</span>
                        }
                    </td>
                    <td>
                        <form class="inline-form" asp-action="ChangePackage" asp-route-id="@user.Id" method="post">
                            <input type="hidden" name="userName" value="@user.UserName" />
                            <select class="admin-input" name="package" aria-label="@user.UserName için yeni paket">
                                @foreach (var level in Enum.GetValues<SubscriptionLevel>())
                                {
                                    <option value="@level" selected="@(user.Package == level)">@level.GetDisplayName()</option>
                                }
                            </select>
                            <button type="submit" class="btn-ghost">Kaydet</button>
                        </form>
                    </td>
                </tr>
            }
        </tbody>
    </table>
</div>
```


## 12. CSS

Renkler ve fontlar `site.css`'ten gelir. Bu dosya sadece admin'e özel stilleri içerir.

#### `SoundWave.WebUI/wwwroot/css/admin.css` (yeni dosya)

```css
/* ==========================================================
   SoundWave Admin: renkler ve fontlar site.css'ten gelir.
   Sol: koyu sidebar, sağ: içerik.
   ========================================================== */

*, *::before, *::after { box-sizing: border-box; }

.visually-hidden {
    position: absolute !important;
    width: 1px;
    height: 1px;
    overflow: hidden;
    clip: rect(0 0 0 0);
    white-space: nowrap;
}

.admin-shell {
    display: grid;
    grid-template-columns: 248px minmax(0, 1fr);
    min-height: 100vh;
}

/* ---------- Sidebar (AdminSidebar ViewComponent) ---------- */

.sidebar {
    position: sticky;
    top: 0;
    display: flex;
    flex-direction: column;
    gap: 28px;
    height: 100vh;
    padding: 24px 16px;
    background: var(--ink);
    color: #fff;
}

.sidebar-brand {
    display: flex;
    align-items: center;
    gap: 10px;
    padding: 0 10px;
    color: #fff;
    font-size: 1.2rem;
    font-weight: 800;
    letter-spacing: -0.03em;
    text-decoration: none;
}

.sidebar-brand:hover { color: #fff; }
.sidebar-brand svg { width: 26px; height: 26px; }
.sidebar-brand small { color: #A9A6CC; font-weight: 600; }

.sidebar-nav { display: grid; gap: 4px; }

.sidebar-nav a {
    display: flex;
    align-items: center;
    gap: 12px;
    padding: 10px 12px;
    border-radius: 10px;
    color: #CFCDE6;
    font-weight: 600;
    text-decoration: none;
}

.sidebar-nav svg {
    width: 19px;
    height: 19px;
    fill: none;
    stroke: currentColor;
    stroke-width: 1.8;
    stroke-linecap: round;
    stroke-linejoin: round;
}

.sidebar-nav a:hover { background: rgba(255, 255, 255, 0.07); color: #fff; }

.sidebar-nav a.is-active {
    background: #fff;
    color: var(--ink);
}

.sidebar-foot {
    display: grid;
    gap: 6px;
    margin-top: auto;
    padding: 16px 12px 0;
    border-top: 1px solid rgba(255, 255, 255, 0.12);
}

.sidebar-user { font-weight: 700; }
.sidebar-foot a { color: #CFCDE6; text-decoration: none; }
.sidebar-foot a:hover { color: #fff; }
.sidebar-foot form { margin: 0; }
.sidebar-foot .link-button { padding: 0; color: #CFCDE6; }
.sidebar-foot .link-button:hover { color: #fff; }

/* ---------- İçerik ---------- */

.admin-main {
    width: 100%;
    max-width: 1080px;
    padding: 36px 40px 64px;
}

.admin-head {
    display: flex;
    align-items: center;
    justify-content: space-between;
    flex-wrap: wrap;
    gap: 12px;
    margin-bottom: 24px;
}

.admin-head h1 {
    margin: 0;
    font-size: 2.1rem;
    font-weight: 800;
    letter-spacing: -0.035em;
}

.admin-flash {
    margin: 0 0 20px;
    padding: 12px 16px;
    border-left: 4px solid var(--standard);
    border-radius: 6px 12px 12px 6px;
    background: var(--surface);
    font-weight: 600;
}

.admin-muted { color: var(--muted); }

/* ---------- Dashboard (StatCard ViewComponent) ---------- */

.stat-grid {
    display: grid;
    grid-template-columns: repeat(3, minmax(0, 1fr));
    gap: 14px;
    margin-bottom: 18px;
}

.stat-card {
    display: grid;
    gap: 2px;
    padding: 20px 22px;
    border: 1px solid var(--line);
    border-radius: 16px;
    background: var(--surface);
}

.stat-label { color: var(--muted); font-weight: 600; }

.stat-value {
    font-size: 2.6rem;
    font-weight: 800;
    letter-spacing: -0.04em;
    line-height: 1.1;
    font-variant-numeric: tabular-nums;
}

.stat-note { color: var(--muted); font-size: 0.85rem; }

.admin-panels {
    display: grid;
    grid-template-columns: minmax(0, 1.2fr) minmax(0, 1fr);
    gap: 14px;
}

.admin-panel {
    padding: 20px 22px;
    border: 1px solid var(--line);
    border-radius: 16px;
    background: var(--surface);
}

.admin-panel h2 {
    margin: 0 0 14px;
    font-size: 1.15rem;
    font-weight: 800;
}

.level-table { width: 100%; border-collapse: collapse; }

.level-table th,
.level-table td {
    padding: 9px 6px;
    border-bottom: 1px solid var(--line);
    text-align: left;
    font-variant-numeric: tabular-nums;
}

.level-table thead th { color: var(--muted); font-size: 0.85rem; font-weight: 600; }
.level-table tbody tr:last-child > * { border-bottom: 0; }

.meter {
    display: inline-block;
    width: 70px;
    height: 8px;
    margin-right: 8px;
    border-radius: 999px;
    background: var(--line);
    overflow: hidden;
    vertical-align: middle;
}

.meter > span {
    display: block;
    height: 100%;
    background: var(--tier);
}

.top-list {
    display: grid;
    gap: 10px;
    margin: 0;
    padding: 0;
    list-style: none;
}

.top-list li {
    display: flex;
    justify-content: space-between;
    gap: 12px;
    padding-left: 12px;
    border-left: 3px solid var(--tier);
}

.top-list strong,
.top-list small { display: block; }
.top-list small { color: var(--muted); }
.top-plays { color: var(--muted); white-space: nowrap; font-variant-numeric: tabular-nums; }

/* ---------- Form ve tablo ---------- */

.admin-input {
    width: 100%;
    padding: 10px 12px;
    border: 2px solid var(--line);
    border-radius: 10px;
    background: var(--surface);
    color: var(--ink);
    font: inherit;
}

.admin-input:focus { outline: none; border-color: var(--ink); }

.admin-filter {
    display: flex;
    flex-wrap: wrap;
    align-items: center;
    gap: 8px;
    margin-bottom: 12px;
}

.admin-filter input { flex: 1 1 260px; width: auto; }
.admin-filter select { flex: 0 0 180px; width: auto; }

.table-wrap {
    overflow-x: auto;
    border: 1px solid var(--line);
    border-radius: 16px;
    background: var(--surface);
}

.admin-table { width: 100%; border-collapse: collapse; }

.admin-table th,
.admin-table td {
    padding: 12px 16px;
    border-bottom: 1px solid var(--line);
    text-align: left;
    vertical-align: middle;
}

.admin-table thead th { color: var(--muted); font-size: 0.85rem; font-weight: 600; }
.admin-table tbody tr:last-child td { border-bottom: 0; }
.admin-table tbody tr:hover { background: var(--bg); }
.admin-table small { display: block; color: var(--muted); }
.admin-table .num { text-align: right; font-variant-numeric: tabular-nums; }

.row-actions {
    display: flex;
    justify-content: flex-end;
    align-items: center;
    gap: 14px;
    white-space: nowrap;
}

.row-actions a { font-weight: 600; text-decoration: none; }
.row-actions form { margin: 0; }
.link-button.danger { color: var(--premium); }
.link-button.danger:hover { color: #A8164A; }

.admin-tag {
    margin-left: 6px;
    padding: 1px 8px;
    border-radius: 999px;
    background: var(--ink);
    color: #fff;
    font-size: 0.75rem;
    font-weight: 700;
}

.inline-form {
    display: flex;
    gap: 8px;
    margin: 0;
}

.inline-form select { width: 150px; }
.inline-form .btn-ghost { padding: 8px 16px; }

.admin-form {
    max-width: 640px;
    padding: 28px;
    border: 1px solid var(--line);
    border-radius: 16px;
    background: var(--surface);
}

.field-row {
    display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 16px;
}

.form-actions {
    display: flex;
    gap: 10px;
    margin-top: 8px;
}

/* ---------- Mobil: sidebar üstte yatay menü olur ---------- */

@media (max-width: 860px) {
    .admin-shell { grid-template-columns: minmax(0, 1fr); }

    .sidebar {
        position: static;
        height: auto;
        gap: 14px;
        padding: 16px;
    }

    .sidebar-nav { grid-template-columns: repeat(3, minmax(0, 1fr)); }
    .sidebar-nav a { flex-direction: column; gap: 4px; padding: 8px 4px; font-size: 0.85rem; text-align: center; }
    .admin-filter input,
    .admin-filter select,
    .admin-filter button { flex: 1 1 100%; }
    .sidebar-foot { grid-auto-flow: column; justify-content: start; gap: 16px; padding-top: 12px; }

    .admin-main { padding: 24px 16px 48px; }
    .stat-grid,
    .admin-panels,
    .field-row { grid-template-columns: 1fr; }
}
```


## Test listesi

1. API ve WebUI'yi çalıştır. Seeder, admin kullanıcısını otomatik ekler.
2. `premium@soundwave.com` ile gir ve `/Admin` adresini aç. Ana sayfaya atılmalısın.
3. Çıkış yap, `admin@soundwave.com` ile gir. Sağ üstte **Admin paneli** linki görünmeli.
4. **Genel bakış**: 58 şarkı ve pakete göre dağılım görünmeli.
5. **Şarkılar**: ara, filtrele, sayfalar arasında gez. **Yeni şarkı** ekle, düzenle, sonra sil.
6. Formu boş gönder. Alanların altında hata mesajları çıkmalı.
7. **Kullanıcılar**: bir kullanıcının paketini değiştir. O kullanıcı çıkış yapıp tekrar girince yeni paketi görür.
