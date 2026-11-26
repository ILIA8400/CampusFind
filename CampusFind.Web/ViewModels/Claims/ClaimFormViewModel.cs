using System.ComponentModel.DataAnnotations;
using CampusFind.Core.Enums;

namespace CampusFind.Web.ViewModels.Claims;

/// <summary>Ownership claim submission form.</summary>
public class ClaimFormViewModel
{
    public int ItemId { get; set; }

    /// <summary>Contextual item information shown above the form.</summary>
    public string ItemTitle { get; set; } = string.Empty;

    public string? ItemImage { get; set; }

    public string ItemLocation { get; set; } = string.Empty;

    public ItemType Type { get; set; }

    public DateTime EventDate { get; set; }

    public string? CategoryName { get; set; }

    [Required(ErrorMessage = "لطفاً توضیح دهید که چرا این وسیله به شما تعلق دارد.")]
    [StringLength(2000, MinimumLength = 20,
        ErrorMessage = "توضیح مالکیت باید بین {2} تا {1} کاراکتر باشد.")]
    [Display(Name = "توضیح مالکیت")]
    public string ProofDescription { get; set; } = string.Empty;
}
