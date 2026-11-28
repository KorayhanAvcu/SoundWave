using Microsoft.AspNetCore.Mvc;
using SoundWave.Dto.Admin;
using SoundWave.Shared.Enums;
using SoundWave.Shared.Extensions;

namespace SoundWave.WebUI.Areas.Admin.Controllers;

public class UsersController(IHttpClientFactory httpClientFactory) : AdminControllerBase(httpClientFactory)
{
    // /Admin/Users
    public async Task<IActionResult> Index()
    {
        var users = await Api.GetFromJsonAsync<List<AdminUserDto>>("api/admin/users") ?? [];
        return View(users);
    }

    [HttpPost]
    public async Task<IActionResult> ChangePackage(int id, string userName, SubscriptionLevel package)
    {
        var response = await Api.PutAsJsonAsync($"api/admin/users/{id}/package", new ChangePackageDto { Package = package });

        // Not: kullanıcının yeni paketi, bir sonraki girişinde token'ına yazılır
        TempData["Message"] = response.IsSuccessStatusCode
            ? $"{userName} artık {package.GetDisplayName()} pakette. Değişiklik, bir sonraki girişinde geçerli olur."
            : $"{userName} için paket değiştirilemedi.";

        return RedirectToAction(nameof(Index));
    }
}
