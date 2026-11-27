using SoundWave.Dto.Songs;

namespace SoundWave.Business.Services.SongServices;

public interface ISongService
{
    Task<List<SongListDto>> GetAllAsync();
    Task<SongPlayDto?> GetByIdAsync(int id);
    Task IncrementPlayCountAsync(int id);
}