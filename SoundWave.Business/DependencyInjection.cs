using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;
using SoundWave.Business.Mapping;
using SoundWave.Business.Services.AdminServices;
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
        services.AddScoped<IAdminService, AdminService>();

        // Mapster: kuralları kaydet, IMapper'ı DI'a ver.
        // Servisler "new Song()" yazmaz; nesneyi mapper oluşturur.
        var mapsterConfig = TypeAdapterConfig.GlobalSettings;
        MapsterConfig.Register(mapsterConfig);
        services.AddSingleton(mapsterConfig);
        services.AddSingleton<IMapper, Mapper>();

        return services;
    }
}
