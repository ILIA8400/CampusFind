using CampusFind.Core.Entities;
using CampusFind.Core.Enums;

namespace CampusFind.Web.ViewModels.Items;

/// <summary>Item details page presentation state, including claim eligibility.</summary>
public class ItemDetailsViewModel
{
    public LostFoundItem Item { get; set; } = null!;

    public bool IsAuthenticated { get; set; }

    public bool IsOwner { get; set; }

    /// <summary>The viewer may submit an ownership claim for this item.</summary>
    public bool CanClaim { get; set; }

    /// <summary>Status of the viewer's existing active claim, if any.</summary>
    public ClaimStatus? UserClaimStatus { get; set; }

    public int? UserClaimId { get; set; }
}
