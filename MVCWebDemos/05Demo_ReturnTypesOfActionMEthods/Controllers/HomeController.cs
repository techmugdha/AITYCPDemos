using Microsoft.AspNetCore.Mvc;

namespace _05Demo_ReturnTypesOfActionMEthods.Contollers
{
    public class HomeController : Controller
    {
        // The most common/ Flexible return type of action method and returning view from it.
        public IActionResult Index()
        {
            return View();
        }

        // Most common Return Type in old MVC version(Standard .Net)
        public ActionResult About()
        {
            return View("About");
        }

        // Strongly-typed output : Generic Return type
        public ActionResult<int> GetNumber()
        {
            return 1234;
        }
        public ViewResult M1()
        {
            return View("~/Views/Home/Index.cshtml");
        }

        // /Home/GetSomething?fnm=Hugh&lnm=Jackman
        //Home/GetSomething?fnm=Hugh&lnm=Jackman%20NYC
        public string GetSomething(string fnm, string lnm)
        {
            return $"Hello, {fnm} {lnm}";
        }

        public JsonResult GetData()
        {
            var obj = new { Id=11, Name="Bob", Address="Pune" };
            return Json(obj);
        }
        public StatusCodeResult GetStatus()
        {
            return StatusCode(404);
        }

        public ObjectResult GetObject()
        {
            var obj = new
            {
                ID = 101,
                Name = "Hugh Jackman",
                Address = "NYC"
            };
            return new ObjectResult(obj);
        }
        public EmptyResult DoNothing()
        {
            return new EmptyResult();
        }

        // Strongly - typed action method , returning Task object to perform Asynchronus operations
        public async Task<ViewResult> GetResult()
        {
            await Task.Delay(3000);
            return View("~/Views/Home/About.cshtml");
        }
        public ContentResult GetContents()
        {
            return new ContentResult() { Content = "<h1>Hi there!</h1>", ContentType="text/html",StatusCode=200};
        }
        public FileResult DownloadPDF()
        {
            var filepath = @"D:\2026\DotNet\AITYCPDemos\MVCWebDemos\05Demo_ReturnTypesOfActionMEthods\Data\quote.pdf";

            var byteArray = System.IO.File.ReadAllBytes(filepath);

            return File(byteArray, "application/pdf", "quote.pdf");
        }
    }
}
