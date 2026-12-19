using System.Diagnostics;
using _10Demo_MVCFilters.Filters;
using _10Demo_MVCFilters.ModelBinders;
using _10Demo_MVCFilters.Models;
using Microsoft.AspNetCore.Mvc;

namespace _10Demo_MVCFilters.Controllers
{
    //[YCPFilter]
    //[AuthFilter]
    public class HomeController : Controller
    {
        //[YCPFilter]
        public IActionResult Index()
        {
            //ViewBag
            return View();
        }

        public IActionResult Demo()
        {
            return View();
        }
        //public IActionResult GetData([ModelBinder(typeof(EmpModelBinder))]List<Emp> emps)
        //{
        //    return null;
        //}

        //[YCPFilter]
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
