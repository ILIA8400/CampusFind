using CampusFind.Infrastructure.Data;
using CampusFind.Core.Enums;
using CampusFind.Core.Interfaces;
using CampusFind.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusFind.Infrastructure.Services;

/// <summary>Aggregated statistics for the homepage and dashboards.</summary>
public class StatsService : IStatsService
{
    private readonly ApplicationDbContext _db;

    public StatsService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<PublicSiteStats> GetPublicStatsAsync()
    {
        var published = _db.Items.AsNoTracking().Where(i => i.Status == ItemStatus.Published);

        var publishedTotal = await published.CountAsync();
        var lostTotal = await published.CountAsync(i => i.Type == ItemType.Lost);
        var foundTotal = await published.CountAsync(i => i.Type == ItemType.Found);
        var returnedTotal = await _db.Items.AsNoTracking().CountAsync(i => i.Status == ItemStatus.Returned);

        return new PublicSiteStats(publishedTotal, lostTotal, foundTotal, returnedTotal);
    }

    public async Task<StudentDashboardStats> GetStudentStatsAsync(string userId)
    {
        var totalReports = await _db.Items.AsNoTracking().CountAsync(i => i.UserId == userId);
        var pendingReports = await _db.Items.AsNoTracking()
            .CountAsync(i => i.UserId == userId && i.Status == ItemStatus.Pending);
        var publishedReports = await _db.Items.AsNoTracking()
            .CountAsync(i => i.UserId == userId && i.Status == ItemStatus.Published);
        var pendingClaims = await _db.Claims.AsNoTracking()
            .CountAsync(c => c.UserId == userId && c.Status == ClaimStatus.Pending);

        return new StudentDashboardStats(totalReports, pendingReports, publishedReports, pendingClaims);
    }

    public async Task<AdminDashboardStats> GetAdminStatsAsync()
    {
        var totalUsers = await _db.Users.AsNoTracking().CountAsync();
        var totalItems = await _db.Items.AsNoTracking().CountAsync();
        var pendingItems = await _db.Items.AsNoTracking().CountAsync(i => i.Status == ItemStatus.Pending);
        var publishedItems = await _db.Items.AsNoTracking().CountAsync(i => i.Status == ItemStatus.Published);
        var pendingClaims = await _db.Claims.AsNoTracking().CountAsync(c => c.Status == ClaimStatus.Pending);
        var returnedItems = await _db.Items.AsNoTracking().CountAsync(i => i.Status == ItemStatus.Returned);

        return new AdminDashboardStats(totalUsers, totalItems, pendingItems, publishedItems, pendingClaims, returnedItems);
    }

    public async Task<IReadOnlyList<StatusCount>> GetStatusDistributionAsync()
    {
        return await _db.Items
            .AsNoTracking()
            .GroupBy(i => i.Status)
            .Select(g => new StatusCount(g.Key.ToString(), g.Count()))
            .ToListAsync();
    }

    public async Task<(int Lost, int Found)> GetTypeCountsAsync()
    {
        var lost = await _db.Items.AsNoTracking().CountAsync(i => i.Type == ItemType.Lost);
        var found = await _db.Items.AsNoTracking().CountAsync(i => i.Type == ItemType.Found);
        return (lost, found);
    }
}
