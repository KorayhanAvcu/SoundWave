namespace SoundWave.Entity.Entities;

public class Album
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string CoverImageUrl { get; set; } = string.Empty;
    public int ReleaseYear { get; set; }

    public int ArtistId { get; set; }
    public Artist Artist { get; set; } = null!;

    public List<Song> Songs { get; set; } = [];
}
