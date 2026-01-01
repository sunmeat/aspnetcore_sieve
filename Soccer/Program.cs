using Microsoft.EntityFrameworkCore;
using Sieve.Models;
using Sieve.Services;
using Soccer.Models;
// dotnet add package Microsoft.EntityFrameworkCore.SqlServer !!!

namespace Soccer
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            string? connection = builder.Configuration.GetConnectionString("DefaultConnection");

            builder.Services.AddDbContext<SoccerContext>(options =>
                options.UseSqlServer(connection));
            builder.Services.AddControllersWithViews();

            builder.Services.AddScoped<ISieveProcessor, SieveProcessor>(); // основний движок Sieve
            builder.Services.Configure<SieveOptions>(builder.Configuration.GetSection("Sieve")); // для налаштувань Sieve в appsettings.json

            var app = builder.Build();

            app.UseStaticFiles();
            app.UseStatusCodePagesWithReExecute("/Error404");

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Players}/{action=Index}/{id?}");

            app.Run();
        }
    }
}