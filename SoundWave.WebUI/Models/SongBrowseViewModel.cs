using SoundWave.Dto.Common;
using SoundWave.Dto.Songs;
using SoundWave.Shared.Enums;

namespace SoundWave.WebUI.Models;

// Tüm şarkılar sayfası: API'den gelen sayfa + kullanıcının seçtiği filtreler
public class SongBrowseViewModel
{
    public PagedResult<SongListDto> Result { get; set; } = new();
    public string? Search { get; set; }
    public SubscriptionLevel? Level { get; set; }

    public bool IsFiltered => !string.IsNullOrWhiteSpace(Search) || Level is not null;

    // Sayfa linkleri arama ve filtreyi kaybetmesin
    public Dictionary<string, string> RouteValues()
    {
        var values = new Dictionary<string, string>();
        if (!string.IsNullOrWhiteSpace(Search)) values["search"] = Search;
        if (Level is not null) values["level"] = Level.Value.ToString();
        return values;
    }
}
