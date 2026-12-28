namespace _03Demo_MVCCore
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // to register dependency on Controller class and Views
            // we need to write below code:
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Middleware : it has implementation of default URL
            // : /
            // : /Home
            // : /Home/Index
            // : /Home/Index/{id?}

            // Conventional Based Routing 

            //app.MapDefaultControllerRoute();
            app.MapControllerRoute(
                name:"default",
                pattern:"{controller=Home}/{action=Index}/{id?}"
                );

            // /Home/Login?unm="Hugh",pwd="12234"
            app.MapControllerRoute(
               name: "bvs",
               pattern: "{controller=Home}/{action=Login}/{unm}/{pwd}"
               );

            app.Run();
        }
    }
}
