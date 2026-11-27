using SoundWave.Shared.Enums;
using SoundWave.WebUI.Controllers;

namespace SoundWave.WebUI.Helpers;

public static class LevelUi
{
    public static string ListenAction(SubscriptionLevel level) => level switch
    {
        SubscriptionLevel.Free => nameof(SongController.ListenFree),
        SubscriptionLevel.Standard => nameof(SongController.ListenStandard),
        SubscriptionLevel.Premium => nameof(SongController.ListenPremium),
        _ => nameof(SongController.ListenHiFi)
    };

    public static string BadgeClass(SubscriptionLevel level) => level switch
    {
        SubscriptionLevel.Free => "bg-secondary",
        SubscriptionLevel.Standard => "bg-info text-dark",
        SubscriptionLevel.Premium => "bg-warning text-dark",
        _ => "bg-primary"
    };
}