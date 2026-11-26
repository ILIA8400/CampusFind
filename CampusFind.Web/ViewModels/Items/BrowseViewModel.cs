using CampusFind.Core.Entities;
using CampusFind.Core.Enums;
using CampusFind.Core.Models;

namespace CampusFind.Web.ViewModels.Items;

/// <summary>Search/filter echo state and results for the public browse page.</summary>
public class BrowseViewModel
{
    public string? Search { get; set; }

    public ItemType? Type { get; set; }

    public int? CategoryId { get; set; }

    public string? Location { get; set; }

    /// <summary>"newest" or "oldest".</summary>
    public string? Sort { get; set; }

    public PagedResult<LostFoundItem> Items { get; set; } =
        new(Array.Empty<LostFoundItem>(), 1, 9, 0);

    public List<ItemCategory> Categories { get; set; } = new();

    public List<string> Locations { get; set; } = new();
}
