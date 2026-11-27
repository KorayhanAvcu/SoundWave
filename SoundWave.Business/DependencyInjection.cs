using Microsoft.Extensions.DependencyInjection;
using SoundWave.Business.Services.AuthServices;
using SoundWave.Business.Services.SongServices;
using SoundWave.Business.Services.TokenServices;

namespace SoundWave.Business;

public static class DependencyInjection
{
    public static IServiceCollection AddBusiness(this IServiceCollection services)
    {
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ISongService, SongService>();

        return services;
    }
}
