using Microsoft.AspNetCore.Identity;
using SoundWave.Business.Services.TokenServices;
using SoundWave.Dto.Auth;
using SoundWave.Entity.Entities;
using SoundWave.Shared.Enums;

namespace SoundWave.Business.Services.AuthServices;

public class AuthService(UserManager<AppUser> userManager, ITokenService tokenService) : IAuthService
{
    public async Task<TokenResponseDto?> LoginAsync(LoginDto dto)
    {
        // 1. Bu e-postayla bir kullanıcı var mı?
        var user = await userManager.FindByEmailAsync(dto.Email);
        if (user is null)
            return null;

        // 2. Şifre doğru mu?
        var passwordOk = await userManager.CheckPasswordAsync(user, dto.Password);
        if (!passwordOk)
            return null;

        // 3. Kullanıcının rolleri (paketi + varsa Admin)
        var roles = await userManager.GetRolesAsync(user);
        if (roles.Count == 0)
            roles = [nameof(SubscriptionLevel.Free)];

        // 4. Bilekliği üret ve ver
        return tokenService.CreateToken(user, roles);
    }

    public async Task<IdentityResult> RegisterAsync(RegisterDto dto)
    {
        // 1. Kullanıcıyı oluştur (şifreyi Identity hash'leyerek kaydeder)
        var user = new AppUser { UserName = dto.UserName, Email = dto.Email };
        var result = await userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
            return result;

        // 2. Seçtiği pakete ait role ekle
        return await userManager.AddToRoleAsync(user, dto.Package.ToString());
    }
}