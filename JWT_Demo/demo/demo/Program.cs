using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace demo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            
            var builder = WebApplication.CreateBuilder(args);

            // below two lines - gets scecret key in byte array format
            var secretKey = builder.Configuration["Jwt:Key"]
                                ?? "YourSuperSecretKeyThatIsAtLeast32CharsLong!";
            var keyBytes = Encoding.UTF8.GetBytes(secretKey);


            builder.Services.AddControllersWithViews();

            // Here we are telling , we are expecting "bearer space token" in the header
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                // here we are telling how to validate the token
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true, // after decodeing token is valid for 2hours as mentioned at line no 56 in Authcontroller
                    ClockSkew = TimeSpan.Zero // no grace period of 5min i.e default time for token
                };

                // Logs the exact reason a token fails validation (e.g., expired, invalid signature)
                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        Console.WriteLine($"JWT Auth Failed: {context.Exception.Message}");
                        return Task.CompletedTask;
                    }
                };
            });

            // Token is automatically decoded and checked in AddJwtBearer() above at line 30
            // token information is already added in a httpcontext.user
            // in the below code : we are defining policies which is combination of parameters and values expected in token received which is used by various controllers for authorization using Authorize attribute.
            builder.Services.AddAuthorization(options =>
            {
                //options.AddPolicy("p1", policy =>
                //    policy.RequireClaim("status", "active"));

                //options.AddPolicy("p2", policy =>
                //    policy.RequireClaim("department", "Finance"));

                //options.AddPolicy("p3", policy =>
                //        policy.RequireAssertion(context =>
                //                                   context.User.HasClaim(c => c.Type == "status" && c.Value == "active") &&
                //                                                              context.User.HasClaim(c => c.Type == "department" && c.Value == "Finance") ||
                //                                                              context.User.HasClaim(c => c.Type == "role" && c.Value == "Manager")
                //                                                                                     ));

                options.AddPolicy("ActiveFinanceOnly", policy =>
                    policy.RequireClaim("status", "active")
                          .RequireClaim("department", "Finance"));


            });


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
