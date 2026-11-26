using CampusFind.Core.Entities;
using CampusFind.Core.Models;

namespace CampusFind.Web.ViewModels.Admin;

/// <summary>Admin user management table page data.</summary>
public class AdminUsersViewModel
{
    public string? Search { get; set; }

    public PagedResult<ApplicationUser> Users { get; set; } = new(Array.Empty<ApplicationUser>(), 1, 10, 0);

    /// <summary>Role names per user id, used to render role badges.</summary>
    public IReadOnlyDictionary<string, string> UserRoles { get; set; } =
        new Dictionary<string, string>();
}

/// <summary>Admin user details page data.</summary>
public class UserDetailsViewModel
{
    public ApplicationUser User { get; set; } = null!;

    public string Roles { get; set; } = string.Empty;

    public int ItemCount { get; set; }

    public int ClaimCount { get; set; }
}
