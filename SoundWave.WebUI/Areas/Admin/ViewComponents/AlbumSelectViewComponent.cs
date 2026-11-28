using Microsoft.AspNetCore.Mvc;
using SoundWave.Dto.Admin;
using SoundWave.WebUI.Helpers;

namespace SoundWave.WebUI.Areas.Admin.ViewComponents;

public record AlbumSelectModel(List<AlbumOptionDto> Albums, int SelectedId);

// Albüm açılır listesi. Veriyi kendisi API'den çeker (async ViewComponent).
// Böylece formu açan controller albüm listesiyle uğraşmaz.
// Çağırma: @await Component.InvokeAsync("AlbumSelect", new { selectedId = Model.AlbumId })
public class AlbumSelectViewComponent(IHttpClientFactory httpClientFactory) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(int selectedId)
    {
        var api = httpClientFactory.CreateClient(AuthConstants.ApiClient);
        var albums = await api.GetFromJsonAsync<List<AlbumOptionDto>>("api/admin/albums") ?? [];

        return View(new AlbumSelectModel(albums, selectedId));
    }
}
