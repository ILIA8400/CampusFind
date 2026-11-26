using CampusFind.Core.Entities;
using CampusFind.Core.Enums;

namespace CampusFind.Core.Models;

/// <summary>A category together with the number of item reports that use it.</summary>
public record CategoryWithCount(ItemCategory Category, int ItemCount);

/// <summary>Centralized business rules for item reports.</summary>
public static class ItemRules
{
    /// <summary>Users may modify their own reports only while Pending or Rejected; admins may always modify.</summary>
    public static bool CanUserModify(LostFoundItem item, string userId, bool isAdmin) =>
        isAdmin || (item.UserId == userId
            && item.Status is ItemStatus.Pending or ItemStatus.Rejected);

    /// <summary>Only Published items are publicly browsable and searchable.</summary>
    public static bool IsPubliclyVisible(ItemStatus status) => status == ItemStatus.Published;

    /// <summary>Statuses a student may transition an item into directly (none; students never change status).</summary>
    public static bool IsValidAdminTransition(ItemStatus current, ItemStatus target) =>
        (current, target) switch
        {
            (ItemStatus.Pending, ItemStatus.Published) => true,
            (ItemStatus.Rejected, ItemStatus.Published) => true,
            (ItemStatus.Pending, ItemStatus.Rejected) => true,
            (ItemStatus.Published, ItemStatus.Closed) => true,
            (ItemStatus.Claimed, ItemStatus.Returned) => true,
            _ => false
        };
}

/// <summary>Centralized business rules for ownership claims.</summary>
public static class ClaimRules
{
    /// <summary>An item is open for new claims only when it is a Published Found report.</summary>
    public static bool ItemAcceptsClaims(LostFoundItem item) =>
        item.Type == ItemType.Found && item.Status == ItemStatus.Published;

    /// <summary>The reporter of an item can never claim their own report.</summary>
    public static bool IsOwnReport(LostFoundItem item, string userId) => item.UserId == userId;
}
