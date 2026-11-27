using System.Security.Claims;
using SoundWave.Shared.Enums;

namespace SoundWave.Shared.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static SubscriptionLevel? GetSubscriptionLevel(this ClaimsPrincipal user)
    {
        var role = user.FindFirst(ClaimTypes.Role)?.Value;

        if (Enum.TryParse<SubscriptionLevel>(role, out var level))
            return level;

        return null;
    }

    public static bool CanListen(this ClaimsPrincipal user, SubscriptionLevel required)
    {
        return user.GetSubscriptionLevel() >= required;
    }
}