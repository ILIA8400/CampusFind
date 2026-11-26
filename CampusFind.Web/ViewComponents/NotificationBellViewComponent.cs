using CampusFind.Core.Interfaces;
using CampusFind.Web.ViewModels.Notifications;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CampusFind.Web.ViewComponents;

/// <summary>Navbar notification bell with unread count and a recent-items dropdown.</summary>
public class NotificationBellViewComponent : ViewComponent
{
    private readonly INotificationService _notifications;

    public NotificationBellViewComponent(INotificationService notifications)
    {
        _notifications = notifications;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var identity = UserClaimsPrincipal.Identity;
        if (identity is not { IsAuthenticated: true })
        {
            return Content(string.Empty);
        }

        var userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
        {
            return Content(string.Empty);
        }

        var model = new NotificationBellViewModel
        {
            UnreadCount = await _notifications.GetUnreadCountAsync(userId),
            Recent = await _notifications.GetRecentAsync(userId, 5)
        };

        return View(model);
    }
}
