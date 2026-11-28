using Microsoft.AspNetCore.Mvc;

namespace SoundWave.WebUI.Areas.Admin.ViewComponents;

public record SidebarItem(string Text, string Controller, string Icon, bool IsActive);

// Sol menü. Hangi sayfadaysak o link "aktif" işaretlenir.
// Çağırma: @await Component.InvokeAsync("AdminSidebar")
public class AdminSidebarViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var current = ViewContext.RouteData.Values["controller"]?.ToString();

        List<SidebarItem> items =
        [
            new("Genel bakış", "Dashboard", "M3 13h8V3H3zm10 8h8V11h-8zM3 21h8v-6H3zm10-18v6h8V3z", current == "Dashboard"),
            new("Şarkılar", "Songs", "M9 18V5l12-2v13M9 18a3 3 0 1 1-6 0 3 3 0 0 1 6 0zm12-2a3 3 0 1 1-6 0 3 3 0 0 1 6 0z", current == "Songs"),
            new("Kullanıcılar", "Users", "M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2M9 11a4 4 0 1 0 0-8 4 4 0 0 0 0 8zm13 10v-2a4 4 0 0 0-3-3.87M16 3.13a4 4 0 0 1 0 7.75", current == "Users")
        ];

        return View(items);
    }
}
