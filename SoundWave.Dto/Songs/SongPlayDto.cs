using SoundWave.Shared.Enums;

namespace SoundWave.Dto.Songs;

public class SongPlayDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string AudioUrl { get; set; } = string.Empty;
    public SubscriptionLevel RequiredLevel { get; set; }

    public string AlbumCoverImageUrl { get; set; } = string.Empty;  // Album.CoverImageUrl
    public string AlbumArtistName { get; set; } = string.Empty;     // Album.Artist.Name
}