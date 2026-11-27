using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoundWave.Dto.Songs;
using SoundWave.Shared.Authorization;
using SoundWave.WebUI.Helpers;

namespace SoundWave.WebUI.Controllers;

[Authorize]
public class SongController(IHttpClientFactory httpClientFactory) : Controller
{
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
}