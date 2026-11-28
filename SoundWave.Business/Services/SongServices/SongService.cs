using Mapster;
using Microsoft.EntityFrameworkCore;
using SoundWave.DataAccess.Context;
using SoundWave.Dto.Common;
using SoundWave.Dto.Songs;

namespace SoundWave.Business.Services.SongServices;

public class SongService(AppDbContext context) : ISongService
{
    public async Task<PagedResult<SongListDto>> GetPagedAsync(SongQueryDto query)
    {
        var songs = context.Songs.AsNoTracking();

        // 1. Arama: şarkı, albüm veya sanatçı adında geçiyorsa
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            songs = songs.Where(s =>
                s.Title.Contains(term) ||
                s.Album.Title.Contains(term) ||
                s.Album.Artist.Name.Contains(term));
        }

        // 2. Paket filtresi
        if (query.Level is { } level)
            songs = songs.Where(s => s.RequiredLevel == level);

        // 3. Toplam sayı (sayfa sayısı için)
        var totalCount = await songs.CountAsync();

        // 4. Sayfa değerlerini güvenli aralığa çek
        var pageSize = Math.Clamp(query.PageSize, 1, SongQueryDto.MaxPageSize);
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        var page = Math.Clamp(query.Page, 1, totalPages);

        // 5. Sadece istenen sayfayı getir (Skip/Take SQL'de OFFSET/FETCH olur)
        var items = await songs
            .OrderBy(s => s.RequiredLevel)
            .ThenBy(s => s.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ProjectToType<SongListDto>()
            .ToListAsync();

        return new PagedResult<SongListDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public Task<SongPlayDto?> GetByIdAsync(int id)
    {
        return context.Songs
            .AsNoTracking()
            .Where(s => s.Id == id)
            .ProjectToType<SongPlayDto>()
            .FirstOrDefaultAsync();
    }

    public Task IncrementPlayCountAsync(int id)
    {
        return context.Songs
            .Where(s => s.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.PlayCount, x => x.PlayCount + 1));
    }
}
