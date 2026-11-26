using System.ComponentModel.DataAnnotations;
using SoundWave.Shared.Enums;

namespace SoundWave.Dto.Auth;

public class RegisterDto
{
    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [Display(Name = "Kullanıcı Adı")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Password { get; set; } = string.Empty;

    [EnumDataType(typeof(SubscriptionLevel), ErrorMessage = "Geçerli bir paket seçin.")]
    [Display(Name = "Paket")]
    public SubscriptionLevel Package { get; set; } = SubscriptionLevel.Free;
}