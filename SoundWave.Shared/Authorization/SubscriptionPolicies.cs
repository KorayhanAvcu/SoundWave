using SoundWave.Shared.Enums;

namespace SoundWave.Shared.Authorization;

public static class SubscriptionPolicies
{
    public const string CanListenFree = nameof(CanListenFree);
    public const string CanListenStandard = nameof(CanListenStandard);
    public const string CanListenPremium = nameof(CanListenPremium);
    public const string CanListenDiamond = nameof(CanListenDiamond);

    public static string For(SubscriptionLevel level)
    {
        return $"CanListen{level}";
    }

    public static string[] RolesFor(SubscriptionLevel level)
    {
        return Enum.GetValues<SubscriptionLevel>()
                   .Where(l => l >= level)
                   .Select(l => l.ToString())
                   .ToArray();
    }
}