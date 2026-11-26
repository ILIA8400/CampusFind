using CampusFind.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusFind.Web.Controllers;

[Authorize]
public class NotificationsController : Controller
{
    private readonly INotificationService _notifications;

    public NotificationsController(INotificationService notifications)
    {
        _notifications = notifications;
    }

    private string CurrentUserId => User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var notifications = await _notifications.GetAllAsync(CurrentUserId);
        return View(notifications);
    }

    /// <summary>JSON endpoint used by the navbar polling script.</summary>
    [HttpGet]
    public async Task<IActionResult> Count()
    {
        var count = await _notifications.GetUnreadCountAsync(CurrentUserId);
        return Json(new { count });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRead(int id)
    {
        await _notifications.MarkReadAsync(id, CurrentUserId);

        if (Request.Headers.XRequestedWith == "XMLHttpRequest")
        {
            return Json(new { success = true });
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllRead()
    {
        await _notifications.MarkAllReadAsync(CurrentUserId);

        if (Request.Headers.XRequestedWith == "XMLHttpRequest")
        {
            return Json(new { success = true });
        }

        TempData["Success"] = "همه اعلان‌ها خوانده‌شده علامت‌گذاری شدند.";
        return RedirectToAction(nameof(Index));
    }
}
