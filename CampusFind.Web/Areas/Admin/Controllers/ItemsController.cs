using CampusFind.Core.Entities;
using CampusFind.Core.Enums;
using CampusFind.Core.Interfaces;
using CampusFind.Core.Models;
using CampusFind.Web.ViewModels.Items;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CampusFind.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ItemsController : Controller
{
    private readonly IItemService _items;
    private readonly ICategoryService _categories;
    private readonly IClaimService _claims;
    private readonly IImageStorageService _imageStorage;
    private readonly UserManager<ApplicationUser> _userManager;

    public ItemsController(
        IItemService items,
        ICategoryService categories,
        IClaimService claims,
        IImageStorageService imageStorage,
        UserManager<ApplicationUser> userManager)
    {
        _items = items;
        _categories = categories;
        _claims = claims;
        _imageStorage = imageStorage;
        _userManager = userManager;
    }

    // -----------------------------------------------------------------------
    // Item management table
    // -----------------------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> Index(
        string? search,
        ItemType? type,
        ItemStatus? status,
        int? categoryId,
        int page = 1)
    {
        var query = new AdminItemSearchQuery
        {
            Search = search?.Trim(),
            Type = type,
            Status = status,
            CategoryId = categoryId,
            Page = page,
            PageSize = 10
        };

        var model = new ViewModels.Admin.AdminItemsViewModel
        {
            Search = search,
            Type = type,
            Status = status,
            CategoryId = categoryId,
            Items = await _items.AdminSearchAsync(query),
            Categories = (await _categories.GetAllAsync()).ToList()
        };

        return View(model);
    }

    // -----------------------------------------------------------------------
    // Details
    // -----------------------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var item = await _items.GetItemAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        ViewData["Claims"] = await _claims.GetItemClaimsAsync(id);
        return View(item);
    }

    // -----------------------------------------------------------------------
    // Create
    // -----------------------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> Create(ItemType? type)
    {
        var model = new ItemFormViewModel
        {
            Type = type,
            Categories = (await _categories.GetAllAsync()).ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ItemFormViewModel model)
    {
        model.Categories = (await _categories.GetAllAsync()).ToList();

        if (model.CategoryId is int categoryId && !await _categories.ExistsAsync(categoryId))
        {
            ModelState.AddModelError(nameof(model.CategoryId), "لطفاً یک دسته‌بندی معتبر انتخاب کنید.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string? imagePath;
        try
        {
            imagePath = await _imageStorage.SaveItemImageAsync(model.ImageFile);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(model.ImageFile), ex.Message);
            return View(model);
        }

        var user = await _userManager.GetUserAsync(User);

        var item = new LostFoundItem
        {
            Title = model.Title,
            Description = model.Description,
            CategoryId = model.CategoryId!.Value,
            Type = model.Type!.Value,
            Location = model.Location,
            EventDate = model.EventDate!.Value.Date,
            ImagePath = imagePath,
            Status = ItemStatus.Pending,
            UserId = user!.Id
        };

        await _items.CreateAsync(item);

        TempData["Success"] = "گزارش با وضعیت «در انتظار تأیید» ایجاد شد.";
        return RedirectToAction(nameof(Index));
    }

    // -----------------------------------------------------------------------
    // Edit
    // -----------------------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _items.GetItemAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        var model = new ItemFormViewModel
        {
            Id = item.Id,
            Title = item.Title,
            Description = item.Description,
            Type = item.Type,
            CategoryId = item.CategoryId,
            Location = item.Location,
            EventDate = item.EventDate,
            ImagePath = item.ImagePath,
            Categories = (await _categories.GetAllAsync()).ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ItemFormViewModel model)
    {
        model.Categories = (await _categories.GetAllAsync()).ToList();

        var existing = await _items.GetItemAsync(model.Id);
        if (existing is null)
        {
            return NotFound();
        }

        if (model.CategoryId is int categoryId && !await _categories.ExistsAsync(categoryId))
        {
            ModelState.AddModelError(nameof(model.CategoryId), "لطفاً یک دسته‌بندی معتبر انتخاب کنید.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        string? newImagePath;
        try
        {
            newImagePath = await _imageStorage.SaveItemImageAsync(model.ImageFile);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(nameof(model.ImageFile), ex.Message);
            return View(model);
        }

        var updated = new LostFoundItem
        {
            Id = existing.Id,
            Title = model.Title,
            Description = model.Description,
            CategoryId = model.CategoryId!.Value,
            Type = model.Type!.Value,
            Location = model.Location,
            EventDate = model.EventDate!.Value.Date,
            ImagePath = model.RemoveImage ? null : newImagePath ?? existing.ImagePath
        };

        var result = await _items.UpdateAsync(updated, existing.UserId, isAdmin: true);

        if (!result.Success)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = "گزارش به‌روزرسانی شد.";
        return RedirectToAction(nameof(Details), new { id = existing.Id });
    }

    // -----------------------------------------------------------------------
    // Moderation actions
    // -----------------------------------------------------------------------

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var result = await _items.ApproveAsync(id);
        TempData[result.Success ? "Success" : "Error"] =
            result.Success ? "گزارش تأیید شد و اکنون به‌صورت عمومی قابل مشاهده است." : result.Error;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string? note)
    {
        var result = await _items.RejectAsync(id, note);
        TempData[result.Success ? "Success" : "Error"] =
            result.Success ? "گزارش رد شد." : result.Error;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Close(int id)
    {
        var result = await _items.CloseAsync(id);
        TempData[result.Success ? "Success" : "Error"] =
            result.Success ? "آیتم بسته شد و دیگر در مرور عمومی نمایش داده نمی‌شود." : result.Error;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkReturned(int id)
    {
        var result = await _items.MarkReturnedAsync(id);
        TempData[result.Success ? "Success" : "Error"] =
            result.Success ? "آیتم به‌عنوان بازگردانده‌شده علامت‌گذاری شد." : result.Error;
        return RedirectToAction(nameof(Index));
    }

    // -----------------------------------------------------------------------
    // Delete
    // -----------------------------------------------------------------------

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var adminId = _userManager.GetUserId(User) ?? string.Empty;
        var result = await _items.DeleteAsync(id, adminId, isAdmin: true);

        TempData[result.Success ? "Success" : "Error"] =
            result.Success ? "گزارش حذف شد." : result.Error;
        return RedirectToAction(nameof(Index));
    }
}
