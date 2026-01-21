using ClothingMVC.Data;
using ClothingMVC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
//SuperAdmin elnur@gmail.com
//password Elnur/1
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 5;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireDigit = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(1);

}).AddDefaultTokenProviders().AddEntityFrameworkStores<ClothingDbContext>();
builder.Services.AddDbContext<ClothingDbContext>(options =>
{
    options.UseSqlServer("Data Source=localhost;Integrated Security=True;" +
        "Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;" +
        "Database=ClothingMVC;Encrypt=False;TrustServerCertificate=True;" +
        "Application Name=\"SQL Server Management Studio\";Command Timeout=0");
});
var app = builder.Build();
app.UseStaticFiles();
app.MapControllerRoute(
            name: "areas",
            pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
          );
app.MapControllerRoute(
    name:"default",
    pattern:"{controller=Home}/{action=Index}");
app.Run();
