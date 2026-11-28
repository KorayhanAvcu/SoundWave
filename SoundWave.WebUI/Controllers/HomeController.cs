using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoundWave.Dto.Common;
using SoundWave.Dto.Songs;
using SoundWave.Shared.Enums;
using SoundWave.WebUI.Helpers;
using SoundWave.WebUI.Models;

namespace SoundWave.WebUI.Controllers;

public class HomeController(IHttpClientFactory httpClientFactory) : Controller
{
    // Keşfet: TÜM şarkılar, paketlere göre gruplanmış (case Görev 4).
    // Her paket için tek istek; bir pakette en fazla 50 şarkı gelir (API sınırı).
    [Authorize]
    public async Task<IActionResult> Index()
    {
        var api = httpClientFactory.CreateClient(AuthConstants.ApiClient);

        // 4 paket için 4 istek, aynı anda gönderilir
        var shelves = await Task.WhenAll(Enum.GetValues<SubscriptionLevel>().Select(async level =>
        {
            var songs = await api.GetFromJsonAsync<PagedResult<SongListDto>>(
                $"api/songs?level={level}&pageSize={SongQueryDto.MaxPageSize}");
            return new TierShelf(level, songs ?? new());
        }));

        return View(new DiscoverViewModel { Shelves = [.. shelves] });
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}