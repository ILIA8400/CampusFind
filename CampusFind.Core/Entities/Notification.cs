namespace CampusFind.Core.Entities;

/// <summary>An in-application notification message.</summary>
public class Notification
{
    public int Id { get; set; }

    /// <summary>User receiving the notification.</summary>
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public bool IsRead { get; set; }

    /// <summary>UTC creation timestamp.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Optional related item id. Stored without a foreign key on purpose:
    /// notifications are historical messages and must survive item deletion.</summary>
    public int? RelatedItemId { get; set; }

    /// <summary>Optional related claim id. Stored without a foreign key on purpose.</summary>
    public int? RelatedClaimId { get; set; }
}
