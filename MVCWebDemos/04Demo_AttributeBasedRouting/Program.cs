namespace _04Demo_AttributeBasedRouting
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // This middleware helps you to configure routes using [Route] attribute over controllers.
            app.MapControllers();

            app.Run();
        }
    }
}
