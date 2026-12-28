namespace _02Demo_EmptyTemplate
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();

            #region app.MapGet Middlewares
            //app.MapGet("/", () => "<h1>GET: Hello World!</h1>");
            //app.MapPost("/", () => "POST: Hello World!");
            //app.MapPut("/", () => "PUT: Hello World!");
            //app.MapDelete("/", () => "DELETE: Hello World!"); 
            #endregion

            app.Use(async(httpContext, next) => {
                await httpContext.Response.WriteAsync("<h1>Hello</h1>");
                await httpContext.Response.WriteAsync("<h1>Good Morning</h1>");
                next(httpContext);
            });

            app.Use(async (httpContext, next) => {
                await httpContext.Response.WriteAsync("<h1>Hugh Jackman</h1>");
                
                next(httpContext);
                
                await httpContext.Response.WriteAsync("<h1>Asp.Net MVC Core</h1>");                
            });

            app.Use(async (httpContext, next) => {
                await httpContext.Response.WriteAsync("<h1>Holiday</h1>");

                next(httpContext);

            });

            app.Run(async (httpContext) => {
                await httpContext.Response.WriteAsync("<br/><h1>Bye</h1>");
            });

            app.Run();
        }
    }
}
