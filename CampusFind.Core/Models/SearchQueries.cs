using CampusFind.Core.Enums;

namespace CampusFind.Core.Models;

/// <summary>Filtering and paging options for the public item browsing page.</summary>
public class ItemSearchQuery
{
    public string? Search { get; set; }

    public ItemType? Type { get; set; }

    public int? CategoryId { get; set; }

    public string? Location { get; set; }

    /// <summary>"newest" (default) or "oldest".</summary>
    public string? SortBy { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 9;
}

/// <summary>Filtering and paging options for the admin item management table.</summary>
public class AdminItemSearchQuery
{
    public string? Search { get; set; }

    public ItemType? Type { get; set; }

    public ItemStatus? Status { get; set; }

    public int? CategoryId { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}

/// <summary>Filtering and paging options for the admin claim management table.</summary>
public class ClaimSearchQuery
{
    public string? Search { get; set; }

    public ClaimStatus? Status { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}
