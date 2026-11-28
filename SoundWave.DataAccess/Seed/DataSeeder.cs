using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SoundWave.DataAccess.Context;
using SoundWave.Entity.Entities;
using SoundWave.Shared.Authorization;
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
        await SeedAdminAsync(roleManager, userManager);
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

    // Admin: admin@soundwave.com → "Admin" + "Diamond" rolleri
    // (Diamond: admin paneli dışında tüm şarkıları da dinleyebilsin)
    private static async Task SeedAdminAsync(
        RoleManager<AppRole> roleManager, UserManager<AppUser> userManager)
    {
        if (!await roleManager.RoleExistsAsync(AppRoles.Admin))
            EnsureSucceeded(await roleManager.CreateAsync(new AppRole { Name = AppRoles.Admin }));

        const string email = "admin@soundwave.com";
        var admin = await userManager.FindByEmailAsync(email);

        if (admin is null)
        {
            admin = new AppUser { UserName = "admin", Email = email };
            EnsureSucceeded(await userManager.CreateAsync(admin, TestPassword));
        }

        foreach (var role in new[] { AppRoles.Admin, nameof(SubscriptionLevel.Diamond) })
        {
            if (!await userManager.IsInRoleAsync(admin, role))
                EnsureSucceeded(await userManager.AddToRoleAsync(admin, role));
        }
    }

    // 4 sanatçı, 5 albüm, 58 şarkı:
    // Free 15, Standard 17, Premium 14, Diamond 12 (arama ve sayfalamayı denemek için yeterli)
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
                        Song(SubscriptionLevel.Free, "Morning", IncompetechUrl + "Morning.mp3", 153),
                        Song(SubscriptionLevel.Free, "Cloud Dancer", IncompetechUrl + "Cloud%20Dancer.mp3", 220),
                        Song(SubscriptionLevel.Free, "Vibing Over Venus", IncompetechUrl + "Vibing%20Over%20Venus.mp3", 411),
                        Song(SubscriptionLevel.Free, "Carefree", IncompetechUrl + "Carefree.mp3", 205),
                        Song(SubscriptionLevel.Free, "Wallpaper", IncompetechUrl + "Wallpaper.mp3", 220),
                        Song(SubscriptionLevel.Free, "Sneaky Snitch", IncompetechUrl + "Sneaky%20Snitch.mp3", 137),
                        Song(SubscriptionLevel.Free, "Monkeys Spinning Monkeys", IncompetechUrl + "Monkeys%20Spinning%20Monkeys.mp3", 125),
                        Song(SubscriptionLevel.Free, "Fluffing a Duck", IncompetechUrl + "Fluffing%20a%20Duck.mp3", 67),
                        Song(SubscriptionLevel.Free, "Local Forecast - Elevator", IncompetechUrl + "Local%20Forecast%20-%20Elevator.mp3", 189),
                        Song(SubscriptionLevel.Free, "Pixel Peeker Polka - Faster", IncompetechUrl + "Pixel%20Peeker%20Polka%20-%20faster.mp3", 202),
                        Song(SubscriptionLevel.Free, "Investigations", IncompetechUrl + "Investigations.mp3", 94),
                        Song(SubscriptionLevel.Free, "Life of Riley", IncompetechUrl + "Life%20of%20Riley.mp3", 235),
                        Song(SubscriptionLevel.Free, "Scheming Weasel (Faster)", IncompetechUrl + "Scheming%20Weasel%20faster.mp3", 89),
                        Song(SubscriptionLevel.Free, "Merry Go", IncompetechUrl + "Merry%20Go.mp3", 120),
                        Song(SubscriptionLevel.Free, "Easy Lemon", IncompetechUrl + "Easy%20Lemon.mp3", 126)
                    ]
                }
            ]
        };

        // Seviye 2 – Standard
        const string leeId = "leerosevere_musicforpodcasts_5";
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
                    CoverImageUrl = ArchiveImageUrl + leeId,
                    ReleaseYear = 2018,
                    Songs =
                    [
                        Song(SubscriptionLevel.Standard, "Introducing the Pre-roll", Archive(leeId, "Lee Rosevere - Music For Podcasts 5 - 01 Introducing the Pre-roll.mp3"), 217),
                        Song(SubscriptionLevel.Standard, "All the Answers", Archive(leeId, "Lee Rosevere - Music For Podcasts 5 - 02 All the Answers.mp3"), 129),
                        Song(SubscriptionLevel.Standard, "Thinking It Over", Archive(leeId, "Lee Rosevere - Music For Podcasts 5 - 03 Thinking It Over.mp3"), 84),
                        Song(SubscriptionLevel.Standard, "You're Enough (version a)", Archive(leeId, "Lee Rosevere - Music For Podcasts 5 - 04 You're Enough (version a).mp3"), 96),
                        Song(SubscriptionLevel.Standard, "Start the Day", Archive(leeId, "Lee Rosevere - Music For Podcasts 5 - 05 Start the Day.mp3"), 120),
                        Song(SubscriptionLevel.Standard, "Everywhere", Archive(leeId, "Lee Rosevere - Music For Podcasts 5 - 06 Everywhere.mp3"), 121),
                        Song(SubscriptionLevel.Standard, "Awkward Silences (version a)", Archive(leeId, "Lee Rosevere - Music For Podcasts 5 - 07 Awkward Silences (version a).mp3"), 211),
                        Song(SubscriptionLevel.Standard, "Betrayal", Archive(leeId, "Lee Rosevere - Music For Podcasts 5 - 08 Betrayal.mp3"), 108),
                        Song(SubscriptionLevel.Standard, "I Bet You Wonder Why", Archive(leeId, "Lee Rosevere - Music For Podcasts 5 - 09 I Bet You Wonder Why.mp3"), 112),
                        Song(SubscriptionLevel.Standard, "Knowing the Truth", Archive(leeId, "Lee Rosevere - Music For Podcasts 5 - 10 Knowing the Truth.mp3"), 62),
                        Song(SubscriptionLevel.Standard, "You're Enough (version b)", Archive(leeId, "Lee Rosevere - Music For Podcasts 5 - 11 You're Enough (version b).mp3"), 146),
                        Song(SubscriptionLevel.Standard, "Not My Problem", Archive(leeId, "Lee Rosevere - Music For Podcasts 5 - 12 Not My Problem.mp3"), 142),
                        Song(SubscriptionLevel.Standard, "Decompress", Archive(leeId, "Lee Rosevere - Music For Podcasts 5 - 13 Decompress.mp3"), 244),
                        Song(SubscriptionLevel.Standard, "We'll Figure it Out Together", Archive(leeId, "Lee Rosevere - Music For Podcasts 5 - 14 We'll Figure it Out Together.mp3"), 119),
                        Song(SubscriptionLevel.Standard, "Waiting For the Moment That Never Comes", Archive(leeId, "Lee Rosevere - Music For Podcasts 5 - 15 Waiting For the Moment That Never Comes.mp3"), 120),
                        Song(SubscriptionLevel.Standard, "You're Enough (version c)", Archive(leeId, "Lee Rosevere - Music For Podcasts 5 - 16 You're Enough (version c).mp3"), 146),
                        Song(SubscriptionLevel.Standard, "Awkward Silences (version b)", Archive(leeId, "Lee Rosevere - Music For Podcasts 5 - 17 Awkward Silences (version b).mp3"), 208)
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
                        Song(SubscriptionLevel.Premium, "Opening", Archive(komikuId, "Komiku_-_01_-_Opening.mp3"), 122),
                        Song(SubscriptionLevel.Premium, "Every Myths Are True Stories", Archive(komikuId, "Komiku_-_02_-_Every_myths_are_true_stories.mp3"), 214),
                        Song(SubscriptionLevel.Premium, "Where You Hear the Prayer (McGuffin Theme)", Archive(komikuId, "Komiku_-_03_-_Where_you_hear_the_prayer_McGuffin_theme.mp3"), 117),
                        Song(SubscriptionLevel.Premium, "I Got 99 Broadswords But This One Isn't One (Store's Theme)", Archive(komikuId, "Komiku_-_04_-_I_got_99_broadswords_but_this_one_isnt_one_stores_theme.mp3"), 141),
                        Song(SubscriptionLevel.Premium, "Sorry, I'm Maybe Available in an Other Minor Quest", Archive(komikuId, "Komiku_-_05_-_Sorry_Im_maybe_available_in_an_other_minor_quest__Bonus_Characters_theme.mp3"), 185),
                        Song(SubscriptionLevel.Premium, "Someday I'll Like You, But Before Let Me Rest in My Solitude", Archive(komikuId, "Komiku_-_06_-_Someday_Ill_like_you_but_before_let_me_rest_in_my_solitude_Lonely_characters_theme.mp3"), 169),
                        Song(SubscriptionLevel.Premium, "STOP TALKING AND MOVING (Game's Mascot Theme)", Archive(komikuId, "Komiku_-_07_-_STOP_TALKING_AND_MOVING__Games_Mascotts_theme.mp3"), 117),
                        Song(SubscriptionLevel.Premium, "Fight the Apocalypse, But Before a Quick Nap", Archive(komikuId, "Komiku_-_08_-_Fight_the_apocalypse_but_before_a_quick_nap.mp3"), 196),
                        Song(SubscriptionLevel.Premium, "Run! That Boss Was a Bearing Wall!", Archive(komikuId, "Komiku_-_09_-_Run__That_boss_was_a_bearing_wall_.mp3"), 189),
                        Song(SubscriptionLevel.Premium, "My Hobby: Destroy the Universe, Why? (Evil Characters Theme)", Archive(komikuId, "Komiku_-_10_-_My_hobby_destroy_the_universe_why__Evil_characters_theme.mp3"), 167),
                        Song(SubscriptionLevel.Premium, "Wake Up, Heroic Figure", Archive(komikuId, "Komiku_-_11_-_Wake_up_heroic_figure.mp3"), 177),
                        Song(SubscriptionLevel.Premium, "The Upside Down World", Archive(komikuId, "Komiku_-_12_-_The_Upside_Down_World.mp3"), 193),
                        Song(SubscriptionLevel.Premium, "Nothing Will Grow Here", Archive(komikuId, "Komiku_-_13_-_Nothing_will_grow_here.mp3"), 226),
                        Song(SubscriptionLevel.Premium, "The Ultimate Threat", Archive(komikuId, "Komiku_-_14_-_The_Ultimate_Threat.mp3"), 289)
                    ]
                }
            ]
        };

        // Seviye 4 – Diamond (iki albüm)
        const string vendafaceId = "pandacd-105-vendaface";
        const string directToVideoId = "ChrisZabriskieDirectToVideo";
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
                    CoverImageUrl = ArchiveImageUrl + vendafaceId,
                    ReleaseYear = 2010,
                    Songs =
                    [
                        Song(SubscriptionLevel.Diamond, "The Theatrical Poster for Poltergeist III", Archive(vendafaceId, "01 - The Theatrical Poster for Poltergeist III.mp3"), 453),
                        Song(SubscriptionLevel.Diamond, "Mario Bava Sleeps In a Little Later Than He Expected To", Archive(vendafaceId, "02 - Mario Bava Sleeps In a Little Later Than He Expected To.mp3"), 511),
                        Song(SubscriptionLevel.Diamond, "There Are Many Different Kinds of Love", Archive(vendafaceId, "03 - There Are Many Different Kinds of Love.mp3"), 281),
                        Song(SubscriptionLevel.Diamond, "The Life and Death of a Certain K. Zabriskie, Patriarch", Archive(vendafaceId, "04 - The Life and Death of a Certain K. Zabriskie, Patriarch.mp3"), 932),
                        Song(SubscriptionLevel.Diamond, "Air Hockey Saloon", Archive(vendafaceId, "05 - Air Hockey Saloon.mp3"), 278)
                    ]
                },
                new Album
                {
                    Title = "Direct to Video",
                    CoverImageUrl = ArchiveImageUrl + directToVideoId,
                    ReleaseYear = 2015,
                    Songs =
                    [
                        Song(SubscriptionLevel.Diamond, "Direct to Video", Archive(directToVideoId, "Chris Zabriskie - Direct to Video - 01 Direct to Video.mp3"), 345),
                        Song(SubscriptionLevel.Diamond, "What Does Anybody Know About Anything", Archive(directToVideoId, "Chris Zabriskie - Direct to Video - 02 What Does Anybody Know About Anything.mp3"), 256),
                        Song(SubscriptionLevel.Diamond, "I Don't See the Branches, I See the Leaves", Archive(directToVideoId, "Chris Zabriskie - Direct to Video - 03 I Don't See the Branches, I See the Leaves.mp3"), 616),
                        Song(SubscriptionLevel.Diamond, "I Want to Fall in Love on Snapchat", Archive(directToVideoId, "Chris Zabriskie - Direct to Video - 04 I Want to Fall in Love on Snapchat.mp3"), 245),
                        Song(SubscriptionLevel.Diamond, "But Enough About Me, Bill Paxton", Archive(directToVideoId, "Chris Zabriskie - Direct to Video - 05 But Enough About Me, Bill Paxton.mp3"), 434),
                        Song(SubscriptionLevel.Diamond, "God Be With You Till We Meet Again", Archive(directToVideoId, "Chris Zabriskie - Direct to Video - 06 God Be With You Till We Meet Again.mp3"), 285),
                        Song(SubscriptionLevel.Diamond, "It's Always Too Late to Start Over", Archive(directToVideoId, "Chris Zabriskie - Direct to Video - 07 It's Always Too Late to Start Over.mp3"), 300)
                    ]
                }
            ]
        };

        context.Artists.AddRange(kevin, leeRosevere, komiku, zabriskie);
        await context.SaveChangesAsync();
    }

    private static Song Song(
        SubscriptionLevel level, string title, string audioUrl, int seconds) => new()
    {
        Title = title,
        Duration = TimeSpan.FromSeconds(seconds),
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
