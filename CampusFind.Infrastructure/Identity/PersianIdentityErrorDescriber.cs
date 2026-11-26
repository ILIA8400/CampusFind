using Microsoft.AspNetCore.Identity;

namespace CampusFind.Infrastructure.Identity;

/// <summary>
/// Persian translations for all ASP.NET Core Identity validation errors
/// (password rules, duplicate emails, lockout, etc.).
/// </summary>
public class PersianIdentityErrorDescriber : IdentityErrorDescriber
{
    public override IdentityError DefaultError()
        => new() { Code = nameof(DefaultError), Description = "خطای ناشناخته‌ای رخ داد." };

    public override IdentityError ConcurrencyFailure()
        => new() { Code = nameof(ConcurrencyFailure), Description = "این حساب به‌تازگی توسط کاربر دیگری تغییر کرده است. تغییرات خود را دوباره اعمال کنید." };

    public override IdentityError DuplicateEmail(string email)
        => new() { Code = nameof(DuplicateEmail), Description = $" رایانامه «{email}» قبلاً استفاده شده است." };

    public override IdentityError DuplicateUserName(string userName)
        => new() { Code = nameof(DuplicateUserName), Description = $"این نام کاربری «{userName}» قبلاً استفاده شده است." };

    public override IdentityError DuplicateRoleName(string role)
        => new() { Code = nameof(DuplicateRoleName), Description = $"نقش «{role}» قبلاً وجود دارد." };

    public override IdentityError InvalidEmail(string? email)
        => new() { Code = nameof(InvalidEmail), Description = "نشانی رایانامه نامعتبر است." };

    public override IdentityError InvalidUserName(string? userName)
        => new() { Code = nameof(InvalidUserName), Description = "نام کاربری نامعتبر است و فقط می‌تواند شامل حروف و ارقام باشد." };

    public override IdentityError InvalidRoleName(string? role)
        => new() { Code = nameof(InvalidRoleName), Description = "نام نقش نامعتبر است." };

    public override IdentityError InvalidToken()
        => new() { Code = nameof(InvalidToken), Description = "توکن نامعتبر است." };

    public override IdentityError LoginAlreadyAssociated()
        => new() { Code = nameof(LoginAlreadyAssociated), Description = "یک کاربر با این اطلاعات ورود از قبل وجود دارد." };

    public override IdentityError PasswordMismatch()
        => new() { Code = nameof(PasswordMismatch), Description = "رمز عبور نادرست است." };

    public override IdentityError PasswordTooShort(int length)
        => new() { Code = nameof(PasswordTooShort), Description = $"رمز عبور باید حداقل {length} کاراکتر باشد." };

    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars)
        => new() { Code = nameof(PasswordRequiresUniqueChars), Description = $"رمز عبور باید حداقل {uniqueChars} کاراکتر متفاوت داشته باشد." };

    public override IdentityError PasswordRequiresNonAlphanumeric()
        => new() { Code = nameof(PasswordRequiresNonAlphanumeric), Description = "رمز عبور باید حداقل یک کاراکتر ویژه (مانند @، #، $) داشته باشد." };

    public override IdentityError PasswordRequiresDigit()
        => new() { Code = nameof(PasswordRequiresDigit), Description = "رمز عبور باید حداقل یک رقم داشته باشد." };

    public override IdentityError PasswordRequiresLower()
        => new() { Code = nameof(PasswordRequiresLower), Description = "رمز عبور باید حداقل یک حرف کوچک انگلیسی داشته باشد." };

    public override IdentityError PasswordRequiresUpper()
        => new() { Code = nameof(PasswordRequiresUpper), Description = "رمز عبور باید حداقل یک حرف بزرگ انگلیسی داشته باشد." };

    public override IdentityError RecoveryCodeRedemptionFailed()
        => new() { Code = nameof(RecoveryCodeRedemptionFailed), Description = "بازیابی کد ناموفق بود." };

    public override IdentityError UserAlreadyHasPassword()
        => new() { Code = nameof(UserAlreadyHasPassword), Description = "این کاربر از قبل رمز عبور دارد." };

    public override IdentityError UserAlreadyInRole(string role)
        => new() { Code = nameof(UserAlreadyInRole), Description = $"این کاربر از قبل نقش «{role}» را دارد." };

    public override IdentityError UserNotInRole(string role)
        => new() { Code = nameof(UserNotInRole), Description = $"این کاربر نقش «{role}» را ندارد." };

    public override IdentityError UserLockoutNotEnabled()
        => new() { Code = nameof(UserLockoutNotEnabled), Description = "قفل کردن حساب برای این کاربر فعال نیست." };
}
