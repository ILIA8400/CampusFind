using CampusFind.Core.Models;

namespace CampusFind.Core.Interfaces;

/// <summary>Aggregated statistics for the public homepage and the dashboards.</summary>
public interface IStatsService
{
    Task<PublicSiteStats> GetPublicStatsAsync();

    Task<StudentDashboardStats> GetStudentStatsAsync(string userId);

    Task<AdminDashboardStats> GetAdminStatsAsync();

    Task<IReadOnlyList<StatusCount>> GetStatusDistributionAsync();

    Task<(int Lost, int Found)> GetTypeCountsAsync();
}
