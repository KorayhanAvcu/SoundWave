using SoundWave.Shared.Enums;

namespace SoundWave.Dto.Songs;

// api/songs?search=...&level=Premium&page=2&pageSize=10
public class SongQueryDto
{
    public const int MaxPageSize = 50;

    public string? Search { get; set; }        // şarkı, albüm veya sanatçı adında arar
    public SubscriptionLevel? Level { get; set; } // boşsa tüm paketler
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
