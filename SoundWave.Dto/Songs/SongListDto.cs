using SoundWave.Shared.Enums;

namespace SoundWave.Dto.Songs;

public class SongListDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public TimeSpan Duration { get; set; }
    public int PlayCount { get; set; }
    public SubscriptionLevel RequiredLevel { get; set; }

    public string AlbumTitle { get; set; } = string.Empty;          // Album.Title
    public string AlbumCoverImageUrl { get; set; } = string.Empty;  // Album.CoverImageUrl
    public string AlbumArtistName { get; set; } = string.Empty;     // Album.Artist.Name
}