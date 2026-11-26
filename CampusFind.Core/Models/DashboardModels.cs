namespace CampusFind.Core.Models;

/// <summary>Statistics shown on the public homepage.</summary>
public record PublicSiteStats(int PublishedTotal, int LostTotal, int FoundTotal, int ReturnedTotal);

/// <summary>Summary cards for the student dashboard.</summary>
public record StudentDashboardStats(
    int TotalReports,
    int PendingReports,
    int PublishedReports,
    int PendingClaims);

/// <summary>Summary cards for the admin dashboard.</summary>
public record AdminDashboardStats(
    int TotalUsers,
    int TotalItems,
    int PendingItems,
    int PublishedItems,
    int PendingClaims,
    int ReturnedItems);

/// <summary>A named count used for dashboard charts.</summary>
public record StatusCount(string Status, int Count);
