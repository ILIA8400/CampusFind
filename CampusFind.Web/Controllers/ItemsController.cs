using CampusFind.Core.Entities;
using CampusFind.Core.Enums;
using CampusFind.Core.Interfaces;
using CampusFind.Core.Models;
using CampusFind.Web.Helpers;
using CampusFind.Web.ViewModels.Items;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusFind.Web.Controllers;

public class ItemsController : Controller
{
    private const int PageSize = 9;

    private readonly IItemService _items;
    private readonly ICategoryService _categories;
    private readonly IClaimService _claims;
    private readonly IImageStorageService _imageStorage;

    public ItemsController(
        IItemService items,
        ICategoryService categories,
        IClaimService claims,
        IImageStorageService imageStorage)
    {
        _items = items;
        _categories = categories;
        _claims = claims;
        _imageStorage = imageStorage;
    }

    // -----------------------------------------------------------------------
    // Browse (public)
    // -----------------------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> Browse(
        string? search,
        ItemType? type,
        int? categoryId,
        string? location,
        string? sort,
        int page = 1)
    {
        var query = new ItemSearchQuery
        {
            Search = search?.Trim(),
            Type = type,
            CategoryId = categoryId,
            Location = location,
            SortBy = sort,
            Page = page,
            PageSize = PageSize
        };

        var model = new BrowseViewModel
        {
            Search = search,
            Type = type,
            CategoryId = categoryId,
            Location = location,
            Sort = string.Equals(sort, "oldest", StringComparison.OrdinalIgnoreCase) ? "oldest" : "newest",
            Items = await _items.SearchPublishedAsync(query),
            Categories = (await _categories.GetAllAsync()).ToList(),
            Locations = (await _items.GetLocationsAsync()).ToList()
        };

        return View(model);
    }

    // -----------------------------------------------------------------------
    // Details (public)
    // -----------------------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var item = await _items.GetItemAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        var isAuthenticated = User.Identity?.IsAuthenticated == true;
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        var isOwner = isAuthenticated && item.UserId == userId;

        // Unpublished reports (pending review / rejected / closed) are visible
        // only to their owner and to admins; everyone else gets a 404. This keeps
        // links from "My reports" working before the item is approved.
        var isPubliclyVisible = item.Status is ItemStatus.Published
            or ItemStatus.Claimed
            or ItemStatus.Returned;

        if (!isPubliclyVisible && !(isOwner || IsAdmin))
        {
            return NotFound();
        }

        ClaimStatus? userClaimStatus = null;
        int? userClaimId = null;

        if (isAuthenticated && !isOwner && User.IsInRole("Student"))
        {
            var activeClaim = await _claims.GetActiveUserClaimForItemAsync(item.Id, userId);
            if (activeClaim is not null)
            {
                userClaimStatus = activeClaim.Status;
                userClaimId = activeClaim.Id;
            }
        }

        var model = new ItemDetailsViewModel
        {
            Item = item,
            IsAuthenticated = isAuthenticated,
            IsOwner = isOwner,
            IsPreview = !isPubliclyVisible,
            UserClaimStatus = userClaimStatus,
            UserClaimId = userClaimId
        };

        if (isAuthenticated && !isOwner && userClaimStatus is null && ClaimRules.ItemAcceptsClaims(item))
        {
            model.CanClaim = true;
        }

        return View(model);
    }

    // -----------------------------------------------------------------------
    // Create
    // -----------------------------------------------------------------------

    [HttpGet]
    [Authorize]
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
    [Authorize]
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
            UserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value
        };

        await _items.CreateAsync(item);

        TempData["Success"] = "گزارش شما ثبت شد و در انتظار تأیید مدیر است.";
        return RedirectToAction("MyReports", "Items");
    }

    // -----------------------------------------------------------------------
    // Edit
    // -----------------------------------------------------------------------

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _items.GetItemAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        if (!ItemRules.CanUserModify(item, CurrentUserId, IsAdmin))
        {
            return Forbid();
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
    [Authorize]
    public async Task<IActionResult> Edit(ItemFormViewModel model)
    {
        model.Categories = (await _categories.GetAllAsync()).ToList();

        var existing = await _items.GetItemAsync(model.Id);
        if (existing is null)
        {
            return NotFound();
        }

        if (!ItemRules.CanUserModify(existing, CurrentUserId, IsAdmin))
        {
            return Forbid();
        }

        model.ImagePath = existing.ImagePath;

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
            ImagePath = newImagePath ?? (model.RemoveImage ? null : existing.ImagePath)
        };

        var result = await _items.UpdateAsync(updated, CurrentUserId, IsAdmin);

        if (!result.Success)
        {
            _imageStorage.DeleteImage(newImagePath);
            TempData["Error"] = result.Error;
            return RedirectToAction("MyReports", "Items");
        }

        TempData["Success"] = "گزارش شما به‌روزرسانی شد.";
        return RedirectToAction("Details", "Items", new { id = existing.Id });
    }

    // -----------------------------------------------------------------------
    // Delete
    // -----------------------------------------------------------------------

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _items.DeleteAsync(id, CurrentUserId, IsAdmin);

        TempData[result.Success ? "Success" : "Error"] =
            result.Success ? "گزارش حذف شد." : result.Error;

        return RedirectToAction("MyReports", "Items");
    }

    // -----------------------------------------------------------------------
    // My reports
    // -----------------------------------------------------------------------

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> MyReports(int page = 1)
    {
        var result = await _items.GetUserReportsAsync(CurrentUserId, page, 10);
        return View(result);
    }

    // -----------------------------------------------------------------------
    // Helpers
    // -----------------------------------------------------------------------

    private string CurrentUserId => User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
        ?? throw new UnauthorizedAccessException("No authenticated user.");

    private bool IsAdmin => User.IsInRole("Admin");
}
