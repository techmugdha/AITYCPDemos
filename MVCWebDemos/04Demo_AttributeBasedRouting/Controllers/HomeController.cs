using Microsoft.AspNetCore.Mvc;

namespace _04Demo_AttributeBasedRouting.Controllers
{
    [Route("Home")]
    public class HomeController : Controller
    {
        [Route("")] // [Route("/")]
        [Route("Index1")]
        [Route("~/")]
        public IActionResult Index1()
        {
            return View();
        }

        // /Home/About
        [Route("About")]
        public int About()
        {
            return 1111;
        }
    }
}
