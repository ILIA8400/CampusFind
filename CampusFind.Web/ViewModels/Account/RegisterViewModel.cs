using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace CampusFind.Web.ViewModels.Account;

/// <summary>Student registration form.</summary>
public class RegisterViewModel
{
    [Required(ErrorMessage = "لطفاً نام و نام خانوادگی خود را وارد کنید.")]
    [StringLength(100, ErrorMessage = "نام و نام خانوادگی باید حداکثر {1} کاراکتر باشد.")]
    [Display(Name = "نام و نام خانوادگی")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "لطفاً شماره دانشجویی خود را وارد کنید.")]
    [StringLength(20, ErrorMessage = "شماره دانشجویی باید حداکثر {1} کاراکتر باشد.")]
    [Remote(action: "CheckStudentNumber", controller: "Account", HttpMethod = "GET",
        ErrorMessage = "این شماره دانشجویی قبلاً ثبت شده است.")]
    [Display(Name = "شماره دانشجویی")]
    public string StudentNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "لطفاً نشانی رایانامه خود را وارد کنید.")]
    [EmailAddress(ErrorMessage = "لطفاً یک نشانی رایانامه معتبر وارد کنید.")]
    [Remote(action: "CheckEmail", controller: "Account", HttpMethod = "GET",
        ErrorMessage = "حسابی با این رایانامه از قبل وجود دارد.")]
    [Display(Name = "رایانامه")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "لطفاً یک رمز عبور انتخاب کنید.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "رمز عبور باید حداقل {2} کاراکتر باشد.")]
    [DataType(DataType.Password)]
    [Display(Name = "رمز عبور")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "لطفاً تکرار رمز عبور را وارد کنید.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "رمز عبور و تکرار آن یکسان نیستند.")]
    [Display(Name = "تکرار رمز عبور")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
