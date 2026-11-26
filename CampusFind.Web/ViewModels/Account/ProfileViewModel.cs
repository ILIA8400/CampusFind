using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace CampusFind.Web.ViewModels.Account;

/// <summary>Basic profile information edit form.</summary>
public class ProfileViewModel
{
    [Display(Name = "رایانامه")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "لطفاً نام و نام خانوادگی خود را وارد کنید.")]
    [StringLength(100, ErrorMessage = "نام و نام خانوادگی باید حداکثر {1} کاراکتر باشد.")]
    [Display(Name = "نام و نام خانوادگی")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "لطفاً شماره دانشجویی خود را وارد کنید.")]
    [StringLength(20, ErrorMessage = "شماره دانشجویی باید حداکثر {1} کاراکتر باشد.")]
    [Remote(action: "CheckStudentNumber", controller: "Account", HttpMethod = "GET", AdditionalFields = "Email",
        ErrorMessage = "این شماره دانشجویی قبلاً ثبت شده است.")]
    [Display(Name = "شماره دانشجویی")]
    public string StudentNumber { get; set; } = string.Empty;

    [Display(Name = "تاریخ عضویت")]
    public string? MemberSince { get; set; }
}
