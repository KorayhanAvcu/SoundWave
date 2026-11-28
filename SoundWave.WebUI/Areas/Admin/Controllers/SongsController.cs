using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using SoundWave.Dto.Admin;
using SoundWave.Dto.Common;
using SoundWave.Dto.Songs;
using SoundWave.Shared.Enums;
using SoundWave.WebUI.Models;

namespace SoundWave.WebUI.Areas.Admin.Controllers;

public class SongsController(IHttpClientFactory httpClientFactory) : AdminControllerBase(httpClientFactory)
{
    private const int PageSize = 15;

    // /Admin/Songs?search=...&level=...&page=...
    public async Task<IActionResult> Index(string? search, SubscriptionLevel? level, int page = 1)
    {
        var query = new Dictionary<string, string?>
        {
            ["search"] = search?.Trim(),
            ["level"] = level?.ToString(),
            ["page"] = page.ToString(),
            ["pageSize"] = PageSize.ToString()
        };
        var url = QueryHelpers.AddQueryString("api/admin/songs",
            query.Where(q => !string.IsNullOrEmpty(q.Value)));

        var result = await Api.GetFromJsonAsync<PagedResult<SongListDto>>(url) ?? new();

        // Kullanıcı tarafındaki model + Pager ViewComponent aynen kullanılır
        return View(new SongBrowseViewModel { Result = result, Search = search?.Trim(), Level = level });
    }

    public IActionResult Create() => View("Form", new SongSaveDto());

    [HttpPost]
    public async Task<IActionResult> Create(SongSaveDto dto)
    {
        if (!ModelState.IsValid)
            return View("Form", dto);

        var response = await Api.PostAsJsonAsync("api/admin/songs", dto);
        return AfterSave(response, dto, $"“{dto.Title}” eklendi.");
    }

    public async Task<IActionResult> Edit(int id)
    {
        var response = await Api.GetAsync($"api/admin/songs/{id}");
        if (!response.IsSuccessStatusCode)
            return NotFound();

        var dto = await response.Content.ReadFromJsonAsync<SongSaveDto>();
        return View("Form", dto);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, SongSaveDto dto)
    {
        dto.Id = id;
        if (!ModelState.IsValid)
            return View("Form", dto);

        var response = await Api.PutAsJsonAsync($"api/admin/songs/{id}", dto);
        return AfterSave(response, dto, $"“{dto.Title}” güncellendi.");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id, string? title)
    {
        var response = await Api.DeleteAsync($"api/admin/songs/{id}");
        TempData["Message"] = response.IsSuccessStatusCode
            ? $"“{title}” silindi."
            : "Şarkı silinemedi, listeyi yenileyip tekrar dene.";

        return RedirectToAction(nameof(Index));
    }

    // Kaydetme başarılıysa listeye dön, değilse formu hatayla tekrar göster
    private IActionResult AfterSave(HttpResponseMessage response, SongSaveDto dto, string message)
    {
        if (response.IsSuccessStatusCode)
        {
            TempData["Message"] = message;
            return RedirectToAction(nameof(Index));
        }

        ModelState.AddModelError(string.Empty, "Kaydedilemedi. Albümü ve alanları kontrol et.");
        return View("Form", dto);
    }
}
