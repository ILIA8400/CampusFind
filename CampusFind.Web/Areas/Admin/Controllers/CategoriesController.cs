using CampusFind.Core.Interfaces;
using CampusFind.Core.Models;
using CampusFind.Web.ViewModels.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusFind.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CategoriesController : Controller
{
    private readonly ICategoryService _categories;

    public CategoriesController(ICategoryService categories)
    {
        _categories = categories;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = await _categories.GetAllWithCountsAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "لطفاً نامی با حداکثر ۵۰ کاراکتر برای دسته‌بندی وارد کنید.";
            return RedirectToAction(nameof(Index));
        }

        var result = await _categories.CreateAsync(model.Name, model.Description);
        TempData[result.Success ? "Success" : "Error"] =
            result.Success ? $"دسته‌بندی «{model.Name.Trim()}» ایجاد شد." : result.Error;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "لطفاً نامی با حداکثر ۵۰ کاراکتر برای دسته‌بندی وارد کنید.";
            return RedirectToAction(nameof(Index));
        }

        var result = await _categories.UpdateAsync(model.Id, model.Name, model.Description);
        TempData[result.Success ? "Success" : "Error"] =
            result.Success ? "دسته‌بندی به‌روزرسانی شد." : result.Error;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _categories.DeleteAsync(id);
        TempData[result.Success ? "Success" : "Error"] =
            result.Success ? "دسته‌بندی حذف شد." : result.Error;
        return RedirectToAction(nameof(Index));
    }
}
