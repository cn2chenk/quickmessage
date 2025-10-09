using Microsoft.AspNetCore.Mvc;

namespace QuickMessage.Modules.Identity.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
