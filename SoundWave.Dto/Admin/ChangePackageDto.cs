using SoundWave.Shared.Enums;

namespace SoundWave.Dto.Admin;

// Kullanıcının paketini değiştirme isteği
public class ChangePackageDto
{
    public SubscriptionLevel Package { get; set; }
}
