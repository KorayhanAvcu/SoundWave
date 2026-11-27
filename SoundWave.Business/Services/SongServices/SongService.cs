using Mapster;
using Microsoft.EntityFrameworkCore;
using SoundWave.DataAccess.Context;
using SoundWave.Dto.Songs;

namespace SoundWave.Business.Services.SongServices;

public class SongService(AppDbContext context) : ISongService
{
    public Task<List<SongListDto>> GetAllAsync()
    {
        return context.Songs
            .AsNoTracking()
            .OrderBy(s => s.RequiredLevel)
            .ProjectToType<SongListDto>()
            .ToListAsync();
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