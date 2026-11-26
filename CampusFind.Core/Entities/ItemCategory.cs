namespace CampusFind.Core.Entities;

/// <summary>A category used to group lost and found items.</summary>
public class ItemCategory
{
    public int Id { get; set; }

    /// <summary>Unique category name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Optional short description of the category.</summary>
    public string? Description { get; set; }

    /// <summary>UTC timestamp of creation.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<LostFoundItem> Items { get; set; } = new List<LostFoundItem>();
}
