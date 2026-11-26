using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SoundWave.DataAccess.Context;
using SoundWave.Entity.Entities;

namespace SoundWave.DataAccess;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("SoundWaveConnection")));

        // AddIdentityCore cookie şeması eklemez; kimlik doğrulama JWT ile yapılacak.
        services.AddIdentityCore<AppUser>(options => options.User.RequireUniqueEmail = true)
            .AddRoles<AppRole>()
            .AddEntityFrameworkStores<AppDbContext>();

        return services;
    }
}
