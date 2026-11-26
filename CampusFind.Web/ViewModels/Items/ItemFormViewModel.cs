using CampusFind.Core.Entities;
using CampusFind.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace CampusFind.Web.ViewModels.Items;

/// <summary>Form for creating or editing a lost/found item report.</summary>
public class ItemFormViewModel : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "لطفاً عنوان آیتم را وارد کنید.")]
    [StringLength(120, ErrorMessage = "عنوان باید حداکثر {1} کاراکتر باشد.")]
    [Display(Name = "عنوان آیتم")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "لطفاً توضیحات آیتم را بنویسید.")]
    [StringLength(2000, ErrorMessage = "توضیحات باید حداکثر {1} کاراکتر باشد.")]
    [Display(Name = "توضیحات")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "لطفاً نوع گزارش را انتخاب کنید.")]
    [Display(Name = "نوع گزارش")]
    public ItemType? Type { get; set; }

    [Required(ErrorMessage = "لطفاً یک دسته‌بندی انتخاب کنید.")]
    [Display(Name = "دسته‌بندی")]
    public int? CategoryId { get; set; }

    [Required(ErrorMessage = "لطفاً مشخص کنید وسیله کجا گم یا پیدا شده است.")]
    [StringLength(120, ErrorMessage = "مکان باید حداکثر {1} کاراکتر باشد.")]
    [Display(Name = "مکان")]
    public string Location { get; set; } = string.Empty;

    [Required(ErrorMessage = "لطفاً تاریخ گم‌شدن یا پیدا‌شدن آیتم را وارد کنید.")]
    [Display(Name = "تاریخ گم‌شدن یا پیدا‌شدن")]
    public DateTime? EventDate { get; set; }

    [Display(Name = "تصویر آیتم")]
    public IFormFile? ImageFile { get; set; }

    /// <summary>Path of the existing image (edit mode).</summary>
    public string? ImagePath { get; set; }

    /// <summary>When true, removes the current image (edit mode).</summary>
    [Display(Name = "حذف تصویر فعلی")]
    public bool RemoveImage { get; set; }

    public List<ItemCategory> Categories { get; set; } = new();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EventDate.HasValue)
        {
            if (EventDate.Value.Date > DateTime.UtcNow.Date)
            {
                yield return new ValidationResult(
                    "تاریخ نمی‌تواند در آینده باشد.",
                    new[] { nameof(EventDate) });
            }
            else if (EventDate.Value.Date < DateTime.UtcNow.Date.AddYears(-2))
            {
                yield return new ValidationResult(
                    "تاریخ واردشده خیلی دور در گذشته است.",
                    new[] { nameof(EventDate) });
            }
        }

        if (ImageFile is { Length: > 5 * 1024 * 1024 })
        {
            yield return new ValidationResult(
                "حجم تصویر نباید از ۵ مگابایت بیشتر باشد.",
                new[] { nameof(ImageFile) });
        }

        if (ImageFile is { Length: > 0 })
        {
            var extension = Path.GetExtension(ImageFile.FileName).ToLowerInvariant();
            if (extension is not (".jpg" or ".jpeg" or ".png" or ".webp"))
            {
                yield return new ValidationResult(
                    "فقط تصاویر JPG، JPEG، PNG و WEBP قابل قبول هستند.",
                    new[] { nameof(ImageFile) });
            }
        }
    }
}
