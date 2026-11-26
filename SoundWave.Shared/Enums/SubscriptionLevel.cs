using System.ComponentModel.DataAnnotations;

namespace SoundWave.Shared.Enums;

public enum SubscriptionLevel
{
    [Display(Name = "Ücretsiz")]
    Free = 1,

    [Display(Name = "Standart")]
    Standard = 2,

    [Display(Name = "Premium")]
    Premium = 3,

    [Display(Name = "Elmas")]
    Diamond = 4
}
