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
