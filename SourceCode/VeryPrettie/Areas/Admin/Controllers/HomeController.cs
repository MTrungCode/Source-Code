using Microsoft.AspNetCore.Mvc;

namespace VeryPrettie.Areas.Admin.Controllers
{
    [Route("admin")]
    [Area("Admin")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Overview", new { area = "Admin" });
        }
    }
}
