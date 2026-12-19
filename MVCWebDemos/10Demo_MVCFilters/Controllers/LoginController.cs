using _10Demo_MVCFilters.Models;
using Microsoft.AspNetCore.Mvc;

namespace _10Demo_MVCFilters.Controllers
{
    public class LoginController : Controller
    {
        [HttpGet]
        public IActionResult SignIn()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SignIn(User user)
        {
            if (user.UserName == "mugdha" && user.Password == "1234")
            {
                HttpContext.Session.SetString("isLoggedIn","true");
                return Redirect("/Home/Index");
            }
            ViewBag.Error = "Invalid Credentials!";
            return View();
        }
        public IActionResult Signout() 
        {
            HttpContext.Session.Remove("isLoggedIn");
            return Redirect("/Login/SignIn");
        }
    }
}
