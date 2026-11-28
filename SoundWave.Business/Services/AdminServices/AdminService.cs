using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SoundWave.DataAccess.Context;
using SoundWave.Dto.Admin;
using SoundWave.Dto.Songs;
using SoundWave.Entity.Entities;
using SoundWave.Shared.Authorization;
using SoundWave.Shared.Enums;

namespace SoundWave.Business.Services.AdminServices;

public class AdminService(AppDbContext context, UserManager<AppUser> userManager, IMapper mapper) : IAdminService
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
        // Önce entity'yi çek, sonra bellekte çevir
        // (ProjectToType, TimeSpan → saniye dönüşümünü SQL'e çeviremeyebilir)
        var song = await context.Songs.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        return song is null ? null : mapper.Map<SongSaveDto>(song);
    }

    public async Task<int> CreateSongAsync(SongSaveDto dto)
    {
        // Nesneyi servis değil mapper oluşturur (kurallar: Mapping/MapsterConfig.cs)
        var song = mapper.Map<Song>(dto);

        context.Songs.Add(song);
        await context.SaveChangesAsync();
        return song.Id;
    }

    public async Task<bool> UpdateSongAsync(int id, SongSaveDto dto)
    {
        var song = await context.Songs.FindAsync(id);
        if (song is null)
            return false;

        // Var olan entity'nin üzerine yazar (Id ve PlayCount korunur)
        mapper.Map(dto, song);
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
            .ProjectToType<AlbumOptionDto>()   // ArtistName → Artist.Name otomatik
            .ToListAsync();
    }

    public Task<bool> AlbumExistsAsync(int albumId) =>
        context.Albums.AnyAsync(a => a.Id == albumId);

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
