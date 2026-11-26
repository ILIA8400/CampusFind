using CampusFind.Core.Entities;
using CampusFind.Core.Models;

namespace CampusFind.Core.Interfaces;

/// <summary>Business operations for ownership claims.</summary>
public interface IClaimService
{
    /// <summary>Submit a new ownership claim for a found item. Revalidates all business rules.</summary>
    Task<ServiceResult> SubmitAsync(int itemId, string userId, string proofDescription);

    Task<IReadOnlyList<OwnershipClaim>> GetUserClaimsAsync(string userId);

    Task<OwnershipClaim?> GetUserClaimAsync(int claimId, string userId);

    Task<OwnershipClaim?> GetClaimAsync(int claimId);

    Task<PagedResult<OwnershipClaim>> AdminSearchAsync(ClaimSearchQuery query);

    Task<IReadOnlyList<OwnershipClaim>> GetItemClaimsAsync(int itemId);

    /// <summary>The caller's active (Pending or Approved) claim for an item, if any.</summary>
    Task<OwnershipClaim?> GetActiveUserClaimForItemAsync(int itemId, string userId);

    /// <summary>Approve a Pending claim. The item becomes Claimed and other Pending claims are auto-rejected.</summary>
    Task<ServiceResult> ApproveAsync(int claimId, string? adminNote);

    /// <summary>Reject a Pending claim. An administrator note is required.</summary>
    Task<ServiceResult> RejectAsync(int claimId, string adminNote);

    Task<ServiceResult> DeleteAsync(int claimId);
}
