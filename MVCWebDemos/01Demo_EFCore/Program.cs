using _01Demo_EFCore.DAL;
using Microsoft.EntityFrameworkCore;

namespace _01Demo_EFCore
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<CDacDbContext>(
                options => options.UseSqlServer("name=myConString")
                );

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            // Middlewares Methods/ Classes: helper classess
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            // With all the dependencies and helper Methods/ Middleware calls, Now my web application is ready to host on IIS / Kestrel Web Server. So host my application/ configure my application and also launch my application.
            app.Run();
        }
    }
}
