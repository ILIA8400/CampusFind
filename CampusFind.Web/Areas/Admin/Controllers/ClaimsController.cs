using CampusFind.Core.Enums;
using CampusFind.Core.Interfaces;
using CampusFind.Core.Models;
using CampusFind.Web.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusFind.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ClaimsController : Controller
{
    private readonly IClaimService _claims;

    public ClaimsController(IClaimService claims)
    {
        _claims = claims;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, ClaimStatus? status, int page = 1)
    {
        var query = new ClaimSearchQuery
        {
            Search = search?.Trim(),
            Status = status,
            Page = page,
            PageSize = 10
        };

        var model = new AdminClaimsViewModel
        {
            Search = search,
            Status = status,
            Claims = await _claims.AdminSearchAsync(query)
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var claim = await _claims.GetClaimAsync(id);
        if (claim is null)
        {
            return NotFound();
        }

        return View(claim);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, string? adminNote)
    {
        var result = await _claims.ApproveAsync(id, adminNote);

        if (!result.Success)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Details), new { id });
        }

        TempData["Success"] = "ادعا تأیید شد. سایر ادعاهای در انتظار برای این آیتم به‌طور خودکار رد شدند.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string adminNote)
    {
        var result = await _claims.RejectAsync(id, adminNote);

        if (!result.Success)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Details), new { id });
        }

        TempData["Success"] = "ادعا رد شد.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _claims.DeleteAsync(id);
        TempData[result.Success ? "Success" : "Error"] =
            result.Success ? "ادعا حذف شد." : result.Error;
        return RedirectToAction(nameof(Index));
    }
}
