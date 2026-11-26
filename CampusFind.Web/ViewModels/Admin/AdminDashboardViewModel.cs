using CampusFind.Core.Entities;
using CampusFind.Core.Models;

namespace CampusFind.Web.ViewModels.Admin;

/// <summary>Admin dashboard page data.</summary>
public class AdminDashboardViewModel
{
    public AdminDashboardStats Stats { get; set; } = new(0, 0, 0, 0, 0, 0);

    public IReadOnlyList<StatusCount> StatusDistribution { get; set; } = Array.Empty<StatusCount>();

    public int LostCount { get; set; }

    public int FoundCount { get; set; }

    public IReadOnlyList<LostFoundItem> RecentItems { get; set; } = Array.Empty<LostFoundItem>();

    public IReadOnlyList<OwnershipClaim> RecentClaims { get; set; } = Array.Empty<OwnershipClaim>();
}
