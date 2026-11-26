using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SoundWave.DataAccess.Context;
using SoundWave.Entity.Entities;
using SoundWave.Shared.Enums;

namespace SoundWave.DataAccess.Seed;

public static class DataSeeder
{
    // Yalnızca yerel test kullanıcıları için.
    private const string TestPassword = "SoundWave1!";

    // Parçalar: Kevin MacLeod (incompetech.com), CC BY 4.0
    // https://creativecommons.org/licenses/by/4.0/
    private const string AudioBaseUrl = "https://incompetech.com/music/royalty-free/mp3-royaltyfree/";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<AppRole>>();
        var userManager = services.GetRequiredService<UserManager<AppUser>>();
        var context = services.GetRequiredService<AppDbContext>();

        await SeedRolesAndUsersAsync(roleManager, userManager);
        await SeedSongsAsync(context);
    }

    // Her paket için bir rol ve bir kullanıcı
    private static async Task SeedRolesAndUsersAsync(
        RoleManager<AppRole> roleManager, UserManager<AppUser> userManager)
    {
        foreach (var level in Enum.GetValues<SubscriptionLevel>())
        {
            var roleName = level.ToString();

            if (!await roleManager.RoleExistsAsync(roleName))
                EnsureSucceeded(await roleManager.CreateAsync(new AppRole { Name = roleName }));

            var userName = roleName.ToLowerInvariant();
            var email = $"{userName}@soundwave.com";
            var user = await userManager.FindByEmailAsync(email);

            if (user is null)
            {
                user = new AppUser { UserName = userName, Email = email };
                EnsureSucceeded(await userManager.CreateAsync(user, TestPassword));
            }

            if (!await userManager.IsInRoleAsync(user, roleName))
                EnsureSucceeded(await userManager.AddToRoleAsync(user, roleName));
        }
    }

    // Her seviyeden 3 şarkı
    private static async Task SeedSongsAsync(AppDbContext context)
    {
        if (await context.Songs.AnyAsync())
            return;

        List<Song> songs =
        [
            CreateSong(SubscriptionLevel.Free, "Morning", "Morning.mp3", 2, 33),
            CreateSong(SubscriptionLevel.Free, "Evening", "Evening.mp3", 3, 6),
            CreateSong(SubscriptionLevel.Free, "Paradise Found", "Paradise_Found.mp3", 3, 7),

            CreateSong(SubscriptionLevel.Standard, "Goblin Tinker Soldier Spy", "Goblin_Tinker_Soldier_Spy.mp3", 2, 16),
            CreateSong(SubscriptionLevel.Standard, "Sergio's Magic Dustbin", "Sergio's Magic Dustbin.mp3", 2, 31),
            CreateSong(SubscriptionLevel.Standard, "Lord of the Rangs", "Lord of the Rangs.mp3", 1, 32),

            CreateSong(SubscriptionLevel.Premium, "Cloud Dancer", "Cloud Dancer.mp3", 3, 40),
            CreateSong(SubscriptionLevel.Premium, "Brain Dance", "Brain Dance.mp3", 3, 35),
            CreateSong(SubscriptionLevel.Premium, "Galactic Rap", "Galactic Rap.mp3", 2, 22),

            CreateSong(SubscriptionLevel.Diamond, "Mesmerizing Galaxy", "Mesmerizing Galaxy Loop.mp3", 1, 33),
            CreateSong(SubscriptionLevel.Diamond, "Vibing Over Venus", "Vibing Over Venus.mp3", 6, 51),
            CreateSong(SubscriptionLevel.Diamond, "Southern Gothic", "Southern Gothic.mp3", 2, 27)
        ];

        context.Artists.Add(new Artist
        {
            Name = "Kevin MacLeod",
            ImageUrl = "https://picsum.photos/seed/artist/300",
            Bio = "Amerikalı besteci ve müzik yapımcısı.",
            Albums =
            [
                new Album
                {
                    Title = "Incompetech Seçkisi",
                    CoverImageUrl = "https://picsum.photos/seed/album/300",
                    ReleaseYear = 2023,
                    Songs = songs
                }
            ]
        });

        await context.SaveChangesAsync();
    }

    private static Song CreateSong(
        SubscriptionLevel level, string title, string fileName, int minutes, int seconds) => new()
    {
        Title = title,
        Duration = new TimeSpan(0, minutes, seconds),
        AudioUrl = AudioBaseUrl + Uri.EscapeDataString(fileName),
        RequiredLevel = level
    };

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(
                string.Join(", ", result.Errors.Select(e => e.Description)));
    }
}
