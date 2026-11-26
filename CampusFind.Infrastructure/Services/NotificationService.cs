using CampusFind.Infrastructure.Data;
using CampusFind.Core.Entities;
using CampusFind.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CampusFind.Infrastructure.Services;

/// <summary>Database-backed in-application notifications.</summary>
public class NotificationService : INotificationService
{
    private readonly ApplicationDbContext _db;

    public NotificationService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<int> GetUnreadCountAsync(string userId)
    {
        return await _db.Notifications
            .AsNoTracking()
            .CountAsync(n => n.UserId == userId && !n.IsRead);
    }

    public async Task<IReadOnlyList<Notification>> GetRecentAsync(string userId, int take)
    {
        return await _db.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(take)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Notification>> GetAllAsync(string userId, int max = 100)
    {
        return await _db.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(max)
            .ToListAsync();
    }

    public async Task MarkReadAsync(int notificationId, string userId)
    {
        var notification = await _db.Notifications
            .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId);

        if (notification is not null && !notification.IsRead)
        {
            notification.IsRead = true;
            await _db.SaveChangesAsync();
        }
    }

    public async Task MarkAllReadAsync(string userId)
    {
        await _db.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
    }

    public async Task NotifyAsync(string userId, string title, string message, int? relatedItemId = null, int? relatedClaimId = null)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return;
        }

        _db.Notifications.Add(new Notification
        {
            UserId = userId,
            Title = title,
            Message = message,
            IsRead = false,
            CreatedAt = DateTime.UtcNow,
            RelatedItemId = relatedItemId,
            RelatedClaimId = relatedClaimId
        });

        await _db.SaveChangesAsync();
    }
}
