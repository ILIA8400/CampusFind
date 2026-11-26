using CampusFind.Core.Entities;

namespace CampusFind.Web.ViewModels.Notifications;

/// <summary>Navigation bar notification bell data.</summary>
public class NotificationBellViewModel
{
    public int UnreadCount { get; set; }

    public IReadOnlyList<Notification> Recent { get; set; } = Array.Empty<Notification>();
}
