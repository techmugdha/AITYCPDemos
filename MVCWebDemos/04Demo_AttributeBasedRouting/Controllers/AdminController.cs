using Microsoft.AspNetCore.Mvc;

namespace _04Demo_AttributeBasedRouting.Controllers
{
    // Token based Attribute Routing
    [Route("{controller}")] // tokens
    public class AdminController : Controller
    {
        [Route("{action}")]
        public IActionResult Index()
        {
            return View();
        }
        [Route("{action}/{id}")]
        public int GetNo(int id)
        {
            return id;
        }
    }
}
