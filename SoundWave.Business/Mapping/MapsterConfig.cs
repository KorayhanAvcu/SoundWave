using Mapster;
using SoundWave.Dto.Admin;
using SoundWave.Entity.Entities;

namespace SoundWave.Business.Mapping;

// Mapster'ın kendiliğinden çözemediği eşleme kuralları burada, tek yerde durur.
// İsimleri aynı olan alanlar (Title, AudioUrl, AlbumId...) için kural yazmaya gerek yok.
public static class MapsterConfig
{
    public static void Register(TypeAdapterConfig config)
    {
        // Entity → form: TimeSpan süreyi saniyeye çevir
        config.NewConfig<Song, SongSaveDto>()
            .Map(dest => dest.DurationSeconds, src => (int)src.Duration.TotalSeconds);

        // Form → entity
        config.NewConfig<SongSaveDto, Song>()
            .Ignore(dest => dest.Id)          // Id'yi veritabanı verir, formdan gelen kullanılmaz
            .Ignore(dest => dest.PlayCount)   // dinlenme sayısına admin formu dokunmaz
            .Map(dest => dest.Title, src => src.Title.Trim())
            .Map(dest => dest.AudioUrl, src => src.AudioUrl.Trim())
            .Map(dest => dest.Duration, src => TimeSpan.FromSeconds(src.DurationSeconds));
    }
}
