using Microsoft.AspNetCore.Identity;

namespace CampusFind.Core.Entities;

/// <summary>Application user extending the default ASP.NET Core Identity user.</summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>User's full display name.</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>Unique university student number.</summary>
    public string StudentNumber { get; set; } = string.Empty;

    /// <summary>UTC timestamp of account creation.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Whether the account is active. Inactive accounts cannot sign in.</summary>
    public bool IsActive { get; set; } = true;
}
