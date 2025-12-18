using Microsoft.AspNetCore.Mvc;

namespace SakilaMvc.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
