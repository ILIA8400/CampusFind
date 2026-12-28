using CampusFind.Core.Entities;
using CampusFind.Web.Helpers;
using CampusFind.Web.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusFind.Web.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Dashboard");
        }

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var existing = await _userManager.FindByEmailAsync(model.Email.Trim());
        if (existing is not null)
        {
            ModelState.AddModelError(nameof(model.Email), "حسابی با این رایانامه از قبل وجود دارد.");
            return View(model);
        }

        if (await _userManager.Users.AnyAsync(u => u.StudentNumber == model.StudentNumber.Trim()))
        {
            ModelState.AddModelError(nameof(model.StudentNumber), "این شماره دانشجویی قبلاً ثبت شده است.");
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email.Trim(),
            Email = model.Email.Trim(),
            FullName = model.FullName.Trim(),
            StudentNumber = model.StudentNumber.Trim(),
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // New registrations always receive the Student role; only administrators manage roles.
        await _userManager.AddToRoleAsync(user, "Student");
        await _signInManager.SignInAsync(user, isPersistent: false);

        TempData["Success"] = $"{user.FullName.Split(' ')[0]} عزیز، به کمپوس‌فایند خوش آمدید! حساب شما آماده است.";
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Dashboard");
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email.Trim());

        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "رایانامه یا رمز عبور نادرست است.");
            return View(model);
        }

        if (!user.IsActive)
        {
            ModelState.AddModelError(string.Empty, "این حساب غیرفعال شده است. لطفاً با مدیر سامانه تماس بگیرید.");
            return View(model);
        }

        // Passing lockoutOnFailure protects the account against brute force attempts.
        var result = await _signInManager.PasswordSignInAsync(
            user, model.Password, model.RememberMe, lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "حساب شما موقتاً قفل شده است. لطفاً کمی بعد دوباره امتحان کنید.");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "رایانامه یا رمز عبور نادرست است.");
            }

            return View(model);
        }

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        TempData["Success"] = $"خوش برگشتید، {user.FullName.Split(' ')[0]}!";
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        TempData["Success"] = "از حساب خود خارج شدید.";
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login");
        }

        var model = new ProfileViewModel
        {
            Email = user.Email ?? string.Empty,
            FullName = user.FullName,
            StudentNumber = user.StudentNumber,
            MemberSince = UiHelpers.FormatDate(user.CreatedAt)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Profile(ProfileViewModel model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToAction("Login");
        }

        model.Email = user.Email ?? string.Empty;
        model.MemberSince = UiHelpers.FormatDate(user.CreatedAt);

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var studentNumber = model.StudentNumber.Trim();

        if (await _userManager.Users.AnyAsync(u => u.StudentNumber == studentNumber && u.Id != user.Id))
        {
            ModelState.AddModelError(nameof(model.StudentNumber), "این شماره دانشجویی قبلاً ثبت شده است.");
            return View(model);
        }

        user.FullName = model.FullName.Trim();
        user.StudentNumber = studentNumber;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        await _signInManager.RefreshSignInAsync(user);
        TempData["Success"] = "پروفایل شما به‌روزرسانی شد.";
        return RedirectToAction(nameof(Profile));
    }

    // -----------------------------------------------------------------------
    // Remote validation endpoints used by the registration and profile forms.
    // -----------------------------------------------------------------------

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> CheckStudentNumber(string studentNumber)
    {
        var normalized = studentNumber?.Trim();
        if (string.IsNullOrEmpty(normalized))
        {
            return Json(true);
        }

        var query = _userManager.Users.Where(u => u.StudentNumber == normalized);

        var currentId = _userManager.GetUserId(User);
        if (currentId is not null)
        {
            query = query.Where(u => u.Id != currentId);
        }

        var inUse = await query.AnyAsync();
        return Json(!inUse);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> CheckEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return Json(true);
        }

        var inUse = await _userManager.Users.AnyAsync(u => u.NormalizedEmail == _userManager.NormalizeEmail(email));
        return Json(!inUse);
    }
}
