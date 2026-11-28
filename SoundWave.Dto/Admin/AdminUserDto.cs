using SoundWave.Shared.Enums;

namespace SoundWave.Dto.Admin;

// Kullanıcı listesi
public class AdminUserDto
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public SubscriptionLevel? Package { get; set; }
    public bool IsAdmin { get; set; }
}
