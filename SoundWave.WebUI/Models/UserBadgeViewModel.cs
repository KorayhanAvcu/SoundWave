using SoundWave.Shared.Enums;

namespace SoundWave.WebUI.Models
{
    public class UserBadgeViewModel
    {
        public bool IsAuthenticated { get; set; }
        public string UserName { get; set; } = string.Empty;
        public SubscriptionLevel? Level { get; set; }
        public bool IsAdmin { get; set; }
    }
}
