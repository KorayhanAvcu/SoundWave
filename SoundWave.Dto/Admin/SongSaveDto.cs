using System.ComponentModel.DataAnnotations;
using SoundWave.Shared.Enums;

namespace SoundWave.Dto.Admin;

// Şarkı ekleme / düzenleme formu (hem API hem WebUI aynı sınıfı kullanır)
public class SongSaveDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Şarkı adı zorunlu.")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ses dosyası linki zorunlu.")]
    [Url(ErrorMessage = "Geçerli bir link gir.")]
    public string AudioUrl { get; set; } = string.Empty;

    [Range(1, 3600, ErrorMessage = "Süre 1 ile 3600 saniye arasında olmalı.")]
    public int DurationSeconds { get; set; }

    public SubscriptionLevel RequiredLevel { get; set; } = SubscriptionLevel.Free;

    [Range(1, int.MaxValue, ErrorMessage = "Bir albüm seç.")]
    public int AlbumId { get; set; }
}
