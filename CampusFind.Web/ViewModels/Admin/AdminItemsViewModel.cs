using CampusFind.Core.Entities;
using CampusFind.Core.Enums;
using CampusFind.Core.Models;

namespace CampusFind.Web.ViewModels.Admin;

/// <summary>Admin item management table page data.</summary>
public class AdminItemsViewModel
{
    public string? Search { get; set; }

    public ItemType? Type { get; set; }

    public ItemStatus? Status { get; set; }

    public int? CategoryId { get; set; }

    public PagedResult<LostFoundItem> Items { get; set; } = new(Array.Empty<LostFoundItem>(), 1, 10, 0);

    public List<ItemCategory> Categories { get; set; } = new();
}
