using System.ComponentModel.DataAnnotations;

namespace CampusFind.Web.ViewModels.Account;

/// <summary>Login form.</summary>
public class LoginViewModel
{
    [Required(ErrorMessage = "لطفاً نشانی رایانامه خود را وارد کنید.")]
    [EmailAddress(ErrorMessage = "لطفاً یک نشانی رایانامه معتبر وارد کنید.")]
    [Display(Name = "رایانامه")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "لطفاً رمز عبور خود را وارد کنید.")]
    [DataType(DataType.Password)]
    [Display(Name = "رمز عبور")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "مرا به خاطر بسپار")]
    public bool RememberMe { get; set; }
}
