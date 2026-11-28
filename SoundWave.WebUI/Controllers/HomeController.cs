using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoundWave.Dto.Songs;
using SoundWave.WebUI.Helpers;
using SoundWave.WebUI.Models;

namespace SoundWave.WebUI.Controllers;

public class HomeController(IHttpClientFactory httpClientFactory) : Controller
{
    // Keşfet: tüm şarkılar
    [Authorize]
    public async Task<IActionResult> Index()
    {
        var api = httpClientFactory.CreateClient(AuthConstants.ApiClient);
        var songs = await api.GetFromJsonAsync<List<SongListDto>>("api/songs") ?? [];
        return View(songs);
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