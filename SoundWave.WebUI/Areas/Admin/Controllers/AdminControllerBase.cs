using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoundWave.Shared.Authorization;
using SoundWave.WebUI.Helpers;

namespace SoundWave.WebUI.Areas.Admin.Controllers;

// Tüm admin controller'ları bundan türer:
// [Area] → URL /Admin/... olur, [Authorize] → sadece Admin rolü girer
[Area("Admin")]
[Authorize(Roles = AppRoles.Admin)]
[AutoValidateAntiforgeryToken]
public abstract class AdminControllerBase(IHttpClientFactory httpClientFactory) : Controller
{
    // Cookie'deki token'ı otomatik ekleyen API istemcisi
    protected HttpClient Api => httpClientFactory.CreateClient(AuthConstants.ApiClient);
}
