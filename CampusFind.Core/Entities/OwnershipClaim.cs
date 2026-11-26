using CampusFind.Core.Enums;

namespace CampusFind.Core.Entities;

/// <summary>An ownership claim submitted by a student for a found item.</summary>
public class OwnershipClaim
{
    public int Id { get; set; }

    public int ItemId { get; set; }
    public LostFoundItem? Item { get; set; }

    /// <summary>User who submitted the claim.</summary>
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    /// <summary>Explanation of why the user owns the item.</summary>
    public string ProofDescription { get; set; } = string.Empty;

    public ClaimStatus Status { get; set; } = ClaimStatus.Pending;

    /// <summary>Administrator's decision explanation.</summary>
    public string? AdminNote { get; set; }

    /// <summary>UTC submission timestamp.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>UTC review timestamp, set when an administrator decides.</summary>
    public DateTime? ReviewedAt { get; set; }
}
