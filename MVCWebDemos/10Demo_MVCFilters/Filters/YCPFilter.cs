using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace _10Demo_MVCFilters.Filters
{
    public class YCPFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            //base.OnActionExecuting(context);
            var path = context.HttpContext.Request.Path.ToString();
            var controllername = ((context.Controller as Microsoft.AspNetCore.Mvc.Controller).ControllerContext).RouteData.Values["controller"];

            var actionname = ((context.Controller as Microsoft.AspNetCore.Mvc.Controller).ControllerContext).RouteData.Values["action"];

            // Use Logger to log this
        }
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            
        }
        public override void OnResultExecuting(ResultExecutingContext context)
        {
            if (DateTime.Now.DayOfWeek == DayOfWeek.Saturday)
            {
                (context.Result as ViewResult).ViewData["MasterPage"] = "_Layout2";
            }
            else
            {
                (context.Result as ViewResult).ViewData["MasterPage"] = "_Layout";
            }
        }
        public override void OnResultExecuted(ResultExecutedContext context)
        {
            
        }
    }
}
