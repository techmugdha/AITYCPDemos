using Microsoft.AspNetCore.Mvc;

namespace _10Demo_MVCFilters.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult HandleError()
        {
            return View();
        }
    }
}
