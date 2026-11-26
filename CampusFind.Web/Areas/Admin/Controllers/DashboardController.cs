using CampusFind.Core.Entities;
using CampusFind.Core.Interfaces;
using CampusFind.Web.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusFind.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly IStatsService _stats;
    private readonly IItemService _items;
    private readonly IClaimService _claims;

    public DashboardController(IStatsService stats, IItemService items, IClaimService claims)
    {
        _stats = stats;
        _items = items;
        _claims = claims;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var (lost, found) = await _stats.GetTypeCountsAsync();

        var model = new AdminDashboardViewModel
        {
            Stats = await _stats.GetAdminStatsAsync(),
            StatusDistribution = await _stats.GetStatusDistributionAsync(),
            LostCount = lost,
            FoundCount = found,
            RecentItems = (await _items.AdminSearchAsync(new Core.Models.AdminItemSearchQuery { Page = 1, PageSize = 5 })).Items,
            RecentClaims = (await _claims.AdminSearchAsync(new Core.Models.ClaimSearchQuery { Page = 1, PageSize = 5 })).Items
        };

        return View(model);
    }
}
