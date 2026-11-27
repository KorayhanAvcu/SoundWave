using Microsoft.AspNetCore.Identity;
using SoundWave.Dto.Auth;

namespace SoundWave.Business.Services.AuthServices;

public interface IAuthService
{
    Task<TokenResponseDto?> LoginAsync(LoginDto dto);
    Task<IdentityResult> RegisterAsync(RegisterDto dto);
}