using Microsoft.AspNetCore.Diagnostics;
using _10Demo_MVCFilters.Loggers;
namespace _10Demo_MVCFilters.Filters
{
    public class CustomExceptionFilter : IExceptionHandler
    {
        public ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            Logger _logger = Logger.GetLogger();
            _logger.Log(exception.Message);

            httpContext.Response.Redirect("/Error/HandleError");
            return ValueTask.FromResult(true);
        }
    }
}
