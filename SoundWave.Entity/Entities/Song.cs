using SoundWave.Shared.Enums;

namespace SoundWave.Entity.Entities;

public class Song
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public TimeSpan Duration { get; set; }
    public string AudioUrl { get; set; } = string.Empty;
    public int PlayCount { get; set; }
    public SubscriptionLevel RequiredLevel { get; set; } = SubscriptionLevel.Free;

    public int AlbumId { get; set; }
    public Album Album { get; set; } = null!;
}
