using Microsoft.AspNetCore.Mvc;

namespace _04Demo_AttributeBasedRouting.Controllers
{
    [Route("Emps")]
    public class DemoController : Controller
    {
        // /Emps/GetData
        [Route("GetData")]
        public string Index()
        {
            return "Emp Data collection ...";
        }

        [Route("Data/{Id?}")]
        public int? Data(int? Id)
        {
            return Id;
        }
    }
}
