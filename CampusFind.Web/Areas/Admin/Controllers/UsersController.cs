using CampusFind.Core.Entities;
using CampusFind.Core.Interfaces;
using CampusFind.Core.Models;
using CampusFind.Web.Helpers;
using CampusFind.Web.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusFind.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IStatsService _stats;

    public UsersController(UserManager<ApplicationUser> userManager, IStatsService stats)
    {
        _userManager = userManager;
        _stats = stats;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        page = Math.Max(page, 1);
        var normalized = search?.Trim();

        var query = _userManager.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrEmpty(normalized))
        {
            query = query.Where(u =>
                u.FullName.Contains(normalized) ||
                u.Email!.Contains(normalized) ||
                u.StudentNumber.Contains(normalized));
        }

        var totalCount = await query.CountAsync();
        var users = await query
            .OrderByDescending(u => u.CreatedAt)
            .Skip((page - 1) * 10)
            .Take(10)
            .ToListAsync();

        var roles = new Dictionary<string, string>();
        foreach (var user in users)
        {
            var userRoles = await _userManager.GetRolesAsync(user);
            roles[user.Id] = userRoles.Contains("Admin") ? "Admin" : "Student";
        }

        var model = new AdminUsersViewModel
        {
            Search = search,
            Users = new PagedResult<ApplicationUser>(users, page, 10, totalCount),
            UserRoles = roles
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(string id)
    {
        var user = await _userManager.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        if (user is null)
        {
            return NotFound();
        }

        var stats = await _stats.GetStudentStatsAsync(user.Id);

        var model = new UserDetailsViewModel
        {
            User = user,
            Roles = string.Join(", ", await _userManager.GetRolesAsync(user)),
            ItemCount = stats.TotalReports,
            ClaimCount = stats.PendingClaims
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(string id)
    {
        if (IsSelf(id))
        {
            TempData["Error"] = "نمی‌توانید حساب خودتان را غیرفعال کنید.";
            return RedirectToAction(nameof(Index));
        }

        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            TempData["Error"] = "کاربر پیدا نشد.";
            return RedirectToAction(nameof(Index));
        }

        user.IsActive = !user.IsActive;
        await _userManager.UpdateAsync(user);

        // Invalidate existing sign-in cookies so deactivation takes effect immediately.
        if (!user.IsActive)
        {
            await _userManager.UpdateSecurityStampAsync(user);
        }

        TempData["Success"] = user.IsActive
            ? $"حساب {user.FullName} فعال شد."
            : $"حساب {user.FullName} غیرفعال شد.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(string id, string role)
    {
        if (IsSelf(id))
        {
            TempData["Error"] = "نمی‌توانید نقش خودتان را تغییر دهید.";
            return RedirectToAction(nameof(Index));
        }

        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            TempData["Error"] = "کاربر پیدا نشد.";
            return RedirectToAction(nameof(Index));
        }

        var target = role == "Admin" ? "Admin" : "Student";
        var currentRoles = await _userManager.GetRolesAsync(user);

        await _userManager.RemoveFromRolesAsync(user, currentRoles);
        await _userManager.AddToRoleAsync(user, target);

        TempData["Success"] = $"{user.FullName} اکنون با نقش «{(target == "Admin" ? "مدیر" : "دانشجو")}» ثبت‌شده است.";
        return RedirectToAction(nameof(Index));
    }

    private bool IsSelf(string id) =>
        id == User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value;
}
