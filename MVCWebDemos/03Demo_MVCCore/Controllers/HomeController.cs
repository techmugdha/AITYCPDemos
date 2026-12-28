using Microsoft.AspNetCore.Mvc;

namespace _03Demo_MVCCore.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
