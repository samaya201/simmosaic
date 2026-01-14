using Microsoft.AspNetCore.Mvc;

namespace mosaic.Areas.Admin.Controllers;
[Area("Admin")]

public class DashboardController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
