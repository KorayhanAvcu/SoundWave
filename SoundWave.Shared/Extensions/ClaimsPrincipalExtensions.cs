using System.Security.Claims;
using SoundWave.Shared.Authorization;
using SoundWave.Shared.Enums;

namespace SoundWave.Shared.Extensions;

public static class ClaimsPrincipalExtensions
{
    // Kullanıcının birden fazla rolü olabilir (örn. "Admin" + "Diamond").
    // Bu yüzden ilk role değil, TÜM rollere bakıp en yüksek paketi alıyoruz.
    public static SubscriptionLevel? GetSubscriptionLevel(this ClaimsPrincipal user)
    {
        SubscriptionLevel? highest = null;

        foreach (var claim in user.FindAll(ClaimTypes.Role))
        {
            // "Admin" bir paket değil, TryParse false döner ve atlanır
            if (!Enum.TryParse<SubscriptionLevel>(claim.Value, out var level))
                continue;

            if (highest is null || level > highest)
                highest = level;
        }

        return highest;
    }

    public static bool CanListen(this ClaimsPrincipal user, SubscriptionLevel required)
    {
        return user.GetSubscriptionLevel() >= required;
    }

    public static bool IsAdmin(this ClaimsPrincipal user) => user.IsInRole(AppRoles.Admin);
}
