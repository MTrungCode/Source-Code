using Microsoft.AspNetCore.Mvc;

namespace VeryPrettie.Areas.Admin.Controllers
{
    [Route("admin")]
    [Area("Admin")]
    public class AccountController : Controller
    {
        [HttpGet("login")]
        public IActionResult Login()
        {
            return View();
        }
    }
}
