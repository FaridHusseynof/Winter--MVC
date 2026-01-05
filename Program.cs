using Microsoft.EntityFrameworkCore;
using Winter__MVC.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<WinterDbContext>(options =>
{
    options.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=Winter;Trusted_Connection=True;TrustServerCertificate=True;");
});
var app = builder.Build();
app.UseStaticFiles();
app.MapControllerRoute(
    name:"Areas",
    pattern:"{area=exists}/{controller=Dashboard}/{action=Index}");
app.MapControllerRoute(
    name: "default",
    pattern:"{controller=Home}/{action=Index}"
    );

app.Run();
