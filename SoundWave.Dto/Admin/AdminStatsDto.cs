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
