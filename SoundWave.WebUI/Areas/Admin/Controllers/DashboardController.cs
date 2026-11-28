using Microsoft.AspNetCore.Mvc;
using SoundWave.Dto.Admin;

namespace SoundWave.WebUI.Areas.Admin.Controllers;

public class DashboardController(IHttpClientFactory httpClientFactory) : AdminControllerBase(httpClientFactory)
{
    // /Admin
    public async Task<IActionResult> Index()
    {
        var stats = await Api.GetFromJsonAsync<AdminStatsDto>("api/admin/stats") ?? new();
        return View(stats);
    }
}
