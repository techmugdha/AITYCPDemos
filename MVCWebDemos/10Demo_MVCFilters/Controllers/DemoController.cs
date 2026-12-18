using _10Demo_MVCFilters.Filters;
using Microsoft.AspNetCore.Mvc;

namespace _10Demo_MVCFilters.Controllers
{
    //[YCPFilter]
    public class DemoController : BaseController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
