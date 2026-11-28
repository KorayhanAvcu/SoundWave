using SoundWave.Dto.Auth;
using SoundWave.Entity.Entities;

namespace SoundWave.Business.Services.TokenServices
{
    public interface ITokenService
    {
        TokenResponseDto CreateToken(AppUser user, IEnumerable<string> roles);
    }
}
