using Microsoft.AspNetCore.Mvc;

namespace MovieManagerSystem.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
