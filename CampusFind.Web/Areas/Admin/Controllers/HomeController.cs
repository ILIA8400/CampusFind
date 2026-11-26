using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusFind.Web.Areas.Admin.Controllers;

/// <summary>
/// Keeps /Admin/Home (and /Admin itself) working by forwarding to the admin
/// dashboard, which is the landing page of the admin panel.
/// </summary>
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class HomeController : Controller
{
    public IActionResult Index()
    {
        // An explicit URL keeps the full /Admin/Dashboard path in the address bar;
        // RedirectToAction would collapse to /Admin because Dashboard/Index are the
        // default route values of the admin area route.
        return Redirect("/Admin/Dashboard");
    }
}
