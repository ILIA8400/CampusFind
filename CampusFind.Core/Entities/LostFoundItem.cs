using CampusFind.Core.Enums;

namespace CampusFind.Core.Entities;

/// <summary>A lost or found item report.</summary>
public class LostFoundItem
{
    public int Id { get; set; }

    /// <summary>Short item title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Detailed description of the item.</summary>
    public string Description { get; set; } = string.Empty;

    public int CategoryId { get; set; }
    public ItemCategory? Category { get; set; }

    /// <summary>Lost or Found.</summary>
    public ItemType Type { get; set; }

    /// <summary>Location where the item was lost or found.</summary>
    public string Location { get; set; } = string.Empty;

    /// <summary>Date when the item was lost or found.</summary>
    public DateTime EventDate { get; set; }

    /// <summary>Relative path of the uploaded image inside wwwroot, if any.</summary>
    public string? ImagePath { get; set; }

    public ItemStatus Status { get; set; } = ItemStatus.Pending;

    /// <summary>User who created the report.</summary>
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    /// <summary>UTC creation timestamp.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>UTC last modification timestamp.</summary>
    public DateTime? UpdatedAt { get; set; }

    public ICollection<OwnershipClaim> Claims { get; set; } = new List<OwnershipClaim>();
}
