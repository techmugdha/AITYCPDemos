using _10Demo_MVCFilters.Filters;
using Microsoft.AspNetCore.Mvc;

namespace _10Demo_MVCFilters.Controllers
{
    //[YCPFilter]
    //[AuthFilter]
    public class DemoController : Controller
    {
        // Demo/Index/20  || // Demo/Index/0
        public IActionResult Index(int? id)
        {
            #region try-catch Demo
            //try
            //{
            //    int num = 100;
            //    int? result = num / id;
            //    return new ContentResult() { Content = result.ToString() };
            //}
            //catch (Exception ex) 
            //{
            //    return new ContentResult() { Content= ex.Message};
            //}    
            #endregion

            int num = 100;
            int? result = num / id;
            return new ContentResult() { Content = $"{num}/{id} = {result.ToString()}" };
        }
    }
}
