using Microsoft.AspNetCore.Mvc;

namespace VeryPrettie.Controllers
{
    public class ErrorController : Controller
    {
        [Route("not-found")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
