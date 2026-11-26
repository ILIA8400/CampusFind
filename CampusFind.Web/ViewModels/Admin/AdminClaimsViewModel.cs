using CampusFind.Core.Entities;
using CampusFind.Core.Enums;
using CampusFind.Core.Models;

namespace CampusFind.Web.ViewModels.Admin;

/// <summary>Admin claim management table page data.</summary>
public class AdminClaimsViewModel
{
    public string? Search { get; set; }

    public ClaimStatus? Status { get; set; }

    public PagedResult<OwnershipClaim> Claims { get; set; } = new(Array.Empty<OwnershipClaim>(), 1, 10, 0);
}

/// <summary>Admin claim review form.</summary>
public class ClaimReviewViewModel
{
    [System.ComponentModel.DataAnnotations.StringLength(1000,
        ErrorMessage = "یادداشت مدیر باید حداکثر {1} کاراکتر باشد.")]
    public string? AdminNote { get; set; }
}
