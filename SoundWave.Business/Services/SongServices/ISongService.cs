using SoundWave.Dto.Common;
using SoundWave.Dto.Songs;

namespace SoundWave.Business.Services.SongServices;

public interface ISongService
{
    Task<PagedResult<SongListDto>> GetPagedAsync(SongQueryDto query);
    Task<SongPlayDto?> GetByIdAsync(int id);
    Task IncrementPlayCountAsync(int id);
}
