using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SoundWave.Dto.Auth;
using SoundWave.WebUI.Helpers;

namespace SoundWave.WebUI.Controllers;

public class AuthController(IHttpClientFactory httpClientFactory) : Controller
{
    private HttpClient Api => httpClientFactory.CreateClient(AuthConstants.ApiClient);

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginDto dto, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
            return View(dto);

        var response = await Api.PostAsJsonAsync("api/auth/login", dto);
        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
            return View(dto);
        }

        var token = await response.Content.ReadFromJsonAsync<TokenResponseDto>();

        // Token'ı JavaScript'in okuyamayacağı güvenli bir cookie'ye koy
        Response.Cookies.Append(AuthConstants.TokenCookie, token!.Token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = token.Expiration
        });

        if (Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var response = await Api.PostAsJsonAsync("api/auth/register", dto);
        if (!response.IsSuccessStatusCode)
        {
            List<string>? errors = null;
            try { errors = await response.Content.ReadFromJsonAsync<List<string>>(); }
            catch (JsonException) { }

            foreach (var error in errors ?? ["Kayıt sırasında bir hata oluştu."])
                ModelState.AddModelError(string.Empty, error);

            return View(dto);
        }

        TempData["Message"] = "Kayıt başarılı! Şimdi giriş yapabilirsin.";
        return RedirectToAction(nameof(Login));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        Response.Cookies.Delete(AuthConstants.TokenCookie);
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}