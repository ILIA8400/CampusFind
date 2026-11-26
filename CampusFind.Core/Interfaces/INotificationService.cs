using CampusFind.Core.Entities;

namespace CampusFind.Core.Interfaces;

/// <summary>In-application notifications backed by the database.</summary>
public interface INotificationService
{
    Task<int> GetUnreadCountAsync(string userId);

    Task<IReadOnlyList<Notification>> GetRecentAsync(string userId, int take);

    Task<IReadOnlyList<Notification>> GetAllAsync(string userId, int max = 100);

    Task MarkReadAsync(int notificationId, string userId);

    Task MarkAllReadAsync(string userId);

    /// <summary>Create and persist a notification for a user.</summary>
    Task NotifyAsync(string userId, string title, string message, int? relatedItemId = null, int? relatedClaimId = null);
}
