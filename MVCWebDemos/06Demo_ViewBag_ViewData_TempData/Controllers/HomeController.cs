using Microsoft.AspNetCore.Mvc;

namespace _06Demo_ViewBag_ViewData_TempData.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Key - value pair based dictionary collection and its dynamic type property
            // Internally Viewbag uses ViewData collection
            ViewBag.PName = "Index";
            ViewBag.message = "Hi there!";
            ViewBag.Number = "abcd";

            // Key - value pair based dictionary collection and its object type property
            ViewData["no"] = 123456;

            // Object based key - value type collection, it is used to transfer data to another action method
            // but once it is used by one action method, this property gets deleted and hence can not be available in any other action methods for further use.
            TempData["data"] = "Hugh Jackman";

            return View();
        }

        public IActionResult About()
        {

            return View();
        }
        public IActionResult Contact()
        {
            return View();
        }
    }
}
