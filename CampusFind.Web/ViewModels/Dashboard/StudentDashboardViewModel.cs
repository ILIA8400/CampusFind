using CampusFind.Core.Entities;
using CampusFind.Core.Models;

namespace CampusFind.Web.ViewModels.Dashboard;

/// <summary>Student dashboard page data.</summary>
public class StudentDashboardViewModel
{
    public string StudentName { get; set; } = string.Empty;

    public StudentDashboardStats Stats { get; set; } = new(0, 0, 0, 0);

    public IReadOnlyList<LostFoundItem> RecentReports { get; set; } = Array.Empty<LostFoundItem>();

    public IReadOnlyList<OwnershipClaim> RecentClaims { get; set; } = Array.Empty<OwnershipClaim>();

    public IReadOnlyList<Notification> RecentNotifications { get; set; } = Array.Empty<Notification>();
}
