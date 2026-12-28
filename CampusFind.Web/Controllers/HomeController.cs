using CampusFind.Core.Interfaces;
using CampusFind.Web.ViewModels.Home;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CampusFind.Web.Controllers;

public class HomeController : Controller
{
    private readonly IStatsService _stats;
    private readonly IItemService _items;
    private readonly ILogger<HomeController> _logger;

    public HomeController(IStatsService stats, IItemService items, ILogger<HomeController> logger)
    {
        _stats = stats;
        _items = items;
        _logger = logger;
    }

    /// <summary>Public homepage: hero, live statistics and the latest published items.</summary>
    public async Task<IActionResult> Index()
    {
        var model = new HomeIndexViewModel
        {
            Stats = await _stats.GetPublicStatsAsync(),
            RecentItems = await _items.GetRecentPublishedAsync(6)
        };

        return View(model);
    }

    /// <summary>Friendly error page for unhandled exceptions and HTTP status codes.</summary>
    // Error middleware re-executes the original HTTP method, including POST.
    [Route("/Home/Error")]
    [IgnoreAntiforgeryToken]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(int? statusCode)
    {
        if (statusCode == 404)
        {
            ViewData["Title"] = "صفحه پیدا نشد";
            ViewData["Heading"] = "این صفحه گم شده است!";
            ViewData["Message"] = "صفحه‌ای که دنبالش هستید وجود ندارد یا جابه‌جا شده است. بیایید شما را به مسیر برگردانیم.";
            ViewData["Icon"] = "bi-compass";
        }
        else
        {
            ViewData["Title"] = "مشکلی پیش آمد";
            ViewData["Heading"] = "خطای غیرمنتظره‌ای رخ داد";
            ViewData["Message"] = "هنگام پردازش درخواست شما مشکلی پیش آمد. لطفاً چند لحظه دیگر دوباره امتحان کنید.";
            ViewData["Icon"] = "bi-exclamation-triangle";
        }

        ViewData["StatusCode"] = statusCode;
        return View();
    }

    /// <summary>Shown when an authenticated user tries to reach a page they are not allowed to open.</summary>
    [HttpGet("/Home/AccessDenied")]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
