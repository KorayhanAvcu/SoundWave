using Microsoft.AspNetCore.Mvc;
using SoundWave.Shared.Extensions;

namespace SoundWave.WebUI.ViewComponents;

// 4 paketi basamak olarak gösterir ve kullanıcının paketini işaretler.
// Çağırma: @await Component.InvokeAsync("TierLadder")
public class TierLadderViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var currentLevel = HttpContext.User.GetSubscriptionLevel();
        return View(currentLevel);
    }
}
