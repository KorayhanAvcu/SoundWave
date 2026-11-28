using Microsoft.AspNetCore.Mvc;
using SoundWave.Dto.Songs;

namespace SoundWave.WebUI.ViewComponents;

// Tek bir şarkı satırı: kapak, ad, dalga, süre ve Çal / Kilidi aç butonu.
// Keşfet ve Tüm şarkılar sayfası aynı satırı kullanır.
// Çağırma: @await Component.InvokeAsync("TrackRow", new { song })
public class TrackRowViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(SongListDto song) => View(song);
}
