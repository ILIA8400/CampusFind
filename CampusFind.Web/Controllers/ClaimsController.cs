using CampusFind.Core.Interfaces;
using CampusFind.Web.ViewModels.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusFind.Web.Controllers;

[Authorize]
public class ClaimsController : Controller
{
    private readonly IClaimService _claims;
    private readonly IItemService _items;

    public ClaimsController(IClaimService claims, IItemService items)
    {
        _claims = claims;
        _items = items;
    }

    private string CurrentUserId => User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value;

    // -----------------------------------------------------------------------
    // My claims
    // -----------------------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> MyClaims()
    {
        var claims = await _claims.GetUserClaimsAsync(CurrentUserId);
        return View(claims);
    }

    // -----------------------------------------------------------------------
    // Submit a claim
    // -----------------------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> Create(int itemId)
    {
        var item = await _items.GetPublicItemAsync(itemId);
        if (item is null)
        {
            return NotFound();
        }

        if (item.Type != Core.Enums.ItemType.Found)
        {
            TempData["Error"] = "ادعای مالکیت فقط برای آیتم‌های یافته‌شده قابل ثبت است.";
            return RedirectToAction("Details", "Items", new { id = itemId });
        }

        var model = new ClaimFormViewModel
        {
            ItemId = item.Id,
            ItemTitle = item.Title,
            ItemImage = item.ImagePath,
            ItemLocation = item.Location,
            Type = item.Type,
            EventDate = item.EventDate,
            CategoryName = item.Category?.Name
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClaimFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var item = await _items.GetPublicItemAsync(model.ItemId);
            if (item is null)
            {
                return NotFound();
            }

            model.ItemTitle = item.Title;
            model.ItemImage = item.ImagePath;
            model.ItemLocation = item.Location;
            model.Type = item.Type;
            model.EventDate = item.EventDate;
            model.CategoryName = item.Category?.Name;
            return View(model);
        }

        var result = await _claims.SubmitAsync(model.ItemId, CurrentUserId, model.ProofDescription);

        if (!result.Success)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction("Details", "Items", new { id = model.ItemId });
        }

        TempData["Success"] = "ادعای مالکیت شما ثبت شد و در انتظار بررسی است.";
        return RedirectToAction(nameof(MyClaims));
    }

    // -----------------------------------------------------------------------
    // Claim details
    // -----------------------------------------------------------------------

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var claim = await _claims.GetUserClaimAsync(id, CurrentUserId);
        if (claim is null)
        {
            return NotFound();
        }

        return View(claim);
    }
}
