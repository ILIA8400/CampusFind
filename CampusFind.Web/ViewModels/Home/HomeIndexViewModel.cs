using CampusFind.Core.Entities;
using CampusFind.Core.Models;

namespace CampusFind.Web.ViewModels.Home;

/// <summary>Data for the public homepage.</summary>
public class HomeIndexViewModel
{
    public PublicSiteStats Stats { get; set; } = new(0, 0, 0, 0);

    public IReadOnlyList<LostFoundItem> RecentItems { get; set; } = Array.Empty<LostFoundItem>();
}
