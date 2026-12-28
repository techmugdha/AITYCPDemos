using System.Diagnostics;
using _09Demo_ConnectedADoNET.Models;
using Microsoft.AspNetCore.Mvc;

namespace _09Demo_ConnectedADoNET.Controllers
{
    public class HomeController : Controller
    {
        private readonly CDacDbContext _dbContext;

        public HomeController(CDacDbContext context)
        {
           _dbContext = context;
        }

        public IActionResult GetEmpData()
        {
            var emps = _dbContext.SelectEmpRecords();
            return View(emps);
        }

        public IActionResult Index()
        {
            return View();
        }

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
