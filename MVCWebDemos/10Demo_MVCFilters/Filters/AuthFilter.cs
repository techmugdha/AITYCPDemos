using Microsoft.AspNetCore.Mvc.Filters;

namespace _10Demo_MVCFilters.Filters
{
    public class AuthFilter:ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
           var isLoggedIn =  context.HttpContext.Session.GetString("isLoggedIn");
            if (isLoggedIn == null)
            {
                context.HttpContext.Response.Redirect("/Login/SignIn");
            }
        }
    }
}
