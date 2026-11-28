using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using SoundWave.Dto.Common;
using SoundWave.Dto.Songs;
using SoundWave.Shared.Authorization;
using SoundWave.Shared.Enums;
using SoundWave.WebUI.Helpers;
using SoundWave.WebUI.Models;

namespace SoundWave.WebUI.Controllers;

[Authorize]
public class SongController(IHttpClientFactory httpClientFactory) : Controller
{
    private const int PageSize = 10;

    // Tüm şarkılar: /Song?search=komiku&level=Premium&page=2
    // Herkes tüm listeyi görür; kilitli olanlarda "Kilidi aç" çıkar.
    public async Task<IActionResult> Index(string? search, SubscriptionLevel? level, int page = 1)
    {
        var query = new Dictionary<string, string?>
        {
            ["search"] = search?.Trim(),
            ["level"] = level?.ToString(),
            ["page"] = page.ToString(),
            ["pageSize"] = PageSize.ToString()
        };

        // Boş değerleri at, kalanları URL'e güvenli şekilde ekle
        var url = QueryHelpers.AddQueryString("api/songs",
            query.Where(q => !string.IsNullOrEmpty(q.Value)));

        var api = httpClientFactory.CreateClient(AuthConstants.ApiClient);
        var result = await api.GetFromJsonAsync<PagedResult<SongListDto>>(url) ?? new();

        return View(new SongBrowseViewModel
        {
            Result = result,
            Search = search?.Trim(),
            Level = level
        });
    }

    // Seviye 1: Free, Standard, Premium, Diamond
    [Authorize(Policy = SubscriptionPolicies.CanListenFree)]
    public Task<IActionResult> ListenFree(int id) => Listen(id);

    // Seviye 2: Standard, Premium, Diamond
    [Authorize(Policy = SubscriptionPolicies.CanListenStandard)]
    public Task<IActionResult> ListenStandard(int id) => Listen(id);

    // Seviye 3: Premium, Diamond
    [Authorize(Policy = SubscriptionPolicies.CanListenPremium)]
    public Task<IActionResult> ListenPremium(int id) => Listen(id);

    // Seviye 4: sadece Diamond
    [Authorize(Policy = SubscriptionPolicies.CanListenDiamond)]
    public Task<IActionResult> ListenHiFi(int id) => Listen(id);

    private async Task<IActionResult> Listen(int id)
    {
        var api = httpClientFactory.CreateClient(AuthConstants.ApiClient);
        var response = await api.GetAsync($"api/songs/{id}");

        // Örn. Premium kullanıcı Diamond şarkıyı /Song/ListenPremium/10 ile açmaya çalışırsa
        // policy geçer ama API (son kapı) 403 döner
        if (response.StatusCode == HttpStatusCode.Forbidden)
            return RedirectToAction("AccessDenied", "Auth");

        if (!response.IsSuccessStatusCode)
            return NotFound();

        var song = await response.Content.ReadFromJsonAsync<SongPlayDto>();
        return View("Listen", song);
    }

    // POST /Song/Played/5 → player.js, şarkı çalmaya başlayınca fetch ile çağırır.
    // Tarayıcı API'ye doğrudan gidemez (token HttpOnly cookie'de), bu yüzden istek
    // WebUI üzerinden geçer ve BearerTokenHandler token'ı ekler.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Played(int id)
    {
        var api = httpClientFactory.CreateClient(AuthConstants.ApiClient);
        var response = await api.PostAsync($"api/songs/{id}/play", content: null);
        return StatusCode((int)response.StatusCode);
    }
}