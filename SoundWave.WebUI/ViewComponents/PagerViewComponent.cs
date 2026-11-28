using Microsoft.AspNetCore.Mvc;
using SoundWave.WebUI.Models;

namespace SoundWave.WebUI.ViewComponents;

// Sayfa numaraları: 1 … 4 5 6 … 12
// Çağırma: @await Component.InvokeAsync("Pager", new { page, totalPages, routeValues })
public class PagerViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(int page, int totalPages, Dictionary<string, string> routeValues)
    {
        var model = new PagerViewModel
        {
            Page = page,
            TotalPages = totalPages,
            RouteValues = routeValues
        };

        // İlk sayfa, son sayfa ve aktif sayfanın bir solu/sağı görünür
        int? previous = null;
        for (var i = 1; i <= totalPages; i++)
        {
            var visible = i == 1 || i == totalPages || Math.Abs(i - page) <= 1;
            if (!visible) continue;

            if (previous is not null && i - previous > 1)
                model.Items.Add(null);

            model.Items.Add(i);
            previous = i;
        }

        return View(model);
    }
}
