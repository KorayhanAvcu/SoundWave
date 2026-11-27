using Microsoft.AspNetCore.Mvc;
using SoundWave.Business.Services.AuthServices;
using SoundWave.Dto.Auth;

namespace SoundWave.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var token = await authService.LoginAsync(dto);

        if (token is null)
            return Unauthorized("E-posta veya şifre hatalı.");

        return Ok(token);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var result = await authService.RegisterAsync(dto);

        if (!result.Succeeded)
            return BadRequest(result.Errors.Select(e => e.Description));

        return Ok();
    }
}