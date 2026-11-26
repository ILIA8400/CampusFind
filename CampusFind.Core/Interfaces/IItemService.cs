using CampusFind.Core.Entities;
using CampusFind.Core.Models;

namespace CampusFind.Core.Interfaces;

/// <summary>Business operations for lost and found item reports.</summary>
public interface IItemService
{
    /// <summary>Public browsing: only Published items, with search, filters, sorting and paging.</summary>
    Task<PagedResult<LostFoundItem>> SearchPublishedAsync(ItemSearchQuery query);

    /// <summary>Admin management: all items regardless of status.</summary>
    Task<PagedResult<LostFoundItem>> AdminSearchAsync(AdminItemSearchQuery query);

    /// <summary>All reports created by a user, newest first.</summary>
    Task<PagedResult<LostFoundItem>> GetUserReportsAsync(string userId, int page, int pageSize = 10);

    /// <summary>The most recent published items, for the homepage.</summary>
    Task<IReadOnlyList<LostFoundItem>> GetRecentPublishedAsync(int count);

    /// <summary>Fetch an item visible on the public site (Published, Claimed or Returned).</summary>
    Task<LostFoundItem?> GetPublicItemAsync(int id);

    /// <summary>Fetch any item by id, including related data.</summary>
    Task<LostFoundItem?> GetItemAsync(int id);

    /// <summary>Create a new report. New reports always start in Pending status.</summary>
    Task<ServiceResult> CreateAsync(LostFoundItem item);

    /// <summary>Update an existing report after verifying the caller is allowed to.</summary>
    Task<ServiceResult> UpdateAsync(LostFoundItem item, string userId, bool isAdmin);

    /// <summary>Delete a report after verifying the caller is allowed to.</summary>
    Task<ServiceResult> DeleteAsync(int id, string userId, bool isAdmin);

    /// <summary>Approve a Pending or Rejected report so it becomes Published.</summary>
    Task<ServiceResult> ApproveAsync(int id);

    /// <summary>Reject a Pending report.</summary>
    Task<ServiceResult> RejectAsync(int id, string? note);

    /// <summary>Close a Published item (resolved or outdated).</summary>
    Task<ServiceResult> CloseAsync(int id);

    /// <summary>Mark a Claimed item as Returned to its owner.</summary>
    Task<ServiceResult> MarkReturnedAsync(int id);

    /// <summary>Distinct locations used by published items, for the browse filter.</summary>
    Task<IReadOnlyList<string>> GetLocationsAsync();
}
