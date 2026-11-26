using CampusFind.Core.Entities;
using CampusFind.Core.Interfaces;
using CampusFind.Web.ViewModels.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CampusFind.Web.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly IStatsService _stats;
    private readonly IItemService _items;
    private readonly IClaimService _claims;
    private readonly INotificationService _notifications;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardController(
        IStatsService stats,
        IItemService items,
        IClaimService claims,
        INotificationService notifications,
        UserManager<ApplicationUser> userManager)
    {
        _stats = stats;
        _items = items;
        _claims = claims;
        _notifications = notifications;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var userId = user.Id;
        var reports = await _items.GetUserReportsAsync(userId, 1, 5);

        var model = new StudentDashboardViewModel
        {
            StudentName = user.FullName,
            Stats = await _stats.GetStudentStatsAsync(userId),
            RecentReports = reports.Items,
            RecentClaims = (await _claims.GetUserClaimsAsync(userId)).Take(5).ToList(),
            RecentNotifications = await _notifications.GetRecentAsync(userId, 5)
        };

        return View(model);
    }
}
