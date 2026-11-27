using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SoundWave.DataAccess.Context;
using SoundWave.Entity.Entities;
using SoundWave.Shared.Enums;

namespace SoundWave.DataAccess.Seed;

// Tüm parçalar Creative Commons lisanslıdır (gerçek sanatçılar, serbest kullanım):
//  - Kevin MacLeod  → incompetech.com,  CC BY 4.0
//  - Lee Rosevere   → archive.org,      CC BY 4.0
//  - Komiku         → archive.org,      CC0 (kamu malı)
//  - Chris Zabriskie→ archive.org,      CC BY 3.0
public static class DataSeeder
{
    // Yalnızca yerel test kullanıcıları için.
    private const string TestPassword = "SoundWave1!";

    private const string IncompetechUrl = "https://incompetech.com/music/royalty-free/mp3-royaltyfree/";
    private const string ArchiveUrl = "https://archive.org/download/";
    private const string ArchiveImageUrl = "https://archive.org/services/img/";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<AppRole>>();
        var userManager = services.GetRequiredService<UserManager<AppUser>>();
        var context = services.GetRequiredService<AppDbContext>();

        // Veritabanı yoksa oluşturur, bekleyen migration'ları uygular.
        await context.Database.MigrateAsync();

        await SeedRolesAndUsersAsync(roleManager, userManager);
        await SeedMusicAsync(context);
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

    // 4 sanatçı, her birinin 1 albümü, her albümde 3 şarkı (her seviyeden 3 şarkı)
    private static async Task SeedMusicAsync(AppDbContext context)
    {
        if (await context.Artists.AnyAsync())
            return;

        // Seviye 1 – Free
        var kevin = new Artist
        {
            Name = "Kevin MacLeod",
            ImageUrl = Avatar("Kevin MacLeod"),
            Bio = "Amerikalı besteci. Binlerce telifsiz parçasıyla film, oyun ve YouTube dünyasının en çok kullanılan müzisyenlerinden biri.",
            Albums =
            [
                new Album
                {
                    Title = "Royalty Free Classics",
                    CoverImageUrl = "https://picsum.photos/seed/kevinmacleod/300",
                    ReleaseYear = 2014,
                    Songs =
                    [
                        Song(SubscriptionLevel.Free, "Morning", IncompetechUrl + "Morning.mp3", 2, 33),
                        Song(SubscriptionLevel.Free, "Cloud Dancer", IncompetechUrl + "Cloud%20Dancer.mp3", 3, 40),
                        Song(SubscriptionLevel.Free, "Vibing Over Venus", IncompetechUrl + "Vibing%20Over%20Venus.mp3", 6, 51)
                    ]
                }
            ]
        };

        // Seviye 2 – Standard
        const string lee = "leerosevere_musicforpodcasts_5";
        var leeRosevere = new Artist
        {
            Name = "Lee Rosevere",
            ImageUrl = Avatar("Lee Rosevere"),
            Bio = "Kanadalı besteci. Podcast ve belgeseller için yaptığı sakin, melodik parçalarla tanınır.",
            Albums =
            [
                new Album
                {
                    Title = "Music For Podcasts 5",
                    CoverImageUrl = ArchiveImageUrl + lee,
                    ReleaseYear = 2018,
                    Songs =
                    [
                        Song(SubscriptionLevel.Standard, "All the Answers", Archive(lee, "Lee Rosevere - Music For Podcasts 5 - 02 All the Answers.mp3"), 2, 9),
                        Song(SubscriptionLevel.Standard, "Start the Day", Archive(lee, "Lee Rosevere - Music For Podcasts 5 - 05 Start the Day.mp3"), 2, 0),
                        Song(SubscriptionLevel.Standard, "Everywhere", Archive(lee, "Lee Rosevere - Music For Podcasts 5 - 06 Everywhere.mp3"), 2, 1)
                    ]
                }
            ]
        };

        // Seviye 3 – Premium
        const string komikuId = "Komiku-Its_Time_For_Adventure_Vol4";
        var komiku = new Artist
        {
            Name = "Komiku",
            ImageUrl = Avatar("Komiku"),
            Bio = "Fransız besteci. Retro oyun ve chiptune esintili, maceracı parçalarını kamu malı olarak paylaşır.",
            Albums =
            [
                new Album
                {
                    Title = "It's Time For Adventure! Vol. 4",
                    CoverImageUrl = ArchiveImageUrl + komikuId,
                    ReleaseYear = 2018,
                    Songs =
                    [
                        Song(SubscriptionLevel.Premium, "Opening", Archive(komikuId, "Komiku_-_01_-_Opening.mp3"), 2, 1),
                        Song(SubscriptionLevel.Premium, "Every Myths Are True Stories", Archive(komikuId, "Komiku_-_02_-_Every_myths_are_true_stories.mp3"), 3, 34),
                        Song(SubscriptionLevel.Premium, "Fight the Apocalypse, But Before a Quick Nap", Archive(komikuId, "Komiku_-_08_-_Fight_the_apocalypse_but_before_a_quick_nap.mp3"), 3, 16)
                    ]
                }
            ]
        };

        // Seviye 4 – Diamond
        const string zabId = "pandacd-105-vendaface";
        var zabriskie = new Artist
        {
            Name = "Chris Zabriskie",
            ImageUrl = Avatar("Chris Zabriskie"),
            Bio = "Amerikalı besteci. Atmosferik, sinematik ve deneysel elektronik eserleriyle bilinir.",
            Albums =
            [
                new Album
                {
                    Title = "Vendaface",
                    CoverImageUrl = Archive(zabId, "Cover - Vendaface.jpg"),
                    ReleaseYear = 2010,
                    Songs =
                    [
                        Song(SubscriptionLevel.Diamond, "There Are Many Different Kinds of Love", Archive(zabId, "03 - There Are Many Different Kinds of Love.mp3"), 4, 41),
                        Song(SubscriptionLevel.Diamond, "Air Hockey Saloon", Archive(zabId, "05 - Air Hockey Saloon.mp3"), 4, 38),
                        Song(SubscriptionLevel.Diamond, "The Theatrical Poster for Poltergeist III", Archive(zabId, "01 - The Theatrical Poster for Poltergeist III.mp3"), 7, 33)
                    ]
                }
            ]
        };

        context.Artists.AddRange(kevin, leeRosevere, komiku, zabriskie);
        await context.SaveChangesAsync();
    }

    private static Song Song(
        SubscriptionLevel level, string title, string audioUrl, int minutes, int seconds) => new()
    {
        Title = title,
        Duration = new TimeSpan(0, minutes, seconds),
        AudioUrl = audioUrl,
        RequiredLevel = level
    };

    // archive.org dosya linki (boşluk vb. karakterler URL için kodlanır)
    private static string Archive(string itemId, string fileName) =>
        ArchiveUrl + itemId + "/" + Uri.EscapeDataString(fileName);

    // Sanatçı adının baş harflerinden profil görseli
    private static string Avatar(string name) =>
        $"https://ui-avatars.com/api/?name={Uri.EscapeDataString(name)}&size=300&background=random";

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(
                string.Join(", ", result.Errors.Select(e => e.Description)));
    }
}
