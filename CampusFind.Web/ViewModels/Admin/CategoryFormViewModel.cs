using System.ComponentModel.DataAnnotations;

namespace CampusFind.Web.ViewModels.Admin;

/// <summary>Create/edit form for an item category (used inside modals).</summary>
public class CategoryFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "لطفاً نام دسته‌بندی را وارد کنید.")]
    [StringLength(50, ErrorMessage = "نام دسته‌بندی باید حداکثر {1} کاراکتر باشد.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(200, ErrorMessage = "توضیحات باید حداکثر {1} کاراکتر باشد.")]
    public string? Description { get; set; }
}
