using SoundWave.Dto.Common;
using SoundWave.Dto.Songs;
using SoundWave.Shared.Enums;

namespace SoundWave.WebUI.Models;

// Keşfet: her paket için bir raf (ilk birkaç şarkı + o paketteki toplam şarkı sayısı)
public record TierShelf(SubscriptionLevel Level, PagedResult<SongListDto> Songs);

public class DiscoverViewModel
{
    public List<TierShelf> Shelves { get; set; } = [];

    public int TotalCount => Shelves.Sum(s => s.Songs.TotalCount);
}
