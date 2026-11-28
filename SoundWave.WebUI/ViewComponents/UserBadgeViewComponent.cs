using Microsoft.AspNetCore.Mvc;
using SoundWave.Shared.Extensions;
using SoundWave.WebUI.Models;

namespace SoundWave.WebUI.ViewComponents;

public class UserBadgeViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        // Bilgiler veritabanından değil, doğrudan JWT claim'lerinden okunur
        var user = HttpContext.User;

        var model = new UserBadgeViewModel
        {
            IsAuthenticated = user.Identity?.IsAuthenticated == true,
            UserName = user.Identity?.Name ?? string.Empty,
            Level = user.GetSubscriptionLevel(),
            IsAdmin = user.IsAdmin()
        };

        return View(model);
    }
}