using SoundWave.Shared.Enums;
using SoundWave.WebUI.Controllers;

namespace SoundWave.WebUI.Helpers;

public static class LevelUi
{
    // Şarkının seviyesine göre hangi action'a gidileceği
    public static string ListenAction(SubscriptionLevel level) => level switch
    {
        SubscriptionLevel.Free => nameof(SongController.ListenFree),
        SubscriptionLevel.Standard => nameof(SongController.ListenStandard),
        SubscriptionLevel.Premium => nameof(SongController.ListenPremium),
        _ => nameof(SongController.ListenHiFi)
    };

    // CSS'teki renk sınıfı: tier-free, tier-standard, tier-premium, tier-diamond
    public static string TierClass(SubscriptionLevel level) =>
        $"tier-{level.ToString().ToLowerInvariant()}";

    // Case'teki erişim matrisinden gelen kalite açıklaması
    public static string Quality(SubscriptionLevel level) => level switch
    {
        SubscriptionLevel.Free => "64 kbps, reklamlı",
        SubscriptionLevel.Standard => "128 kbps, reklamsız",
        SubscriptionLevel.Premium => "320 kbps ve klipler",
        _ => "Hi-Fi FLAC ve stüdyo kayıtları"
    };

    // Dalga formu çubuk yükseklikleri (%).
    // Paket yükseldikçe çubuk sayısı artar: ses kalitesinin görsel karşılığı.
    public static int[] Waveform(int seed, SubscriptionLevel level)
    {
        var count = level switch
        {
            SubscriptionLevel.Free => 16,
            SubscriptionLevel.Standard => 28,
            SubscriptionLevel.Premium => 44,
            _ => 64
        };

        // Aynı şarkı her seferinde aynı dalgayı çizsin diye sabit seed
        var random = new Random(seed * 7919 + (int)level);
        var bars = new int[count];

        for (var i = 0; i < count; i++)
        {
            var envelope = Math.Sin(Math.PI * (i + 0.5) / count);   // ortası yüksek, uçları alçak
            var noise = 0.35 + 0.65 * random.NextDouble();
            bars[i] = (int)Math.Round(15 + 85 * noise * (0.45 + 0.55 * envelope));
        }

        return bars;
    }
}
