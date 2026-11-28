using Microsoft.AspNetCore.Mvc;

namespace SoundWave.WebUI.Areas.Admin.ViewComponents;

public record StatCardModel(string Label, int Value, string? Note);

// Dashboard'daki sayı kartı
// Çağırma: @await Component.InvokeAsync("StatCard", new { label = "Şarkı", value = 58, note = "5 albüm" })
public class StatCardViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(string label, int value, string? note = null) =>
        View(new StatCardModel(label, value, note));
}
